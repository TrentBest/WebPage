using System.Text;
using TheSingularityWorkshop.FSM_COS;
using DomainMicroBundle = TheSingularityWorkshop.MicroBundleDomain.IMicroBundle;
using TheSingularityWorkshop.Infrastructure.Hub;
using HubBundle = TheSingularityWorkshop.SingularityHub.IMicroBundle;
using TheSingularityWorkshop.SingularityHub;
using TheSingularityWorkshop.Workshop.Composition;
using TheSingularityWorkshop.Workshop.Experiences;
using TheSingularityWorkshop.Workshop.MicroBundles;

namespace TheSingularityWorkshop.Services;

public sealed class WorkshopExperienceService : IDisposable
{
    private const string DefaultManifestPath = "Workshop/Forge/StreamingAssets/Experiences/webpage-host.manifest.json";
    private const long MaxManifestBytes = 1024 * 1024;
    private const int DefaultManifestFetchTimeoutSeconds = 15;

    private readonly HttpClient _httpClient;
    private readonly TimeSpan _manifestFetchTimeout;
    private readonly ExperienceArtifactUriResolver _artifactUriResolver;
    private readonly IFsmCos _compositionSystem = new FsmCos(new WorkshopCompositionCatalog());
    private readonly HubRuntime _hubRuntime;
    private readonly FSMManagerService _executionHost;
    private readonly WorkshopExperienceCatalog _experienceCatalog;
    private readonly string _initialManifestPath;
    private readonly SemaphoreSlim _manifestSwitchGate = new(1, 1);
    private ulong _runtimeGeneration;
    private bool _disposed;

    public event Action? StateChanged;

    internal Action<string>? ActivationCheckpoint { get; set; }
    internal Action<object>? RuntimeObjectDisposed { get; set; }

    public string CurrentState { get; private set; } = "ManifestLoading";
    public bool IsFirstVisit { get; private set; }
    public bool IsInitialized { get; private set; }
    public bool IsDeepDive { get; private set; }
    public string ActiveManifestPath { get; private set; } = DefaultManifestPath;
    public string? LastManifestError { get; private set; }
    public string? LastRuntimeCleanupError { get; private set; }
    public WebPageHostManifest? Manifest { get; private set; }
    public DemonstrationRegistry? Demonstrations { get; private set; }
    public WebPageManifestExperience? CurrentManifestExperience { get; private set; }
    public WebPageManifestExperience? PrimaryManifestExperience { get; private set; }
    public FlexExperienceDefinition? SelectedFlexExperience { get; private set; }
    public IExperience? SelectedExperience { get; private set; }
    public RuntimeAssembly? RuntimeAssembly { get; private set; }

    private readonly Dictionary<string, RuntimeAssembly> _hubRuntimeAssemblies =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, RuntimeAssembly> _capabilityRuntimeAssemblies =
        new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyDictionary<string, RuntimeAssembly> HubRuntimeAssemblies => _hubRuntimeAssemblies;
    public IReadOnlyDictionary<string, RuntimeAssembly> CapabilityRuntimeAssemblies => _capabilityRuntimeAssemblies;

    public GuiNode? MonikerComposition =>
        RuntimeAssembly?.TryGetBundle<MonikerMicroBundle>(
            (ulong)MonikerMicroBundle.BundleId, out var moniker) == true
            ? moniker!.Composition
            : null;

    public string? MonikerBehaviorClass =>
        RuntimeAssembly?.TryGetBundle<MonikerSwayBehaviorMicroBundle>(
            (ulong)MonikerSwayBehaviorMicroBundle.BundleId, out _) == true
            ? MonikerSwayBehaviorMicroBundle.PresentationClass
            : null;

    public LivingGuiExperienceMicroBundle? PrimaryExperienceComposition =>
        RuntimeAssembly?.TryGetBundle<LivingGuiExperienceMicroBundle>(
            LivingGuiExperienceMicroBundle.BundleId, out var primary) == true
            ? primary
            : null;

    public AiExchangeCompositionBundle? AiExchangeComposition =>
        _capabilityRuntimeAssemblies.Values
            .Select(assembly => assembly.TryGetBundle<AiExchangeCompositionBundle>(
                AiExchangeCompositionBundle.BundleId, out var ai) ? ai : null)
            .FirstOrDefault(ai => ai is not null);

    public WorkshopExperienceService(
        HttpClient httpClient,
        HubRuntime hubRuntime,
        FSMManagerService executionHost,
        WorkshopExperienceCatalog experienceCatalog,
        Uri? experienceArtifactBaseUri = null,
        string? initialManifestPath = null,
        TimeSpan? manifestFetchTimeout = null)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        if (manifestFetchTimeout is { } configuredTimeout && configuredTimeout <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(manifestFetchTimeout), "Manifest fetch timeout must be positive.");
        _manifestFetchTimeout = manifestFetchTimeout ?? TimeSpan.FromSeconds(DefaultManifestFetchTimeoutSeconds);
        _hubRuntime = hubRuntime ?? throw new ArgumentNullException(nameof(hubRuntime));
        _executionHost = executionHost ?? throw new ArgumentNullException(nameof(executionHost));
        _experienceCatalog = experienceCatalog ?? throw new ArgumentNullException(nameof(experienceCatalog));
        _artifactUriResolver = new ExperienceArtifactUriResolver(experienceArtifactBaseUri);
        _initialManifestPath = string.IsNullOrWhiteSpace(initialManifestPath)
            ? DefaultManifestPath
            : initialManifestPath;
        ValidateManifestPath(_initialManifestPath);
        ActiveManifestPath = _initialManifestPath;
    }

    public async Task InitializeAsync(bool returningVisitor = false, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        if (IsInitialized)
            return;

        IsFirstVisit = !returningVisitor;
        SetState("ManifestLoading");
        await SwitchManifestAsync(_initialManifestPath, cancellationToken);
    }

    /// <summary>
    /// Loads and composes a candidate host manifest, then serializes its activation.
    /// Before the commit point, injected and operational activation failures restore the prior
    /// Hub manifest registries, execution adapter, manifest selection, RuntimeAssembly, and
    /// named assembly maps when rollback operations complete successfully. If rollback itself
    /// fails, the activation and rollback exceptions are surfaced together and candidate objects
    /// are retained because their active ownership cannot be established safely. The stable Hub
    /// and PageFSM instances are preserved. Old runtime bundles are retired only after commit,
    /// with reference-identity deduplication; StateChanged is post-commit.
    /// Manifest paths are relative and traversal-free. By default they resolve against
    /// the HttpClient base address; an explicitly configured HTTPS artifact base URI can
    /// point at a public static host such as Azure Blob Storage. Executable MicroBundles
    /// remain resolved by the trusted repository/provider boundary, not URLs.
    /// </summary>
    public async Task SwitchManifestAsync(string manifestPath, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ValidateManifestPath(manifestPath);
        await _manifestSwitchGate.WaitAsync(cancellationToken);
        try
        {
            ThrowIfDisposed();
            await SwitchManifestCoreAsync(manifestPath, cancellationToken);
        }
        finally
        {
            _manifestSwitchGate.Release();
        }
    }

    private async Task SwitchManifestCoreAsync(string manifestPath, CancellationToken cancellationToken)
    {
        RuntimeAssembly? candidatePrimary = null;
        var candidateHubAssemblies = new Dictionary<string, RuntimeAssembly>(StringComparer.OrdinalIgnoreCase);
        var candidateCapabilities = new Dictionary<string, RuntimeAssembly>(StringComparer.OrdinalIgnoreCase);
        HubBundle? candidateHubBundle = null;
        var activated = false;
        var rollbackSucceeded = true;

        try
        {
            var manifestUri = _artifactUriResolver.Resolve(manifestPath);
            var manifestJson = await ReadManifestJsonAsync(manifestUri, cancellationToken);
            var candidateManifest = WebPageHostManifestParser.Parse(manifestJson);

            if (candidateManifest.Startup is not { Count: > 0 })
                throw new InvalidOperationException("The selected host manifest contains no startup Experience.");
            if (candidateManifest.Running is not { Count: > 0 })
                throw new InvalidOperationException("The selected host manifest contains no primary running Experience.");

            var startupExperience = candidateManifest.Startup[0];
            var primaryExperience = candidateManifest.Running[0];
            if (primaryExperience.MicroBundles is not { Count: > 0 } primaryBundles)
                throw new InvalidOperationException("The manifest-selected primary Experience has no MicroBundles.");

            var declaredPrimaryBundleIds = primaryBundles.Select(bundle => bundle.BundleId).ToHashSet();
            var experienceMatches = _experienceCatalog.Experiences
                .Where(experience => experience.MicroBundleIds.Count > 0 &&
                    experience.MicroBundleIds.All(declaredPrimaryBundleIds.Contains))
                .ToArray();
            if (experienceMatches.Length != 1)
                throw new InvalidOperationException(experienceMatches.Length == 0
                    ? $"No registered Workshop Experience matches primary MicroBundles: {string.Join(", ", declaredPrimaryBundleIds.Order())}."
                    : $"Multiple Workshop Experiences match primary MicroBundles: {string.Join(", ", declaredPrimaryBundleIds.Order())}.");
            var candidateSelectedExperience = experienceMatches[0];

            var generation = checked(++_runtimeGeneration);
            var runtimeBase = checked(generation * 1000UL);
            var roots = primaryBundles.Select(root => root.ToRuntimeManifestEntry()).ToList();
            if (startupExperience.MicroBundles is { Count: > 0 } startupBundles)
                roots.InsertRange(0, startupBundles.Select(root => root.ToRuntimeManifestEntry()));

            candidatePrimary = _compositionSystem.Execute(new RuntimeManifest(
                RuntimeId: runtimeBase + 1,
                Bundles: roots.ToArray()));

            var hasMoniker = candidatePrimary.TryGetBundle<MonikerMicroBundle>(
                (ulong)MonikerMicroBundle.BundleId, out _);
            var hasPrimary = candidatePrimary.TryGetBundle<LivingGuiExperienceMicroBundle>(
                LivingGuiExperienceMicroBundle.BundleId, out _);
            var startupSelected = startupExperience.MicroBundles is { Count: > 0 };
            var hasMonikerExperience = !startupSelected ||
                candidatePrimary.TryGetBundle<MonikerExperienceMicroBundle>(
                    (ulong)MonikerExperienceMicroBundle.BundleId, out _);
            var hasSwayBehavior = !startupSelected ||
                candidatePrimary.TryGetBundle<MonikerSwayBehaviorMicroBundle>(
                    (ulong)MonikerSwayBehaviorMicroBundle.BundleId, out _);

            if (!hasMonikerExperience || !hasSwayBehavior || !hasMoniker || !hasPrimary)
                throw new InvalidOperationException(
                    "FSM_COS did not compose the selected Moniker Experience, stationary Moniker, sway behavior, and primary Experience.");

            var candidateExecutionRuntime = _executionHost.PrepareManifestExecution(
                candidateSelectedExperience,
                candidatePrimary);

            ComposeManifestHubBundles(candidateManifest, runtimeBase, candidateHubAssemblies);
            ComposeManifestCapabilities(candidateManifest, runtimeBase, candidateCapabilities);

            if (candidatePrimary.TryGetBundle<MonikerMicroBundle>(
                    (ulong)MonikerMicroBundle.BundleId, out var moniker) &&
                moniker is HubBundle hubBundle)
            {
                candidateHubBundle = hubBundle;
            }

            var candidateDemonstrations = new DemonstrationRegistry(
                candidateManifest.Demonstrations,
                hostCapabilities: ["WebPage", "Browser"]);

            var oldPrimary = RuntimeAssembly;
            var oldHubAssemblies = _hubRuntimeAssemblies.ToArray();
            var oldCapabilities = _capabilityRuntimeAssemblies.ToArray();
            var oldHubBundles = _hubRuntime.Hub.LoadedBundles.Cast<object>()
                .Concat(_hubRuntime.Hub.AvailableBundles.Cast<object>())
                .Distinct(ReferenceEqualityComparer.Instance)
                .ToArray();
            var oldHubRuntime = _hubRuntime.CaptureManifestRuntime();
            var oldExecutionRuntime = _executionHost.ExecutionRuntime;
            var oldManifest = Manifest;
            var oldDemonstrations = Demonstrations;
            var oldCurrentManifestExperience = CurrentManifestExperience;
            var oldPrimaryManifestExperience = PrimaryManifestExperience;
            var oldSelectedExperience = SelectedExperience;
            var oldActiveManifestPath = ActiveManifestPath;
            var oldIsInitialized = IsInitialized;
            var oldIsDeepDive = IsDeepDive;
            var oldLastManifestError = LastManifestError;
            var oldCurrentState = CurrentState;

            try
            {
                _hubRuntime.ActivateManifestBundle(candidateHubBundle);
                ActivationCheckpoint?.Invoke("HubActivated");
                _executionHost.ActivateExecutionRuntime(candidateExecutionRuntime);
                ActivationCheckpoint?.Invoke("ExecutionRuntimeActivated");
                Manifest = candidateManifest;
                Demonstrations = candidateDemonstrations;
                CurrentManifestExperience = startupExperience;
                PrimaryManifestExperience = primaryExperience;
                SelectedExperience = candidateSelectedExperience;
                RuntimeAssembly = candidatePrimary;
                ReplaceAssemblies(_hubRuntimeAssemblies, candidateHubAssemblies);
                ReplaceAssemblies(_capabilityRuntimeAssemblies, candidateCapabilities);
                ActiveManifestPath = manifestPath;
                IsInitialized = true;
                IsDeepDive = false;
                LastManifestError = null;
                ActivationCheckpoint?.Invoke("ManifestStateAssigned");
                activated = true;
            }
            catch (Exception activationException)
            {
                try
                {
                    _hubRuntime.RestoreManifestRuntime(oldHubRuntime);
                    _executionHost.RestoreExecutionRuntime(oldExecutionRuntime);
                    Manifest = oldManifest;
                    Demonstrations = oldDemonstrations;
                    CurrentManifestExperience = oldCurrentManifestExperience;
                    PrimaryManifestExperience = oldPrimaryManifestExperience;
                    SelectedExperience = oldSelectedExperience;
                    RuntimeAssembly = oldPrimary;
                    ReplaceAssemblies(_hubRuntimeAssemblies, oldHubAssemblies.ToDictionary(
                        pair => pair.Key, pair => pair.Value, StringComparer.OrdinalIgnoreCase));
                    ReplaceAssemblies(_capabilityRuntimeAssemblies, oldCapabilities.ToDictionary(
                        pair => pair.Key, pair => pair.Value, StringComparer.OrdinalIgnoreCase));
                    ActiveManifestPath = oldActiveManifestPath;
                    IsInitialized = oldIsInitialized;
                    IsDeepDive = oldIsDeepDive;
                    LastManifestError = oldLastManifestError;
                    CurrentState = oldCurrentState;
                }
                catch (Exception rollbackException)
                {
                    rollbackSucceeded = false;
                    throw new AggregateException(
                        "Manifest activation failed and the previous runtime could not be fully restored.",
                        activationException,
                        rollbackException);
                }

                throw;
            }

            DisposeRuntimeObjects(
                (oldPrimary?.Bundles ?? Array.Empty<DomainMicroBundle>()).Cast<object>()
                    .Concat(oldHubAssemblies.SelectMany(pair => pair.Value.Bundles).Cast<object>())
                    .Concat(oldCapabilities.SelectMany(pair => pair.Value.Bundles).Cast<object>())
                    .Concat(oldHubBundles));
            SetState("Moniker");
        }
        catch (Exception exception)
        {
            if (!activated)
            {
                LastManifestError = exception.Message;
                if (rollbackSucceeded)
                {
                    DisposeCandidateRuntime(
                        candidatePrimary,
                        candidateHubAssemblies.Values,
                        candidateCapabilities.Values,
                        Array.Empty<object>());
                }
            }
            throw;
        }
    }

    private void ComposeManifestHubBundles(
        WebPageHostManifest manifest,
        ulong runtimeBase,
        IDictionary<string, RuntimeAssembly> assemblies)
    {
        var hubItems = manifest.Hub ?? Array.Empty<WebPageManifestHubItem>();
        for (var index = 0; index < hubItems.Count; index++)
        {
            var item = hubItems[index];
            if (item.MicroBundles is not { Count: > 0 } roots)
                continue;

            assemblies[item.Name] = _compositionSystem.Execute(new RuntimeManifest(
                RuntimeId: runtimeBase + 100UL + (ulong)index,
                Bundles: roots.Select(root => root.ToRuntimeManifestEntry()).ToArray()));
        }
    }

    private void ComposeManifestCapabilities(
        WebPageHostManifest manifest,
        ulong runtimeBase,
        IDictionary<string, RuntimeAssembly> assemblies)
    {
        var capabilities = manifest.Capabilities ?? Array.Empty<WebPageManifestCapability>();
        var index = 0UL;
        foreach (var capability in capabilities)
        {
            if (capability.MicroBundles is not { Count: > 0 } roots)
                continue;

            assemblies[capability.Name] = _compositionSystem.Execute(new RuntimeManifest(
                RuntimeId: runtimeBase + 200UL + index,
                Bundles: roots.Select(root => root.ToRuntimeManifestEntry()).ToArray()));
            index++;
        }
    }

    private static void ReplaceAssemblies(
        IDictionary<string, RuntimeAssembly> destination,
        IReadOnlyDictionary<string, RuntimeAssembly> source)
    {
        destination.Clear();
        foreach (var pair in source)
            destination.Add(pair.Key, pair.Value);
    }

    private void DisposeCandidateRuntime(
        RuntimeAssembly? primary,
        IEnumerable<RuntimeAssembly> hubAssemblies,
        IEnumerable<RuntimeAssembly> capabilities,
        IEnumerable<object> hubBundles)
    {
        DisposeRuntimeObjects(
            (primary?.Bundles ?? Array.Empty<DomainMicroBundle>()).Cast<object>()
                .Concat(hubAssemblies.SelectMany(assembly => assembly.Bundles).Cast<object>())
                .Concat(capabilities.SelectMany(assembly => assembly.Bundles).Cast<object>())
                .Concat(hubBundles));
    }

    internal void DisposeRuntimeObjects(IEnumerable<object> objects)
    {
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        foreach (var value in objects)
        {
            if (!seen.Add(value) || value is not IDisposable disposable)
                continue;

            try
            {
                disposable.Dispose();
                RuntimeObjectDisposed?.Invoke(value);
            }
            catch (Exception exception)
            {
                LastRuntimeCleanupError = exception.Message;
            }
        }
    }

    private static void ValidateManifestPath(string manifestPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(manifestPath);
        if (manifestPath.StartsWith("//", StringComparison.Ordinal) ||
            manifestPath.StartsWith("/", StringComparison.Ordinal) ||
            manifestPath.Contains("://", StringComparison.Ordinal) ||
            manifestPath.Contains('\\') ||
            manifestPath.Contains('?') ||
            manifestPath.Contains('#') ||
            manifestPath.Split('/').Any(segment => segment is "." or "..") ||
            manifestPath.Any(char.IsControl))
        {
            throw new ArgumentException(
                "Manifest selection must be a same-origin relative asset path without traversal, query, or fragment.",
                nameof(manifestPath));
        }
    }

    public void RequestEntry()
    {
        if (Manifest is null)
            throw new InvalidOperationException("The Workshop manifest must be composed before entry.");
    }

    /// <summary>Reloads and recomposes the currently active manifest from its configured source.</summary>
    public async Task RestartFromManifestAsync(bool deepDive, CancellationToken cancellationToken = default)
    {
        if (Manifest is null)
            throw new InvalidOperationException("The Workshop manifest must be composed before restarting.");

        await SwitchManifestAsync(ActiveManifestPath, cancellationToken);
        IsDeepDive = deepDive;
    }

    public void SetCriticalMassReached() => SetState("CriticalMass");

    public void SetState(string state)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(state);
        if (CurrentState == state)
            return;

        CurrentState = state;
        StateChanged?.Invoke();
    }

    private async Task<string> ReadManifestJsonAsync(Uri manifestUri, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_manifestFetchTimeout);
        var fetchToken = timeout.Token;

        using var response = await _httpClient.GetAsync(
            manifestUri,
            HttpCompletionOption.ResponseHeadersRead,
            fetchToken);
        response.EnsureSuccessStatusCode();

        var mediaType = response.Content.Headers.ContentType?.MediaType;
        if (mediaType is null ||
            (!string.Equals(mediaType, "application/json", StringComparison.OrdinalIgnoreCase) &&
             !mediaType.EndsWith("+json", StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidDataException(
                $"Experience manifest must use a JSON content type; received '{mediaType ?? "missing"}'.");
        }

        if (response.Content.Headers.ContentLength is > MaxManifestBytes)
            throw new InvalidDataException($"Experience manifest exceeds the {MaxManifestBytes}-byte limit.");

        await using var stream = await response.Content.ReadAsStreamAsync(fetchToken);
        using var content = new MemoryStream();
        var buffer = new byte[81920];
        int bytesRead;
        while ((bytesRead = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length), fetchToken)) > 0)
        {
            if (content.Length + bytesRead > MaxManifestBytes)
                throw new InvalidDataException($"Experience manifest exceeds the {MaxManifestBytes}-byte limit.");

            await content.WriteAsync(buffer.AsMemory(0, bytesRead), fetchToken);
        }

        return Encoding.UTF8.GetString(content.ToArray());
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        DisposeCandidateRuntime(
            RuntimeAssembly,
            _hubRuntimeAssemblies.Values,
            _capabilityRuntimeAssemblies.Values,
            _hubRuntime.Hub.LoadedBundles.Cast<object>()
                .Concat(_hubRuntime.Hub.AvailableBundles.Cast<object>()));
        _hubRuntimeAssemblies.Clear();
        _capabilityRuntimeAssemblies.Clear();
        RuntimeAssembly = null;
        Manifest = null;
    }
}

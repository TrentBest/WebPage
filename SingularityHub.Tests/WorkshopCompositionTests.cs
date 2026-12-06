using System.Net;
using System.Net.Http;
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.Infrastructure.Hub;
using TheSingularityWorkshop.Services;
using TheSingularityWorkshop.Workshop.Composition;
using TheSingularityWorkshop.Workshop.Rendering;
using TheSingularityWorkshop.Workshop.MicroBundles;
using Xunit;

namespace SingularityHub.Tests;

public sealed class WorkshopCompositionTests
{
    [Fact(DisplayName = "Manifest startup composes the primary Experience and its Moniker dependency")]
    public async Task ManifestStartupComposesPrimaryExperienceAndDependency()
    {
        var hubKernel = new TheSingularityWorkshop.SingularityHub.SingularityHub();
        using var executionHost = new FSMManagerService(hubKernel);
        using var experience = CreateService(executionHost, hubKernel);

        await experience.InitializeAsync();

        Assert.Equal("Moniker", experience.CurrentState);
        Assert.NotNull(experience.RuntimeAssembly);
        Assert.True(experience.RuntimeAssembly!.TryGetBundle<MonikerExperienceMicroBundle>(
            (ulong)MonikerExperienceMicroBundle.BundleId, out _));
        Assert.True(experience.RuntimeAssembly.TryGetBundle<MonikerSwayBehaviorMicroBundle>(
            (ulong)MonikerSwayBehaviorMicroBundle.BundleId, out var sway));
        Assert.NotNull(sway?.Composition);
        Assert.Equal(MonikerSwayBehaviorMicroBundle.PresentationClass, experience.MonikerBehaviorClass);
        Assert.True(experience.RuntimeAssembly.TryGetBundle<MonikerMicroBundle>(
            (ulong)MonikerMicroBundle.BundleId,
            out var moniker));
        Assert.True(experience.RuntimeAssembly.TryGetBundle<LivingGuiExperienceMicroBundle>(
            LivingGuiExperienceMicroBundle.BundleId,
            out _));
        Assert.NotNull(moniker?.Composition);
        Assert.Same(moniker!.Composition, experience.MonikerComposition);
        Assert.True(experience.CapabilityRuntimeAssemblies.TryGetValue("Rendering", out var renderingAssembly));
        Assert.True(renderingAssembly!.TryGetBundle<RenderingMicroBundle>(
            RenderingMicroBundle.BundleId,
            out var renderingBundle));
        Assert.NotNull(renderingBundle?.Protocol);
        Assert.NotNull(renderingBundle?.Grammar);
    }

    [Fact(DisplayName = "Manifest composition does not advance the PageFSM landing lifecycle")]
    public async Task ManifestCompositionDoesNotAdvanceLandingLifecycle()
    {
        var hubKernel = new TheSingularityWorkshop.SingularityHub.SingularityHub();
        using var executionHost = new FSMManagerService(hubKernel);
        using var experience = CreateService(executionHost, hubKernel);

        await experience.InitializeAsync();
        Assert.Equal("Moniker", experience.CurrentState);

        experience.RequestEntry();

        Assert.Equal("Moniker", experience.CurrentState);
        Assert.NotNull(experience.RuntimeAssembly);
    }

    [Theory]
    [InlineData("HubActivated")]
    [InlineData("ExecutionRuntimeActivated")]
    [InlineData("ManifestStateAssigned")]
    public async Task FailedManifestActivationRestoresThePreviousRuntime(string checkpoint)
    {
        var hubKernel = new TheSingularityWorkshop.SingularityHub.SingularityHub();
        using var executionHost = new FSMManagerService(hubKernel);
        using var experience = CreateService(executionHost, hubKernel);

        await experience.InitializeAsync();

        var priorManifest = experience.Manifest;
        var priorDemonstrations = experience.Demonstrations;
        var priorManifestExperience = experience.CurrentManifestExperience;
        var priorPrimaryManifestExperience = experience.PrimaryManifestExperience;
        var priorAssembly = experience.RuntimeAssembly;
        var priorExperience = experience.SelectedExperience;
        var priorExecutionRuntime = executionHost.ExecutionRuntime;
        var priorHubBundles = hubKernel.LoadedBundles.ToArray();
        var priorAvailableHubBundles = hubKernel.AvailableBundles.ToArray();
        var priorCapabilities = experience.CapabilityRuntimeAssemblies.ToDictionary(pair => pair.Key, pair => pair.Value);
        var priorHubAssemblies = experience.HubRuntimeAssemblies.ToDictionary(pair => pair.Key, pair => pair.Value);
        var priorPath = experience.ActiveManifestPath;

        experience.ActivationCheckpoint = stage =>
        {
            if (stage == checkpoint)
                throw new InvalidOperationException($"Injected activation failure at {stage}.");
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            experience.SwitchManifestAsync("alternate.manifest.json"));

        Assert.Same(priorManifest, experience.Manifest);
        Assert.Same(priorDemonstrations, experience.Demonstrations);
        Assert.Same(priorManifestExperience, experience.CurrentManifestExperience);
        Assert.Same(priorPrimaryManifestExperience, experience.PrimaryManifestExperience);
        Assert.Same(priorAssembly, experience.RuntimeAssembly);
        Assert.Same(priorExperience, experience.SelectedExperience);
        Assert.Same(priorExecutionRuntime, executionHost.ExecutionRuntime);
        Assert.Equal(priorPath, experience.ActiveManifestPath);
        Assert.Equal(priorHubBundles, hubKernel.LoadedBundles);
        Assert.Equal(priorAvailableHubBundles, hubKernel.AvailableBundles);
        Assert.Equal(priorCapabilities.Count, experience.CapabilityRuntimeAssemblies.Count);
        foreach (var pair in priorCapabilities)
            Assert.Same(pair.Value, experience.CapabilityRuntimeAssemblies[pair.Key]);
        Assert.Equal(priorHubAssemblies.Count, experience.HubRuntimeAssemblies.Count);
        foreach (var pair in priorHubAssemblies)
            Assert.Same(pair.Value, experience.HubRuntimeAssemblies[pair.Key]);
        Assert.Equal("Moniker", experience.CurrentState);
    }

    [Fact(DisplayName = "Failed manifest activation disposes the candidate Hub bundle exactly once")]
    public async Task FailedManifestActivationDisposesCandidateHubBundleExactlyOnce()
    {
        var hubKernel = new TheSingularityWorkshop.SingularityHub.SingularityHub();
        using var executionHost = new FSMManagerService(hubKernel);
        using var experience = CreateService(executionHost, hubKernel);

        await experience.InitializeAsync();

        var priorExperience = experience.SelectedExperience;
        TheSingularityWorkshop.SingularityHub.IMicroBundle? candidateBundle = null;
        var disposalCount = 0;
        experience.ActivationCheckpoint = stage =>
        {
            if (stage != "HubActivated")
                return;

            candidateBundle = Assert.Single(hubKernel.LoadedBundles);
            experience.RuntimeObjectDisposed = disposed =>
            {
                if (ReferenceEquals(disposed, candidateBundle))
                    disposalCount++;
            };
            throw new InvalidOperationException("Injected activation failure after candidate Hub activation.");
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            experience.SwitchManifestAsync("alternate.manifest.json"));

        Assert.NotNull(candidateBundle);
        Assert.Equal(1, disposalCount);
        Assert.DoesNotContain(hubKernel.LoadedBundles, bundle => ReferenceEquals(bundle, candidateBundle));
        Assert.Equal("Moniker", experience.CurrentState);
        Assert.Same(priorExperience, experience.SelectedExperience);
    }

    [Fact]
    public async Task SuccessfulManifestSwitchCommitsTheNewRuntimeAsOneSet()
    {
        var hubKernel = new TheSingularityWorkshop.SingularityHub.SingularityHub();
        using var executionHost = new FSMManagerService(hubKernel);
        using var experience = CreateService(executionHost, hubKernel);

        await experience.InitializeAsync();

        var priorManifest = experience.Manifest;
        var priorDemonstrations = experience.Demonstrations;
        var priorStartupExperience = experience.CurrentManifestExperience;
        var priorPrimaryManifestExperience = experience.PrimaryManifestExperience;
        var priorAssembly = experience.RuntimeAssembly;
        var priorExecutionRuntime = executionHost.ExecutionRuntime;
        var priorCapabilities = experience.CapabilityRuntimeAssemblies.ToDictionary(
            pair => pair.Key, pair => pair.Value);
        var priorHubAssemblies = experience.HubRuntimeAssemblies.ToDictionary(
            pair => pair.Key, pair => pair.Value);
        var priorHubBundle = hubKernel.LoadedBundles.Single();

        await experience.SwitchManifestAsync("alternate.manifest.json");

        Assert.NotSame(priorManifest, experience.Manifest);
        Assert.NotSame(priorDemonstrations, experience.Demonstrations);
        Assert.NotSame(priorStartupExperience, experience.CurrentManifestExperience);
        Assert.NotSame(priorPrimaryManifestExperience, experience.PrimaryManifestExperience);
        Assert.NotSame(priorAssembly, experience.RuntimeAssembly);
        Assert.NotSame(priorExecutionRuntime, executionHost.ExecutionRuntime);
        Assert.Same(experience.RuntimeAssembly, executionHost.ExecutionRuntime.RuntimeAssembly);
        Assert.Same(experience.SelectedExperience, executionHost.ExecutionRuntime.Experience);
        Assert.Equal(priorCapabilities.Keys.Order(), experience.CapabilityRuntimeAssemblies.Keys.Order());
        foreach (var pair in priorCapabilities)
            Assert.NotSame(pair.Value, experience.CapabilityRuntimeAssemblies[pair.Key]);
        Assert.True(experience.CapabilityRuntimeAssemblies.TryGetValue("Rendering", out var renderingAssembly));
        Assert.True(renderingAssembly!.TryGetBundle<RenderingMicroBundle>(
            RenderingMicroBundle.BundleId, out var renderingBundle));
        Assert.NotNull(renderingBundle?.Protocol);
        Assert.Equal(priorHubAssemblies.Keys.Order(), experience.HubRuntimeAssemblies.Keys.Order());
        Assert.Equal("alternate.manifest.json", experience.ActiveManifestPath);
        Assert.Equal("Moniker", experience.CurrentState);
        Assert.DoesNotContain(hubKernel.LoadedBundles, bundle => ReferenceEquals(bundle, priorHubBundle));
        Assert.Single(hubKernel.LoadedBundles);
        Assert.True(experience.RuntimeAssembly!.TryGetBundle<MonikerMicroBundle>(
            (ulong)MonikerMicroBundle.BundleId, out var activeMoniker));
        Assert.Same(activeMoniker, hubKernel.LoadedBundles.Single());
    }

    [Fact]
    public async Task SuccessfulManifestSwitchDisposesRetiredHubRuntimeObjectsExactlyOnce()
    {
        var hubKernel = new TheSingularityWorkshop.SingularityHub.SingularityHub();
        using var executionHost = new FSMManagerService(hubKernel);
        using var experience = CreateService(executionHost, hubKernel);

        await experience.InitializeAsync();

        var retiredBundle = new CountingHubBundle(99001);
        Assert.True(hubKernel.RegisterBundle(retiredBundle));
        Assert.True(hubKernel.LoadBundle(retiredBundle));

        await experience.SwitchManifestAsync("alternate.manifest.json");

        Assert.Equal(1, retiredBundle.DisposeCount);
        Assert.DoesNotContain(hubKernel.LoadedBundles, bundle => ReferenceEquals(bundle, retiredBundle));
    }

    [Fact]
    public void RuntimeObjectCleanupDisposesRepeatedReferencesExactlyOnce()
    {
        var hubKernel = new TheSingularityWorkshop.SingularityHub.SingularityHub();
        using var executionHost = new FSMManagerService(hubKernel);
        using var experience = CreateService(executionHost, hubKernel);
        var disposable = new CountingDisposable();

        experience.DisposeRuntimeObjects([disposable, disposable, new object()]);

        Assert.Equal(1, disposable.DisposeCount);
    }

    [Fact(DisplayName = "FSM_COS composes ProtocolAI and GrammarAI into an extractable exchange")]
    public void ExplicitlyComposesAiExchange()
    {
        var compositionSystem = new FsmCos(new WorkshopCompositionCatalog());

        var runtime = compositionSystem.Execute(new RuntimeManifest(
            RuntimeId: 4001UL,
            Bundles: new[]
            {
                new MicroBundleManifestEntry(AiExchangeCompositionBundle.BundleId, "0.1.0")
            }));

        var ai = runtime.TryGetBundle<AiExchangeCompositionBundle>(
            AiExchangeCompositionBundle.BundleId,
            out var aiBundle)
            ? aiBundle
            : null;

        Assert.NotNull(ai);
        Assert.NotNull(ai!.Protocol);
        Assert.NotNull(ai.Grammar);
        Assert.NotNull(ai.ExchangeText);
        Assert.Contains("PROTOCOL", ai.ExchangeText!, StringComparison.Ordinal);
        Assert.Contains("GRAMMAR", ai.ExchangeText!, StringComparison.Ordinal);
        Assert.Contains("Copy to Clipboard", ai.Composition!.Find("ai-copy-to-clipboard").Text);
        Assert.Equal("ai.copy-to-clipboard", ai.Composition.Find("ai-copy-to-clipboard").Properties["command"]);
        Assert.Contains("Paste from Clipboard", ai.Composition.Find("ai-paste-from-clipboard").Text);
        Assert.Equal("ai.paste-from-clipboard", ai.Composition.Find("ai-paste-from-clipboard").Properties["command"]);
    }

    [Fact(DisplayName = "FSM_COS composes the Rendering tab and its AI semantic dependencies")]
    public void RenderingTabComposesSemanticAiBoundary()
    {
        var compositionSystem = new FsmCos(new WorkshopCompositionCatalog());

        var runtime = compositionSystem.Execute(new RuntimeManifest(
            RuntimeId: 4100UL,
            Bundles: new[]
            {
                new MicroBundleManifestEntry(RenderingMicroBundle.BundleId, "0.1.0")
            }));

        Assert.True(runtime.TryGetBundle<RenderingMicroBundle>(
            RenderingMicroBundle.BundleId,
            out var rendering));

        Assert.NotNull(rendering);
        Assert.NotNull(rendering!.Protocol);
        Assert.NotNull(rendering.Grammar);
        Assert.Contains("PERCEPTION_BAND", rendering.AiObservationText!, StringComparison.Ordinal);
        Assert.Contains("AI OBSERVATION", rendering.Composition!.Find("rendering-ai-observation").Properties["label"]);
        Assert.Contains(runtime.Bundles, bundle => bundle.Id == AiExchangeCompositionBundle.ProtocolBundleId);
        Assert.Contains(runtime.Bundles, bundle => bundle.Id == AiExchangeCompositionBundle.GrammarBundleId);
    }

    [Fact(DisplayName = "Explicit FSM_COS AI composition includes its dependency closure")]
    public void ExplicitAiCompositionIncludesClosure()
    {
        var compositionSystem = new FsmCos(new WorkshopCompositionCatalog());

        var runtime = compositionSystem.Execute(new RuntimeManifest(
            RuntimeId: 4002UL,
            Bundles: new[]
            {
                new MicroBundleManifestEntry(AiExchangeCompositionBundle.BundleId, "0.1.0")
            }));

        Assert.Contains(runtime.Bundles, bundle => bundle.Id == AiExchangeCompositionBundle.ProtocolBundleId);
        Assert.Contains(runtime.Bundles, bundle => bundle.Id == AiExchangeCompositionBundle.GrammarBundleId);
        Assert.Contains(runtime.Bundles, bundle => bundle.Id == AiExchangeCompositionBundle.BundleId);
    }

    private static WorkshopExperienceService CreateService(
        FSMManagerService executionHost,
        TheSingularityWorkshop.SingularityHub.SingularityHub hubKernel)
    {
        var client = new HttpClient(new ManifestHandler())
        {
            BaseAddress = new Uri("https://webpage.test/")
        };

        return new WorkshopExperienceService(
            client, new HubRuntime(hubKernel), executionHost, new WorkshopExperienceCatalog());
    }

    private sealed class CountingHubBundle(ulong id) : TheSingularityWorkshop.SingularityHub.IMicroBundle, IDisposable
    {
        public ulong Id { get; } = id;
        public TheSingularityWorkshop.SingularityHub.OntologySignature Ontology { get; } = new(1, 2, 3, 4, 5, 6, 7, 8, 9);
        public TheSingularityWorkshop.SingularityHub.BundleVersion Version { get; } = new(1, 0, 0);
        public IReadOnlyList<ulong> Dependencies { get; } = Array.Empty<ulong>();
        public int DisposeCount { get; private set; }
        public void LoadBundle(TheSingularityWorkshop.SingularityHub.IArbitrator arbitrator) { }
        public bool Arbitrate(TheSingularityWorkshop.SingularityHub.IArbitrator arbitrator, int roundIndex) => false;
        public void Dispose() => DisposeCount++;
    }

    private sealed class CountingDisposable : IDisposable
    {
        public int DisposeCount { get; private set; }
        public void Dispose() => DisposeCount++;
    }

    private sealed class ManifestHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            const string manifest = """
            {
              "manifestId": "webpage-host",
              "version": "1.0.0",
              "startup": [
                { "name": "THE SINGULARITY WORKSHOP", "kind": "Moniker", "microBundles": [{ "bundleId": 2101, "version": "1.0.0" }], "presentationSeconds": 3 }
              ],
              "hub": [
                {
                  "name": "AnyApp",
                  "kind": "Host",
                  "description": "Desktop host architecture",
                  "deploymentUrl": null,
                  "aboutUrl": "/about-us",
                  "bridgeEndpoint": null,
                  "route": "/anyapp",
                  "microBundles": []
                }
              ],
              "capabilities": [
                {
                  "name": "Rendering",
                  "microBundles": [{ "bundleId": 4100, "version": "0.1.0" }]
                }
              ],
              "running": [
                { "name": "LIVING GUI", "kind": "Primary", "microBundles": [{ "bundleId": 2102, "version": "1.0.0" }], "presentationSeconds": 0 }
              ],
              "deepDive": {
                "experience": "LIVING GUI",
                "restartFromManifest": true,
                "telemetry": true
              }
            }
            """;

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(manifest, System.Text.Encoding.UTF8, "application/json")
            });
        }
    }
}
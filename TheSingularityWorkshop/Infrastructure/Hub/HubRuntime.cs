using HubKernel = TheSingularityWorkshop.SingularityHub.SingularityHub;
using HubBundle = TheSingularityWorkshop.SingularityHub.IMicroBundle;

namespace TheSingularityWorkshop.Infrastructure.Hub;

/// <summary>Stable per-session adapter for the Hub kernel and active manifest bundle set.</summary>
public sealed class HubRuntime
{
    public HubRuntime(HubKernel hub)
    {
        Hub = hub ?? throw new ArgumentNullException(nameof(hub));
    }

    /// <summary>The stable Hub instance shared with PageFSM for this browser session.</summary>
    public HubKernel Hub { get; }
    public int ArbitrationMutations { get; private set; }

    /// <summary>Runs bounded Hub arbitration for the active manifest.</summary>
    public int ArbitrateManifest()
    {
        ArbitrationMutations = Hub.ExecuteArbitrationPipeline();
        return ArbitrationMutations;
    }

    /// <summary>
    /// Captures manifest-owned Hub state without replacing the Hub object itself.
    /// PageFSM holds this Hub instance for its lifetime, so preserving object identity is required.
    /// The snapshot excludes process-group scheduler state.
    /// </summary>
    public ManifestRuntimeSnapshot CaptureManifestRuntime() =>
        new(Hub.CaptureManifestRuntime(), ArbitrationMutations);

    /// <summary>Restores the manifest-owned Hub state and arbitration result captured by this runtime.</summary>
    public void RestoreManifestRuntime(ManifestRuntimeSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        Hub.RestoreManifestRuntime(snapshot.HubSnapshot);
        ArbitrationMutations = snapshot.ArbitrationMutations;
    }

    /// <summary>Opaque snapshot of the Hub state owned by this host adapter.</summary>
    public sealed record ManifestRuntimeSnapshot(
        HubKernel.ManifestRuntimeSnapshot HubSnapshot,
        int ArbitrationMutations);

    /// <summary>
    /// Activates a manifest bundle. Any activation failure restores the complete previous
    /// manifest-owned Hub state, including registries, routes, configuration, and audit.
    /// </summary>
    public int ActivateManifestBundle(HubBundle? bundle)
    {
        var previous = CaptureManifestRuntime();
        try
        {
            Hub.ResetManifestRuntime();

            if (bundle is not null && !Hub.LoadBundle(bundle))
                throw new InvalidOperationException($"The active Hub could not load MicroBundle {bundle.Id}.");

            ArbitrationMutations = Hub.ExecuteArbitrationPipeline();
            return ArbitrationMutations;
        }
        catch
        {
            RestoreManifestRuntime(previous);
            throw;
        }
    }
}

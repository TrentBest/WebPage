using TheSingularityWorkshop.SingularityHub;
using Xunit;

namespace SingularityHub.Tests;

public sealed class ManifestRuntimeSnapshotTests
{
    [Fact]
    public void RestoreManifestRuntimeRestoresManifestRegistriesAndPreservesSessionScheduler()
    {
        var hub = new TheSingularityWorkshop.SingularityHub.SingularityHub();
        var bundle = new SnapshotTestBundle(41);
        Assert.True(hub.RegisterBundle(bundle));
        Assert.True(hub.LoadBundle(bundle));
        hub.MapWarehouseIdentity(7, new WarehouseAddress(700));
        Assert.True(hub.Routing.Register(new SingularityRoute(1, "/old", "OLD", 9)));
        Assert.True(hub.Configuration.Register(new SingularityHubDefinition(
            2,
            "/old-hub",
            "Old Hub",
            [new HubTabDefinition(3, "Old", 0, HubTabTargetKind.Experience, "/old", targetId: 9)])));
        hub.Audit.Record(new ArbitrationEvent(0, 41, 4001, MutationType.StructuralMutation, 0));
        hub.RegisterProcessGroup("PageFSM");
        Assert.True(hub.Register(77));
        Assert.True(hub.Activate(77));

        var snapshot = hub.CaptureManifestRuntime();

        hub.ResetManifestRuntime();

        Assert.Empty(hub.LoadedBundles);
        Assert.Empty(hub.AvailableBundles);
        Assert.Empty(hub.Routing.Routes);
        Assert.Empty(hub.Configuration.Hubs);
        Assert.Empty(hub.Audit.Events);
        Assert.False(hub.TryResolve(7, out _));

        hub.RestoreManifestRuntime(snapshot);

        Assert.Contains(hub.LoadedBundles, item => ReferenceEquals(item, bundle));
        Assert.Contains(hub.AvailableBundles, item => ReferenceEquals(item, bundle));
        Assert.True(hub.TryResolve(7, out var address));
        Assert.Equal(new WarehouseAddress(700), address);
        Assert.True(hub.Routing.TryResolve("/old", out var route));
        Assert.Equal(1UL, route.RouteId);
        Assert.True(hub.Configuration.TryResolve("/old-hub", out var definition));
        Assert.Equal(2UL, definition!.Id);
        Assert.Single(hub.Audit.Events);
        Assert.Equal(41UL, hub.Audit.Events[0].ActorId);
        Assert.Contains(hub.ActiveGroups, group => group.Id == 77);
        Assert.Contains(hub.ProcessGroups, group => group.Name == "PageFSM");
    }

    private sealed class SnapshotTestBundle(ulong id) : IMicroBundle
    {
        public ulong Id { get; } = id;
        public OntologySignature Ontology { get; } = new(1, 2, 3, 4, 5, 6, 7, 8, 9);
        public BundleVersion Version { get; } = new(1, 0, 0);
        public IReadOnlyList<ulong> Dependencies { get; } = Array.Empty<ulong>();
        public void LoadBundle(IArbitrator arbitrator) { }
        public bool Arbitrate(IArbitrator arbitrator, int roundIndex) => false;
    }
}

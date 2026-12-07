using System.Linq;
using System.Threading.Tasks;
using TheSingularityWorkshop.Services;
using Xunit;

namespace SingularityHub.Tests;

public sealed class FirstContactNavigationTests
{
    [Fact]
    public void SkipMovesOnlyTheFirstContactPresentationToGateway()
    {
        using var fsm = new PageFSM();

        Assert.Equal(PageFSM.FirstContactFirstLabel, fsm.CurrentState);
        Assert.True(fsm.CanSkipFirstContact);
        Assert.False(fsm.CanReplayFirstContact);

        Assert.True(fsm.SkipFirstContact());

        Assert.Equal(PageFSM.Gateway, fsm.CurrentState);
        Assert.False(fsm.Context.EnterRequested);
        Assert.Empty(fsm.Context.LivingNodes);
        Assert.False(fsm.CanSkipFirstContact);
        Assert.True(fsm.CanReplayFirstContact);

        Assert.False(fsm.SkipFirstContact());
        Assert.Equal(PageFSM.Gateway, fsm.CurrentState);
        Assert.Empty(fsm.Context.LivingNodes);
    }

    [Fact]
    public void ReplayReturnsToFirstContactWithoutReplacingRuntimeIdentity()
    {
        using var fsm = new PageFSM();
        var context = fsm.Context;
        var hub = fsm.Hub;

        Assert.True(fsm.SkipFirstContact());
        Assert.True(fsm.ReplayFirstContact());

        Assert.Equal(PageFSM.FirstContactFirstLabel, fsm.CurrentState);
        Assert.Same(context, fsm.Context);
        Assert.Same(hub, fsm.Hub);
        Assert.False(fsm.Context.EnterRequested);
        Assert.Empty(fsm.Context.LivingNodes);
        Assert.True(fsm.CanSkipFirstContact);
        Assert.False(fsm.CanReplayFirstContact);

        Assert.False(fsm.ReplayFirstContact());
        Assert.Equal(PageFSM.FirstContactFirstLabel, fsm.CurrentState);
    }

    [Fact]
    public void ReplayIsUnavailableAfterTheVisitorRequestsGatewayEntry()
    {
        using var fsm = new PageFSM();

        Assert.True(fsm.SkipFirstContact());
        Assert.True(fsm.CanReplayFirstContact);

        fsm.RequestEnter();

        Assert.Equal(PageFSM.GatewayExit, fsm.CurrentState);
        Assert.True(fsm.Context.EnterRequested);
        Assert.False(fsm.CanReplayFirstContact);
        Assert.False(fsm.ReplayFirstContact());
        Assert.False(fsm.SkipFirstContact());
        Assert.Equal(PageFSM.GatewayExit, fsm.CurrentState);
    }

    [Theory]
    [InlineData(PageFSM.FirstContactFirstLabel, 0)]
    [InlineData(PageFSM.FirstContactTransition, 45)]
    [InlineData(PageFSM.FirstContactSecondLabel, 90)]
    public void SkipIsAvailableThroughoutTheFirstContactSequence(string expectedState, int ticks)
    {
        using var fsm = new PageFSM();
        for (var i = 0; i < ticks; i++)
            fsm.Update();

        Assert.Equal(expectedState, fsm.CurrentState);
        Assert.True(fsm.CanSkipFirstContact);
        Assert.True(fsm.SkipFirstContact());
        Assert.Equal(PageFSM.Gateway, fsm.CurrentState);
        Assert.False(fsm.Context.EnterRequested);
        Assert.Empty(fsm.Context.LivingNodes);
    }

    [Fact]
    public async Task ConcurrentSkipRequestsProduceOneAuthoritativeTransition()
    {
        using var fsm = new PageFSM();

        var results = await Task.WhenAll(
            Enumerable.Range(0, 32).Select(_ => Task.Run(fsm.SkipFirstContact)));

        Assert.Single(results.Where(result => result));
        Assert.Equal(PageFSM.Gateway, fsm.CurrentState);
        Assert.False(fsm.Context.EnterRequested);
        Assert.Empty(fsm.Context.LivingNodes);
    }

    [Fact]
    public void SkipIsUnavailableAfterAnEarlyEntryRequest()
    {
        using var fsm = new PageFSM();

        fsm.RequestEnter();

        Assert.Equal(PageFSM.FirstContactFirstLabel, fsm.CurrentState);
        Assert.True(fsm.Context.EnterRequested);
        Assert.False(fsm.CanSkipFirstContact);
        Assert.False(fsm.SkipFirstContact());
        Assert.Equal(PageFSM.FirstContactFirstLabel, fsm.CurrentState);
        Assert.Empty(fsm.Context.LivingNodes);
    }

}

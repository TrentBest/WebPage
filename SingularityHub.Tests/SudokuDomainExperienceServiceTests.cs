using TheSingularityWorkshop.Services;
using Xunit;

namespace SingularityHub.Tests;

public sealed class SudokuDomainExperienceServiceTests
{
    [Fact]
    public void SnapshotProjectsTheDeterministicDomainPuzzleWithoutMutatingIt()
    {
        var service = new SudokuDomainExperienceService();

        var first = service.Snapshot();
        var second = service.Snapshot();

        Assert.True(first.IsAvailable);
        Assert.Equal(81, first.Values.Count);
        Assert.Equal(81, first.Givens.Count);
        Assert.Equal(first.Givens, first.Values);
        Assert.NotNull(first.NextDeduction);
        Assert.Empty(first.History);
        Assert.Equal(first.Values, second.Values);
        Assert.Equal(first.NextDeduction, second.NextDeduction);
    }

    [Fact]
    public void ApplyingOneDeductionChangesOneCellAndRecordsImmutableBeforeAndAfterBoards()
    {
        var service = new SudokuDomainExperienceService();
        var before = service.Snapshot();

        var after = service.ApplyNextDeduction();

        Assert.Single(after.History);
        Assert.Equal(before.FilledCount + 1, after.FilledCount);
        Assert.Equal(1, after.History[0].SequenceNumber);
        Assert.Equal(before.Values, after.History[0].BoardBefore);
        Assert.Equal(after.Values, after.History[0].BoardAfter);
        Assert.NotNull(after.History[0].Deduction);
        Assert.Equal(before.NextDeduction!.Row, after.History[0].Deduction.Row);
        Assert.Equal(before.NextDeduction.Column, after.History[0].Deduction.Column);
        Assert.Equal(before.NextDeduction.Symbol, after.History[0].Deduction.Symbol);
    }

    [Fact]
    public void ResetRestoresTheOriginalGivensAndClearsTheDomainHistory()
    {
        var service = new SudokuDomainExperienceService();
        var initial = service.Snapshot();
        service.ApplyNextDeduction();
        service.ApplyNextDeduction();

        var reset = service.Reset();

        Assert.Equal(initial.Givens, reset.Values);
        Assert.Equal(initial.FilledCount, reset.FilledCount);
        Assert.Empty(reset.History);
        Assert.Equal(initial.NextDeduction, reset.NextDeduction);
    }
}

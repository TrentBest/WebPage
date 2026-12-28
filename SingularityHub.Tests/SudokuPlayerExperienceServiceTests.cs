#if WORKSHOP_USE_EXPERIENCES_SOURCES
using TheSingularityWorkshop.Services;
using Xunit;

namespace SingularityHub.Tests;

public sealed class SudokuPlayerExperienceServiceTests
{
    [Fact]
    public void SnapshotProjectsTheAuthoritativeUniquePuzzle()
    {
        var service = new SudokuPlayerExperienceService();

        var snapshot = service.Snapshot();

        Assert.True(snapshot.IsAvailable);
        Assert.Equal(81, snapshot.Givens.Count);
        Assert.Equal(snapshot.Givens, snapshot.Values);
        Assert.Equal(81, snapshot.FilledCount + snapshot.RemainingCount);
        Assert.Empty(snapshot.ConflictCells);
        Assert.Equal(81, snapshot.PencilMarks.Count);
    }

    [Fact]
    public void EntryUsesDomainCandidatesAndRejectsGivenCells()
    {
        var service = new SudokuPlayerExperienceService();
        var initial = service.Snapshot();
        var givenIndex = Enumerable.Range(0, 81).First(index => initial.Givens[index] != 0);
        Assert.Equal("RejectedGivenCell", service.Enter(givenIndex / 9, givenIndex % 9, 1));

        var emptyIndex = Enumerable.Range(0, 81).First(index => initial.Givens[index] == 0);
        var candidates = service.CandidatesAt(emptyIndex / 9, emptyIndex % 9);
        Assert.NotEmpty(candidates);

        var result = service.Enter(emptyIndex / 9, emptyIndex % 9, candidates[0]);
        var after = service.Snapshot();

        Assert.Equal("Accepted", result);
        Assert.Equal(initial.FilledCount + 1, after.FilledCount);
        Assert.Equal(candidates[0], after.Values[emptyIndex]);
    }

    [Fact]
    public void PencilMarksArePlayerAnnotationsAndResetIndependentlyOfCandidates()
    {
        var service = new SudokuPlayerExperienceService();
        var initial = service.Snapshot();
        var emptyIndex = Enumerable.Range(0, 81).First(index => initial.Givens[index] == 0);
        var row = emptyIndex / 9;
        var column = emptyIndex % 9;
        var candidatesBefore = service.CandidatesAt(row, column);

        Assert.True(service.TogglePencilMark(row, column, 9));
        var marked = service.Snapshot();
        Assert.Contains(9, marked.PencilMarks[emptyIndex]);
        Assert.Equal(initial.Values, marked.Values);
        Assert.Equal(candidatesBefore, service.CandidatesAt(row, column));

        var reset = service.Reset();
        Assert.Equal(initial.Givens, reset.Values);
        Assert.Empty(reset.PencilMarks[emptyIndex]);
        Assert.Empty(reset.ConflictCells);
    }

    [Fact]
    public void SetSeedReproducesTheSameVerifiedPuzzle()
    {
        var firstService = new SudokuPlayerExperienceService();
        var secondService = new SudokuPlayerExperienceService();

        var first = firstService.SetSeed(42);
        var second = secondService.SetSeed(42);

        Assert.Equal(42, firstService.CurrentSeed);
        Assert.Equal(42, secondService.CurrentSeed);
        Assert.Equal(first.Givens, second.Givens);
        Assert.Equal(first.Values, second.Values);
        Assert.Empty(first.ConflictCells);
        Assert.Empty(second.ConflictCells);
    }

    [Fact]
    public void NewPuzzleCreatesAnotherVerifiedDomainVariant()
    {
        var service = new SudokuPlayerExperienceService();
        var first = service.Snapshot();

        var next = service.NewPuzzle();

        Assert.True(next.IsAvailable);
        Assert.Equal(81, next.Values.Count);
        Assert.Equal(next.Givens, next.Values);
        Assert.Empty(next.ConflictCells);
        Assert.NotEqual(string.Join(",", first.Givens), string.Join(",", next.Givens));
    }
}
#endif

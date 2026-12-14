#if WORKSHOP_USE_EXPERIENCES_SOURCES
using TheSingularityWorkshop.Experiences.LogicPuzzles;
#endif

namespace TheSingularityWorkshop.Services;

/// <summary>A browser-safe view of one domain-owned Sudoku deduction.</summary>
public sealed record SudokuDomainDeductionView(
    string Technique,
    int Row,
    int Column,
    int Symbol,
    IReadOnlyList<int> CandidateSymbols,
    string Explanation);

/// <summary>An immutable, presentation-neutral record of one applied domain deduction.</summary>
public sealed record SudokuDomainHistoryEntry(
    int SequenceNumber,
    SudokuDomainDeductionView Deduction,
    IReadOnlyList<int> BoardBefore,
    IReadOnlyList<int> BoardAfter);

/// <summary>
/// A read-only projection of the Experiences-owned Sudoku domain for WebPage presentation.
/// The host maps domain state; it does not calculate candidates or solve the puzzle.
/// </summary>
public sealed record SudokuDomainExperienceSnapshot(
    bool IsAvailable,
    IReadOnlyList<int> Givens,
    IReadOnlyList<int> Values,
    int FilledCount,
    bool IsComplete,
    IReadOnlyList<SudokuDomainHistoryEntry> History,
    SudokuDomainDeductionView? NextDeduction)
{
    public static SudokuDomainExperienceSnapshot Unavailable { get; } = new(
        false,
        Array.Empty<int>(),
        Array.Empty<int>(),
        0,
        false,
        Array.Empty<SudokuDomainHistoryEntry>(),
        null);
}

/// <summary>
/// Thin WebPage adapter over Experiences.LogicPuzzles. It deliberately exposes only
/// snapshot, one-step deduction, and reset operations; all puzzle rules and deduction
/// selection remain in the owning domain package.
/// </summary>
public sealed class SudokuDomainExperienceService
{
#if WORKSHOP_USE_EXPERIENCES_SOURCES
    private const int PuzzleSeed = 20261214;
    private readonly SudokuPuzzleDefinition _definition;
    private readonly SudokuDeductionSession _session;

    public SudokuDomainExperienceService()
    {
        _definition = SudokuPuzzleDefinition.CreateVariant(PuzzleSeed);
        if (!_definition.HasUniqueSolution())
            throw new InvalidOperationException("The Observatory domain fixture must have exactly one solution.");

        _session = new SudokuDeductionSession(_definition);
    }

    public SudokuDomainExperienceSnapshot Snapshot()
    {
        var board = _session.Snapshot();
        var history = _session.History.Select(MapHistory).ToArray();
        return new SudokuDomainExperienceSnapshot(
            true,
            _definition.Givens.ToArray(),
            board.CopyValues(),
            board.FilledCount,
            _session.IsComplete,
            history,
            MapDeduction(_session.FindNextDeduction()));
    }

    public SudokuDomainExperienceSnapshot ApplyNextDeduction()
    {
        _session.ApplyNextDeduction();
        return Snapshot();
    }

    public SudokuDomainExperienceSnapshot Reset()
    {
        _session.Reset();
        return Snapshot();
    }

    private static SudokuDomainHistoryEntry MapHistory(SudokuDeductionStep step) =>
        new(
            step.SequenceNumber,
            MapDeduction(step.Deduction)!,
            step.BoardBefore.CopyValues(),
            step.BoardAfter.CopyValues());

    private static SudokuDomainDeductionView? MapDeduction(SudokuDeduction? deduction)
    {
        if (deduction is null)
            return null;

        var row = deduction.Cell.Row + 1;
        var column = deduction.Cell.Column + 1;
        var cell = $"R{row}C{column}";
        var symbol = deduction.Symbol.Value;
        var explanation = deduction.Technique switch
        {
            SudokuDeductionTechnique.NakedSingle =>
                $"{cell} has one legal candidate: {symbol}.",
            SudokuDeductionTechnique.HiddenSingle =>
                $"Symbol {symbol} has only one possible location in {DescribeUnit(deduction)}: {cell}.",
            _ => $"The domain selected {symbol} for {cell}."
        };

        return new SudokuDomainDeductionView(
            deduction.Technique.ToString(),
            deduction.Cell.Row,
            deduction.Cell.Column,
            symbol,
            deduction.CandidateSymbols.Select(candidate => candidate.Value).ToArray(),
            explanation);
    }

    private static string DescribeUnit(SudokuDeduction deduction) =>
        deduction.UnitKind switch
        {
            SudokuUnitKind.Row => $"row {deduction.UnitIndex + 1}",
            SudokuUnitKind.Column => $"column {deduction.UnitIndex + 1}",
            SudokuUnitKind.Box => $"3×3 box {deduction.UnitIndex + 1}",
            _ => "the selected unit"
        };
#else
    /// <summary>
    /// The source-owned LogicPuzzles project is intentionally opt-in for local host builds.
    /// Pages and CI enable it by checking out ExperiencesSource and setting the source flag.
    /// </summary>
    public SudokuDomainExperienceSnapshot Snapshot() => SudokuDomainExperienceSnapshot.Unavailable;

    public SudokuDomainExperienceSnapshot ApplyNextDeduction() => Snapshot();

    public SudokuDomainExperienceSnapshot Reset() => Snapshot();
#endif
}

#if WORKSHOP_USE_EXPERIENCES_SOURCES
using TheSingularityWorkshop.Experiences.LogicPuzzles;
#endif
#if WORKSHOP_USE_SUDOKU_FSM_API
using TheSingularityWorkshop.Experiences.LogicPuzzles.FsmApi;
using IntegerFsmApi = TheSingularityWorkshop.FSM_API.IntegerBacked.FsmApi;
#endif

namespace TheSingularityWorkshop.Services;

/// <summary>
/// Immutable browser projection of the authoritative Experiences Sudoku player game.
/// Legal candidates and player-authored pencil marks remain separate collections.
/// </summary>
public sealed record SudokuThemeCategoryOption(string Id, string Name, IReadOnlyList<string> ThemeIds);

public sealed record SudokuThemeOption(
    string Id,
    string Name,
    string? Description,
    string? Accent,
    IReadOnlyList<string> Symbols);

public sealed record SudokuLocaleOption(string Id, string NativeName);

public sealed record SudokuPlayerExperienceSnapshot(
    bool IsAvailable,
    IReadOnlyList<int> Givens,
    IReadOnlyList<int> Values,
    IReadOnlyList<int> ConflictCells,
    IReadOnlyList<IReadOnlyList<int>> PencilMarks,
    int FilledCount,
    int RemainingCount,
    bool IsComplete)
{
    public static SudokuPlayerExperienceSnapshot Unavailable { get; } = new(
        false, Array.Empty<int>(), Array.Empty<int>(), Array.Empty<int>(),
        Array.Empty<IReadOnlyList<int>>(), 0, 81, false);
}

/// <summary>
/// Thin WebPage adapter over Experiences.LogicPuzzles.SudokuGame and SudokuPencilMarks.
/// It never calculates candidates, validates Sudoku constraints, or stores a second board.
/// </summary>
#if WORKSHOP_USE_EXPERIENCES_SOURCES
public sealed class SudokuPlayerExperienceService : IDisposable
#else
public sealed class SudokuPlayerExperienceService
#endif
{
#if WORKSHOP_USE_EXPERIENCES_SOURCES
    private const int InitialPuzzleSeed = 20261214;
    private int _puzzleSeed = InitialPuzzleSeed;
    public int CurrentSeed => _puzzleSeed;
    private SudokuPuzzleDefinition _definition = null!;
    private SudokuGame _game = null!;
    private SudokuPencilMarks _pencilMarks = null!;
    private SudokuThemeCatalog _themeCatalog = null!;
    private SudokuLocaleCatalog _localeCatalog = null!;
#if WORKSHOP_USE_SUDOKU_FSM_API
    // Keep the dense integer-backed runtime registry compact; reserve a low, probed host range.
    // The FSM ID is checked against the live runtime before registration; processing group IDs
    // occupy a separate high namespace so this cycle is ticked independently.
    private static int _nextSemanticFsmId = 10_000;
    private SudokuSemanticGroupFsm? _semanticCycle;
    private IReadOnlyList<int> _activeSemanticCells = Array.Empty<int>();
    public IReadOnlyList<int> ActiveSemanticCells => _activeSemanticCells;
#endif

    public IReadOnlyList<SudokuThemeCategoryOption> ThemeCategories { get; private set; } =
        Array.Empty<SudokuThemeCategoryOption>();
    public IReadOnlyList<SudokuLocaleOption> Locales => _localeCatalog.Locales
        .Select(locale => new SudokuLocaleOption(locale.Id, locale.NativeName)).ToArray();
    public string Translate(string localeId, string key) => _localeCatalog.Translate(localeId, key);
    public IReadOnlyDictionary<string, SudokuThemeOption> Themes { get; private set; } =
        new Dictionary<string, SudokuThemeOption>();

    public SudokuPlayerExperienceService()
    {
        _themeCatalog = SudokuThemeCatalog.LoadDefault();
        _localeCatalog = SudokuLocaleCatalog.LoadDefault();
        ThemeCategories = _themeCatalog.Categories
            .Select(category => new SudokuThemeCategoryOption(category.Id, category.Name, category.ThemeIds))
            .ToArray();
        Themes = _themeCatalog.Themes.ToDictionary(
            pair => pair.Key,
            pair => new SudokuThemeOption(
                pair.Value.Id,
                pair.Value.Name,
                pair.Value.Description,
                pair.Value.Accent,
                pair.Value.Symbols),
            StringComparer.Ordinal);
        CreateGame();
    }

    public SudokuPlayerExperienceSnapshot Snapshot()
    {
        var board = _game.Snapshot();
        var marks = Enumerable.Range(0, 81)
            .Select(index => (IReadOnlyList<int>)_pencilMarks
                .At(new SudokuCellId(index / 9, index % 9))
                .Select(mark => mark.Value)
                .ToArray())
            .ToArray();

        return new SudokuPlayerExperienceSnapshot(
            true,
            _definition.Givens.ToArray(),
            board.CopyValues(),
            _game.Conflicts().Select(cell => cell.Row * 9 + cell.Column).ToArray(),
            marks,
            board.FilledCount,
            81 - board.FilledCount,
            _game.IsComplete);
    }

    public IReadOnlyList<int> CandidatesAt(int row, int column)
    {
        var cell = new SudokuCellId(row, column);
        if (!cell.IsInside) return Array.Empty<int>();
        return _game.CandidatesAt(cell).Select(symbol => symbol.Value).ToArray();
    }

    public string Enter(int row, int column, int symbol)
    {
        if (symbol is < 1 or > 9) return "RejectedInvalidSymbol";
        var cell = new SudokuCellId(row, column);
        var result = _game.Enter(cell, new SudokuSymbolId(symbol));
        if (result is SudokuEntryResult.Accepted or SudokuEntryResult.AcceptedWithConflict)
            _pencilMarks.ClearAt(cell);
        return result.ToString();
    }

    public string Clear(int row, int column)
    {
        var cell = new SudokuCellId(row, column);
        var result = _game.Clear(cell);
        if (result == SudokuEntryResult.Accepted)
            _pencilMarks.ClearAt(cell);
        return result.ToString();
    }

    /// <summary>Toggles a player annotation without changing the board or legal candidates.</summary>
    public bool TogglePencilMark(int row, int column, int symbol)
    {
        if (symbol is < 1 or > 9) return false;
        var cell = new SudokuCellId(row, column);
        if (!cell.IsInside) return false;
        var mark = new SudokuSymbolId(symbol);
        if (_pencilMarks.Remove(cell, mark)) return false;
        _pencilMarks.Add(cell, mark);
        return true;
    }

    public SudokuPlayerExperienceSnapshot Reset()
    {
        _game.Reset();
        _pencilMarks.Clear();
        return Snapshot();
    }

    public SudokuPlayerExperienceSnapshot NewPuzzle()
    {
        _puzzleSeed = checked(_puzzleSeed + 1);
        CreateGame();
        return Snapshot();
    }

    public SudokuPlayerExperienceSnapshot SetSeed(int seed)
    {
        _puzzleSeed = seed;
        CreateGame();
        return Snapshot();
    }

#if WORKSHOP_USE_SUDOKU_FSM_API
    /// <summary>Recreates the nine-state FSM_API semantic cycle for the requested full-cycle duration.</summary>
    public void ConfigureSemanticCycle(TimeSpan fullCycleDuration)
    {
        if (fullCycleDuration <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(fullCycleDuration));
        _semanticCycle?.Dispose();
        var (fsmId, processingGroupId) = ReserveSemanticIds();
        _semanticCycle = new SudokuSemanticGroupFsm(
            fsmId,
            processingGroupId,
            _game,
            TimeSpan.FromTicks(Math.Max(1, fullCycleDuration.Ticks / 9)));
        _activeSemanticCells = Array.Empty<int>();
    }

    private static (int FsmId, int ProcessingGroupId) ReserveSemanticIds()
    {
        while (true)
        {
            var fsmId = Interlocked.Increment(ref _nextSemanticFsmId);
            var processingGroupId = checked(fsmId + 1_000_000);
            if (!IntegerFsmApi.Runtime.Contains(fsmId) && !IntegerFsmApi.Runtime.Contains(processingGroupId))
                return (fsmId, processingGroupId);
        }
    }
    /// <summary>Advances the FSM_API processing group and returns the active symbol's board-cell indices.</summary>
    public IReadOnlyList<int> AdvanceSemanticCycle(TimeSpan elapsed)
    {
        if (_semanticCycle is null) return _activeSemanticCells;
        _semanticCycle.AccumulateElapsed(elapsed);
        IntegerFsmApi.Interaction.Update(_semanticCycle.ProcessingGroupId);
        var frame = _semanticCycle.CurrentFrame;
        if (frame is not null)
            _activeSemanticCells = frame.Members
                .Select(cell => cell.Row * 9 + cell.Column)
                .ToArray();
        return _activeSemanticCells;
    }
#endif

    public void Dispose()
    {
#if WORKSHOP_USE_SUDOKU_FSM_API
        _semanticCycle?.Dispose();
        _semanticCycle = null;
#endif
    }

    private void CreateGame()
    {
#if WORKSHOP_USE_SUDOKU_FSM_API
        _semanticCycle?.Dispose();
        _semanticCycle = null;
        _activeSemanticCells = Array.Empty<int>();
#endif
        _definition = SudokuPuzzleDefinition.CreateVariant(_puzzleSeed);
        if (!_definition.HasUniqueSolution())
            throw new InvalidOperationException("The Observatory player fixture must have exactly one solution.");
        _game = new SudokuGame(_definition);
        _pencilMarks = new SudokuPencilMarks();
    }
#else
    public IReadOnlyList<SudokuThemeCategoryOption> ThemeCategories => Array.Empty<SudokuThemeCategoryOption>();
    public IReadOnlyDictionary<string, SudokuThemeOption> Themes => new Dictionary<string, SudokuThemeOption>();
    public IReadOnlyList<SudokuLocaleOption> Locales => Array.Empty<SudokuLocaleOption>();
    public string Translate(string localeId, string key) => key;
    public SudokuPlayerExperienceService() { }
    public SudokuPlayerExperienceSnapshot Snapshot() => SudokuPlayerExperienceSnapshot.Unavailable;
    public IReadOnlyList<int> CandidatesAt(int row, int column) => Array.Empty<int>();
    public string Enter(int row, int column, int symbol) => "Unavailable";
    public string Clear(int row, int column) => "Unavailable";
    public bool TogglePencilMark(int row, int column, int symbol) => false;
    public SudokuPlayerExperienceSnapshot Reset() => Snapshot();
    public int CurrentSeed => 0;
    public SudokuPlayerExperienceSnapshot NewPuzzle() => Snapshot();
    public SudokuPlayerExperienceSnapshot SetSeed(int seed) => Snapshot();
#endif
}

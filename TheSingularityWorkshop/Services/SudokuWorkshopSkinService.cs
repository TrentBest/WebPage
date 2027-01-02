#if WORKSHOP_USE_VISUALIZE_SOURCE || WORKSHOP_USE_REPOSITORY_SOURCES
using TheSingularityWorkshop.Visualize;
#endif

namespace TheSingularityWorkshop.Services;

/// <summary>
/// Authors the Observatory Sudoku board skin through Visualize's immutable, typed SVG document model.
/// The puzzle values and interactions remain in the Experiences domain and the Blazor host.
/// </summary>
public sealed class SudokuWorkshopSkinService
{
#if WORKSHOP_USE_VISUALIZE_SOURCE || WORKSHOP_USE_REPOSITORY_SOURCES
    /// <summary>Gets the Visualize-authored SVG as a CSS background for the live interactive board.</summary>
    public string BoardBackgroundStyle { get; } = CreateBoardBackgroundStyle();

    private static string CreateBoardBackgroundStyle()
    {
        const double size = 900;
        const double inset = 36;
        const double boardSize = size - (2 * inset);
        const double cellSize = boardSize / 9;
        var primitives = new List<VisualizerSvgPrimitive>
        {
            new VisualizerSvgRectangle("skin-frame", 8, 8, 884, 884, "#102a2b"),
            new VisualizerSvgRectangle("skin-frame-inner", 18, 18, 864, 864, "#b99b61"),
            new VisualizerSvgRectangle("skin-board-bed", inset, inset, boardSize, boardSize, "#102522")
        };

        for (var row = 0; row < 9; row++)
        for (var column = 0; column < 9; column++)
        {
            var fill = ((row / 3 + column / 3) & 1) == 0 ? "#183a32" : "#1d4438";
            primitives.Add(new VisualizerSvgRectangle(
                $"skin-cell-{row + 1}-{column + 1}",
                inset + (column * cellSize) + 1,
                inset + (row * cellSize) + 1,
                cellSize - 2,
                cellSize - 2,
                fill));
        }

        for (var line = 0; line <= 9; line++)
        {
            var thickness = line % 3 == 0 ? 5 : 1.4;
            var color = line % 3 == 0 ? "#c6a66a" : "#52796a";
            var offset = inset + (line * cellSize) - (thickness / 2);
            primitives.Add(new VisualizerSvgRectangle($"skin-grid-v-{line}", offset, inset, thickness, boardSize, color));
            primitives.Add(new VisualizerSvgRectangle($"skin-grid-h-{line}", inset, offset, boardSize, thickness, color));
        }

        // The frame ornaments are authored primitives too—not a separate image or CSS illustration.
        primitives.Add(new VisualizerSvgText("skin-title", 250, 27, "THE SINGULARITY WORKSHOP", "#e8d4a5", 13, "serif", "bold"));
        primitives.Add(new VisualizerSvgText("skin-subtitle", 250, 888, "OBSERVATORY  •  LOGIC LABORATORY", "#91c4ad", 10, "serif", "normal"));
        primitives.Add(new VisualizerSvgCircle("skin-northwest-rivet", 23, 23, 4, "#e8d4a5"));
        primitives.Add(new VisualizerSvgCircle("skin-northeast-rivet", 877, 23, 4, "#e8d4a5"));
        primitives.Add(new VisualizerSvgCircle("skin-southwest-rivet", 23, 877, 4, "#e8d4a5"));
        primitives.Add(new VisualizerSvgCircle("skin-southeast-rivet", 877, 877, 4, "#e8d4a5"));

        var svg = new VisualizerSvgDocument(size, size, primitives, "#0b1c1c", "img").ToSvg();
        var encoded = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(svg));
        return $"background-image:url(\"data:image/svg+xml;base64,{encoded}\");background-size:100% 100%;";
    }
#else
    /// <summary>Returns no generated skin when repository-source Visualize integration is not enabled.</summary>
    public string BoardBackgroundStyle => string.Empty;
#endif
}

using System.Globalization;

namespace BuildTools;

internal static class EnglishText
{
    public const string OfflineCreativeRequired = "Use BuildTools in an offline Creative world.";
    public const string CopyPasteRequired = "Creative copy and paste must be available.";
    public const string CommandHelp = "/bt circle <radius> [height] [thickness|filled] [large|small]";

    public const string CircleUsage = "Usage: /bt circle <radius> [height] [thickness|filled] [large|small]";
    public const string Radius = "Radius";
    public const string Height = "Height";
    public const string Thickness = "Thickness";
    public const string InvalidThickness = "Thickness must be smaller than radius. Use filled for a solid disk.";
    public const string InvalidGridSize = "Grid size must be large or small.";
    public const string BlockLimit = "A circle may contain at most {0:N0} blocks.";
    public const string DisconnectedCircle = "The generated circle could not form a connected grid.";
    public const string CircleName = "BuildTools Circle";
    public const string MissingArmorDefinition = "Vanilla armor definition is unavailable: {0}";
    public const string PositiveWholeNumber = "{0} must be a positive whole number.";

    public static string Format(string pattern, params object[] values) =>
        string.Format(CultureInfo.InvariantCulture, pattern, values);
}

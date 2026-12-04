using System.Globalization;

namespace BuildTools;

internal static class EnglishText
{
    public const string OfflineCreativeRequired = "Use BuildTools in an offline Creative world.";
    public const string CopyPasteRequired = "Creative copy and paste must be available.";
    public const string CommandHelp = "/bt circle <radius> [height] [thickness|filled] [large|small]   /bt convert <light|heavy>. Shapes: sphere, box, cyl, ellipsoid, torus, pyramid. Enter a shape command for its usage.";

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

    public const string ShapeUsage = "Usage: /bt {0} {1} [wall|filled] [large|small]";
    public const string DiameterArgument = "<diameter>";
    public const string AxisArguments = "<x> <y> <z>";
    public const string TorusArguments = "<x> <y> <z> <tube>";
    public const string Dimension = "Each dimension";
    public const string TubeWidth = "Tube width";
    public const string WallThickness = "Wall thickness";
    public const string ShapeDimensionLimit = "Each dimension may be at most {0} blocks.";
    public const string ShapeBlockLimit = "A shape may contain at most {0:N0} blocks.";
    public const string EmptyShape = "These dimensions would produce an empty shape.";
    public const string BoxName = "BuildTools Box";
    public const string CylinderName = "BuildTools Cylinder";
    public const string SphereName = "BuildTools Sphere";
    public const string EllipsoidName = "BuildTools Ellipsoid";
    public const string TorusName = "BuildTools Torus";
    public const string PyramidName = "BuildTools Pyramid";

    public const string CameraUnavailable = "The camera is unavailable.";
    public const string ConversionResult = "Converted {0} armor blocks. Skipped {1} paired source blocks.";
    public const string GridTargetRequired = "Look at a grid within 200 m.";

    public const string InvalidArmorPairDefinitionId = "A built-in armor pair has an invalid block definition ID.";
    public const string DuplicatePairing = "Each block definition can appear in only one pairing.";
    public const string IncompatiblePairing = "Incompatible armor pairing: {0} / {1}";

    public const string GridUnavailable = "The selected grid is unavailable.";
    public const string SafeZonePreventsConversion = "A safe zone prevents armor conversion.";
    public const string ArmorDlcRequired = "The target armor requires downloadable content.";
    public const string ReplacementFailed = "The replacement could not be added.";
    public const string OriginalArmorRestored = "A replacement could not be added. Original armor was restored.";
    public const string ArmorRestoreFailed = "Armor conversion failed and some original blocks could not be restored. See the game log.";

    public static string Format(string pattern, params object[] values) =>
        string.Format(CultureInfo.InvariantCulture, pattern, values);
}

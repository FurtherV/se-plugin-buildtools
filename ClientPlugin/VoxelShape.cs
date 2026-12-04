using System;
using System.Collections.Generic;
using Sandbox.Definitions;
using VRage;
using VRage.Game;
using VRageMath;

namespace BuildTools;

internal static class VoxelShape
{
    private const int MaxDimension = 160;
    private const int Far = 1_000_000;

    public static MyObjectBuilder_CubeGrid Create(string command, string[] args, out float distance)
    {
        // A three-axis sphere ends its dimensions with a numeric Z. The diameter
        // form can only have a grid-size token in that position.
        var diameterOnly = command == "sphere" && (args.Length < 5
            || args[4].Equals("large", StringComparison.OrdinalIgnoreCase)
            || args[4].Equals("small", StringComparison.OrdinalIgnoreCase));
        var required = diameterOnly ? 1 : command == "torus" ? 4 : 3;
        var end = 2 + required;
        if (args.Length < end || args.Length > end + 2)
        {
            var dimensions = command switch
            {
                "sphere" => EnglishText.SphereArguments,
                "torus" => EnglishText.TorusArguments,
                _ => EnglishText.AxisArguments
            };
            throw new ArgumentException(EnglishText.Format(EnglishText.ShapeUsage, command, dimensions));
        }

        var width = Dimension(args[2]);
        var height = diameterOnly ? width : Dimension(args[3]);
        var depth = diameterOnly ? width : Dimension(args[4]);
        var tube = command == "torus" ? Positive(args[5], EnglishText.TubeWidth) : 0;
        var wall = args.Length > end && !args[end].Equals("filled", StringComparison.OrdinalIgnoreCase)
            ? Positive(args[end], EnglishText.WallThickness) : 0;

        var size = (args.Length > end + 1 ? args[end + 1].ToLowerInvariant() : "large") switch
        {
            "large" => MyCubeSize.Large,
            "small" => MyCubeSize.Small,
            _ => throw new ArgumentException(EnglishText.InvalidGridSize)
        };

        // Border cells remain empty so distance calculations include the exterior.
        var strideY = width + 2;
        var strideZ = strideY * (height + 2);
        var field = new int[strideZ * (depth + 2)];
        var a = width / 2.0;
        var b = height / 2.0;
        var c = depth / 2.0;
        var tubeRadius = Math.Max(0.5, Math.Min(tube / 2.0, Math.Min(a, c) / 2.0));
        for (var z = 1; z <= depth; z++)
        for (var y = 1; y <= height; y++)
        for (var x = 1; x <= width; x++)
        {
            if (Contains(command, x - 0.5 - a, y - 0.5 - b, z - 0.5 - c, a, b, c, tubeRadius))
                field[x + y * strideY + z * strideZ] = Far;
        }

        if (wall > 0)
            MeasureDistances(field, strideY, height + 2, depth + 2);

        var subtype = size == MyCubeSize.Large ? "LargeBlockArmorBlock" : "SmallBlockArmorBlock";
        var definition = ArmorPair.Resolve(new MyDefinitionId(typeof(MyObjectBuilder_CubeBlock), subtype));
        if (definition == null || !definition.Context.IsBaseGame)
            throw new InvalidOperationException(EnglishText.Format(EnglishText.MissingArmorDefinition, subtype));

        var blocks = new List<MyObjectBuilder_CubeBlock>();
        var wallSquared = (long)wall * wall;
        for (var z = 1; z <= depth; z++)
        for (var y = 1; y <= height; y++)
        for (var x = 1; x <= width; x++)
        {
            var value = field[x + y * strideY + z * strideZ];
            if (value == 0 || (wall > 0 && value > wallSquared))
                continue;

            if (blocks.Count == Circle.BlockLimit)
                throw new ArgumentException(EnglishText.Format(EnglishText.ShapeBlockLimit, Circle.BlockLimit));

            blocks.Add(new MyObjectBuilder_CubeBlock
            {
                SubtypeName = definition.Id.SubtypeName,
                Min = new Vector3I(x - (width + 1) / 2, y - (height + 1) / 2, z - (depth + 1) / 2),
                BlockOrientation = new MyBlockOrientation(Base6Directions.Direction.Forward, Base6Directions.Direction.Up),
                BuildPercent = 1,
                IntegrityPercent = 1
            });
        }

        if (blocks.Count == 0)
            throw new ArgumentException(EnglishText.EmptyShape);

        var name = command switch
        {
            "box" => EnglishText.BoxName,
            "cyl" => EnglishText.CylinderName,
            "sphere" => EnglishText.SphereName,
            "ellipsoid" => EnglishText.EllipsoidName,
            "torus" => EnglishText.TorusName,
            "pyramid" => EnglishText.PyramidName,
            _ => throw new ArgumentOutOfRangeException(nameof(command))
        };
        distance = Math.Max(5, (Math.Max(width, Math.Max(height, depth)) / 2f + 2)
            * MyDefinitionManager.Static.GetCubeSize(size));

        return new MyObjectBuilder_CubeGrid
        {
            DisplayName = name,
            GridSizeEnum = size,
            PositionAndOrientation = MyPositionAndOrientation.Default,
            CubeBlocks = blocks
        };
    }

    private static bool Contains(string command, double x, double y, double z,
        double a, double b, double c, double tubeRadius)
    {
        switch (command)
        {
            case "box":
                return true;
            case "cyl":
                return Square(x / a) + Square(y / b) <= 1;
            case "torus":
                var radius = Math.Sqrt(Square(x) + Square(z));
                var outerRadius = radius == 0 ? Math.Min(a, c)
                    : radius / Math.Sqrt(Square(x / a) + Square(z / c));
                var centerRadius = outerRadius - tubeRadius;
                return Square((radius - centerRadius) / tubeRadius) + Square(y / b) <= 1;
            case "pyramid":
                var fraction = (b - y + 0.5) / (2 * b);
                return Math.Abs(x) <= Math.Max(0.5, a * fraction) + 1e-9
                    && Math.Abs(z) <= Math.Max(0.5, c * fraction) + 1e-9;
            default:
                return Square(x / a) + Square(y / b) + Square(z / c) <= 1;
        }
    }

    private static double Square(double value) => value * value;

    private static int Dimension(string value)
    {
        var dimension = Positive(value, EnglishText.Dimension);
        if (dimension > MaxDimension)
            throw new ArgumentException(EnglishText.Format(EnglishText.ShapeDimensionLimit, MaxDimension));
        return dimension;
    }

    private static int Positive(string value, string name) =>
        int.TryParse(value, out var number) && number > 0
            ? number : throw new ArgumentException(EnglishText.Format(EnglishText.PositiveWholeNumber, name));

    private static void MeasureDistances(int[] field, int width, int height, int depth)
    {
        var plane = width * height;
        var capacity = Math.Max(width, Math.Max(height, depth));
        var sites = new int[capacity];
        var boundaries = new double[capacity];
        var values = new int[capacity];

        // Each site contributes a parabola. Retain the lower envelope of each line.
        void Pass(int origin, int stride, int length)
        {
            var last = 0;
            sites[0] = 0;
            boundaries[0] = double.NegativeInfinity;
            for (var q = 1; q < length; q++)
            {
                double crossing;
                while (true)
                {
                    var p = sites[last];
                    crossing = (field[origin + q * stride] + q * q
                        - field[origin + p * stride] - p * p) / (2.0 * (q - p));
                    if (crossing > boundaries[last])
                        break;
                    last--;
                }
                sites[++last] = q;
                boundaries[last] = crossing;
            }

            var site = 0;
            for (var q = 0; q < length; q++)
            {
                while (site < last && boundaries[site + 1] < q)
                    site++;

                var p = sites[site];
                var delta = q - p;
                values[q] = field[origin + p * stride] + delta * delta;
            }
            for (var q = 0; q < length; q++)
                field[origin + q * stride] = values[q];
        }

        for (var z = 0; z < depth; z++)
        for (var y = 0; y < height; y++)
            Pass(z * plane + y * width, 1, width);

        for (var z = 0; z < depth; z++)
        for (var x = 0; x < width; x++)
            Pass(z * plane + x, width, height);

        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
            Pass(y * width + x, plane, depth);
    }
}

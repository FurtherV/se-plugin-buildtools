using System;
using System.Collections.Generic;
using System.Linq;
using Sandbox.Definitions;
using Sandbox.Game.Entities;
using VRage;
using VRage.Game;
using VRageMath;

namespace BuildTools;

internal static class Circle
{
    internal const int BlockLimit = 50_000;
    private static readonly Vector3I[] Neighbors =
        [Vector3I.Right, Vector3I.Left, Vector3I.Forward, Vector3I.Backward];

    private sealed record Shape(int Id, MyCubeBlockDefinition Definition, MyBlockOrientation Orientation, ulong Mask);

    public static MyObjectBuilder_CubeGrid Create(string[] args, out float distance)
    {
        if (args.Length < 3 || args.Length > 6)
            throw new ArgumentException(EnglishText.CircleUsage);

        var radius = Positive(args[2], EnglishText.Radius);
        var height = args.Length > 3 ? Positive(args[3], EnglishText.Height) : 1;
        var thickness = args.Length <= 4 || args[4].Equals("filled", StringComparison.OrdinalIgnoreCase)
            ? 0 : Positive(args[4], EnglishText.Thickness);
        if (thickness >= radius)
            throw new ArgumentException(EnglishText.InvalidThickness);

        var size = (args.Length > 5 ? args[5].ToLowerInvariant() : "large") switch
        {
            "large" => MyCubeSize.Large,
            "small" => MyCubeSize.Small,
            _ => throw new ArgumentException(EnglishText.InvalidGridSize)
        };

        // Even a one-block-thick ring spans at least this many cells across its diameter.
        if ((2L * radius + 1) > BlockLimit / height)
            throw new ArgumentException(EnglishText.Format(EnglishText.BlockLimit, BlockLimit));

        var prefix = size == MyCubeSize.Large ? "LargeBlockArmor" : "SmallBlockArmor";
        var cube = Definition(prefix + "Block");
        var slope = Definition(prefix + "Slope");
        var slopeBase = Definition(prefix + "Slope2Base");
        var slopeTip = Definition(prefix + "Slope2Tip");
        var cubeShape = new Shape(0, cube, new MyBlockOrientation(Base6Directions.Direction.Forward,
            Base6Directions.Direction.Up), ulong.MaxValue);
        var outer = FitOutline(radius);
        var inner = thickness == 0 ? default : FitOutline(radius - thickness);
        var cells = new Dictionary<Vector3I, Shape>();
        var shapes = new Dictionary<ulong, Shape> { [cubeShape.Mask] = cubeShape };
        var contacts = new Dictionary<(int, int, Vector3I), bool>();
        var shapeId = 0;
        foreach (var forward in Neighbors)
        foreach (var up in Neighbors)
        {
            if (Vector3I.Dot(forward, up) != 0)
                continue;

            var orientation = new MyBlockOrientation(Base6Directions.GetDirection(forward), Base6Directions.GetDirection(up));
            double Along(double x, double z, Vector3I axis) => x * axis.X + z * axis.Z;
            Shape Wedge(MyCubeBlockDefinition definition, double rise, double offset) =>
                new(++shapeId, definition, orientation, Sample((x, z) =>
                    Along(x, z, up) + 0.5 <= offset + rise * (Along(x, z, forward) + 0.5)));

            var single = Wedge(slope, 1, 0);
            if (height == 1 || Connected(single, single, Vector3I.Up, contacts))
                // A 1:1 wedge can have the same footprint in two orientations.
                shapes.TryAdd(single.Mask, single);

            var wideBase = Wedge(slopeBase, 0.5, 0.5);
            var tip = Wedge(slopeTip, 0.5, 0);
            if (Connected(wideBase, tip, -forward, contacts) && (height == 1 ||
                (Connected(wideBase, wideBase, Vector3I.Up, contacts) && Connected(tip, tip, Vector3I.Up, contacts))))
            {
                shapes.Add(wideBase.Mask, wideBase);
                shapes.Add(tip.Mask, tip);
            }
        }

        for (var x = -radius; x <= radius; x++)
        {
            var nearX = Math.Max(0, Math.Abs(x) - 0.5);
            var farX = Math.Abs(x) + 0.5;
            var extent = (int)Math.Ceiling(outer.ExtentAt(nearX) - 0.5);
            var hole = (int)Math.Floor(inner.ExtentAt(farX) - 0.5);
            for (var z = -extent; z <= extent; z++)
            {
                if (hole >= 0 && z == -hole)
                {
                    z = hole;
                    continue;
                }

                var nearZ = Math.Max(0, Math.Abs(z) - 0.5);
                var farZ = Math.Abs(z) + 0.5;
                var outerMask = outer.Contains(farX, farZ) ? ulong.MaxValue
                    : Sample((dx, dz) => outer.Contains(x + dx, z + dz));
                if (outerMask == 0)
                    continue;

                var innerMask = inner.Contains(nearX, nearZ)
                    ? Sample((dx, dz) => inner.Contains(x + dx, z + dz)) : 0;
                var mask = outerMask & ~innerMask;
                if (mask == 0 && outerMask == ulong.MaxValue)
                    continue;

                // If both contours cross one cell, preserve the outer facet.
                var shape = shapes.GetValueOrDefault(mask) ?? shapes.GetValueOrDefault(outerMask) ?? cubeShape;
                cells.Add(new Vector3I(x, 0, z), shape);
                if (cells.Count > BlockLimit / height)
                    throw new ArgumentException(EnglishText.Format(EnglishText.BlockLimit, BlockLimit));
            }
        }

        var seen = new HashSet<Vector3I>();
        var pending = new Queue<Vector3I>();
        var start = cells.Keys.First();
        seen.Add(start);
        pending.Enqueue(start);
        while (pending.TryDequeue(out var cell))
        {
            foreach (var step in Neighbors)
            {
                var next = cell + step;
                if (cells.TryGetValue(next, out var neighbor) && !seen.Contains(next)
                    && Connected(cells[cell], neighbor, step, contacts))
                {
                    seen.Add(next);
                    pending.Enqueue(next);
                }
            }
        }

        if (seen.Count != cells.Count)
            throw new InvalidOperationException(EnglishText.DisconnectedCircle);

        var grid = new MyObjectBuilder_CubeGrid
        {
            DisplayName = EnglishText.CircleName,
            GridSizeEnum = size,
            PositionAndOrientation = MyPositionAndOrientation.Default,
            CubeBlocks = new List<MyObjectBuilder_CubeBlock>(cells.Count * height)
        };
        var centerPaint = Color.Red.ColorToHSV();
        centerPaint.Y -= MyColorPickerConstants.SATURATION_DELTA;
        centerPaint.Z += MyColorPickerConstants.VALUE_COLORIZE_DELTA - MyColorPickerConstants.VALUE_DELTA;

        for (var y = 0; y < height; y++)
        foreach (var (cell, shape) in cells)
        {
            var block = new MyObjectBuilder_CubeBlock
            {
                SubtypeName = shape.Definition.Id.SubtypeName,
                Min = cell + new Vector3I(0, y, 0),
                BlockOrientation = shape.Orientation,
                BuildPercent = 1,
                IntegrityPercent = 1
            };
            if (thickness == 0 && cell == Vector3I.Zero)
                block.ColorMaskHSV = centerPaint;

            grid.CubeBlocks.Add(block);
        }

        distance = Math.Max(5, (radius + 2) * MyDefinitionManager.Static.GetCubeSize(size));
        return grid;
    }

    private static MyCubeBlockDefinition Definition(string subtype)
    {
        var definition = ArmorPair.Resolve(new MyDefinitionId(typeof(MyObjectBuilder_CubeBlock), subtype));
        if (definition == null || !definition.Context.IsBaseGame)
            throw new InvalidOperationException(EnglishText.Format(EnglishText.MissingArmorDefinition, subtype));
        return definition;
    }

    private static int Positive(string value, string name) =>
        int.TryParse(value, out var number) && number > 0
            ? number : throw new ArgumentException(EnglishText.Format(EnglishText.PositiveWholeNumber, name));

    // One convex octant uses a flat cap, complete 2:1 slopes and then 1:1 slopes.
    // The turns land on cell corners. Reflection supplies the other seven octants.
    private readonly record struct Outline(double Cap, double Shallow, double Diagonal)
    {
        public bool Contains(double x, double z)
        {
            var low = Math.Min(Math.Abs(x), Math.Abs(z));
            var high = Math.Max(Math.Abs(x), Math.Abs(z));
            return Cap > 0 && high <= Cap && low + 2 * high <= Shallow && low + high <= Diagonal;
        }

        public double ExtentAt(double x) => Cap == 0 || x > Cap ? -1
            : Math.Min(Cap, Math.Min(Diagonal - x, Math.Min((Shallow - x) / 2, Shallow - 2 * x)));
    }

    private static Outline FitOutline(int radius)
    {
        var cap = radius + 0.5;
        var flatTarget = (int)Math.Round(cap * 0.236 - 0.5);
        var pairTarget = (int)Math.Round(cap * 0.17);
        var best = default(Outline);
        var bestError = double.PositiveInfinity;
        for (var flat = Math.Max(0, flatTarget - 4); flat <= Math.Min(radius, flatTarget + 4); flat++)
        for (var pairs = Math.Max(0, pairTarget - 4); pairs <= Math.Min((radius - flat) / 3, pairTarget + 4); pairs++)
        {
            var turn = flat + 0.5;
            var outline = new Outline(cap, turn + 2 * cap, turn + cap + pairs);
            var error = 0.0;
            for (var i = 0; i <= 16; i++)
            {
                var angle = i * Math.PI / 64;
                var x = Math.Sin(angle);
                var z = Math.Cos(angle);
                var reach = Math.Min(outline.Cap / z, Math.Min(outline.Shallow / (x + 2 * z),
                    outline.Diagonal / (x + z)));
                var delta = reach - cap;
                error += delta * delta;
            }

            if (error < bestError)
            {
                best = outline;
                bestError = error;
            }
        }

        return best;
    }

    private static ulong Sample(Func<double, double, bool> contains)
    {
        ulong mask = 0;
        for (var z = 0; z < 8; z++)
        for (var x = 0; x < 8; x++)
        {
            if (contains((x + 0.5) / 8 - 0.5 + 0.001, (z + 0.5) / 8 - 0.5))
                mask |= 1UL << (z * 8 + x);
        }

        return mask;
    }

    private static bool Connected(Shape a, Shape b, Vector3I step, Dictionary<(int, int, Vector3I), bool> cache)
    {
        if (cache.TryGetValue((a.Id, b.Id, step), out var connected))
            return connected;

        var orientationA = a.Orientation;
        var orientationB = b.Orientation;
        var origin = Vector3I.Zero;
        var neighbor = step;
        connected = MyCubeGrid.CheckMountPointsForSide(a.Definition, a.Definition.GetBuildProgressModelMountPoints(1),
            ref orientationA, ref origin, ref step, b.Definition,
            b.Definition.GetBuildProgressModelMountPoints(1), ref orientationB, ref neighbor);
        cache.Add((a.Id, b.Id, step), connected);
        return connected;
    }
}

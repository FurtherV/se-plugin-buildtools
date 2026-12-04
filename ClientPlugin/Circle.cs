using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Sandbox.Definitions;
using Sandbox.Game.Entities;
using VRage;
using VRage.Game;
using VRageMath;

namespace BuildTools;

internal static class Circle
{
    private const int BlockLimit = 50_000;
    private static readonly Vector3I[] Neighbors =
        [Vector3I.Right, Vector3I.Left, Vector3I.Forward, Vector3I.Backward];

    private sealed record Shape(int Id, MyCubeBlockDefinition Definition, MyBlockOrientation Orientation, ulong Mask);
    private sealed record Cut(Vector3I Cell, Shape Shape, Vector3I Other, Shape Tip, int Gain);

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
        var cells = new Dictionary<Vector3I, Shape>();
        var boundary = new Dictionary<Vector3I, ulong>();
        var inner = thickness == 0 ? 0 : radius - thickness;
        double outerSquared = (double)radius * radius;
        double innerSquared = (double)inner * inner;

        if (Math.PI * (outerSquared - innerSquared) > BlockLimit / height)
            throw new ArgumentException(EnglishText.Format(EnglishText.BlockLimit, BlockLimit));

        for (var x = -radius; x <= radius; x++)
        {
            var nearX = Math.Max(0, Math.Abs(x) - 0.5);
            var extent = (int)Math.Min(radius, Math.Sqrt(outerSquared - nearX * nearX) + 0.5);
            for (var z = -extent; z <= extent; z++)
            {
                var nearZ = Math.Max(0, Math.Abs(z) - 0.5);
                var farX = Math.Abs(x) + 0.5;
                var farZ = Math.Abs(z) + 0.5;
                if (z <= 0 && farX * farX + farZ * farZ <= innerSquared)
                {
                    z = (int)Math.Sqrt(innerSquared - farX * farX) - 1;
                    continue;
                }
                var near = nearX * nearX + nearZ * nearZ;
                var far = farX * farX + farZ * farZ;
                if (near >= outerSquared || far <= innerSquared)
                    continue;

                var cell = new Vector3I(x, 0, z);
                cells.Add(cell, cubeShape);
                if (cells.Count > BlockLimit / height)
                    throw new ArgumentException(EnglishText.Format(EnglishText.BlockLimit, BlockLimit));

                if (far > outerSquared || near < innerSquared)
                    boundary.Add(cell, Sample((dx, dz) =>
                    {
                        var squared = (x + dx) * (x + dx) + (z + dz) * (z + dz);
                        return squared <= outerSquared && squared >= innerSquared;
                    }));
            }
        }

        var cuts = new List<Cut>();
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
            var wideBase = Wedge(slopeBase, 0.5, 0.5);
            var tip = Wedge(slopeTip, 0.5, 0);
            var singleAllowed = height == 1 || Connected(single, single, Vector3I.Up, contacts);
            var pairAllowed = Connected(wideBase, tip, -forward, contacts) && (height == 1 ||
                (Connected(wideBase, wideBase, Vector3I.Up, contacts) && Connected(tip, tip, Vector3I.Up, contacts)));

            foreach (var (cell, mask) in boundary)
            {
                var gain = Gain(mask, single.Mask);
                if (singleAllowed && gain > 0)
                    cuts.Add(new Cut(cell, single, default, null, gain));

                var other = cell - forward;
                if (pairAllowed && cells.ContainsKey(other))
                {
                    gain = Gain(mask, wideBase.Mask) + Gain(boundary.GetValueOrDefault(other, ulong.MaxValue), tip.Mask);
                    if (gain > 0)
                        cuts.Add(new Cut(cell, wideBase, other, tip, gain));
                }

                // A base can sit just inside the boundary while its tip follows the curve.
                var baseCell = cell + forward;
                if (pairAllowed && cells.ContainsKey(baseCell) && !boundary.ContainsKey(baseCell))
                {
                    gain = Gain(ulong.MaxValue, wideBase.Mask) + Gain(mask, tip.Mask);
                    if (gain > 0)
                        cuts.Add(new Cut(baseCell, wideBase, cell, tip, gain));
                }
            }
        }

        var seen = new HashSet<Vector3I>();
        var pending = new Queue<Vector3I>();
        bool IsConnected()
        {
            seen.Clear();
            pending.Clear();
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

            return seen.Count == cells.Count;
        }

        foreach (var cut in cuts.OrderByDescending(cut => cut.Gain).ThenBy(cut => cut.Cell.X)
                     .ThenBy(cut => cut.Cell.Z).ThenBy(cut => cut.Shape.Id))
        {
            if (cells[cut.Cell] != cubeShape || (cut.Tip != null && cells[cut.Other] != cubeShape))
                continue;

            cells[cut.Cell] = cut.Shape;
            if (cut.Tip != null)
                cells[cut.Other] = cut.Tip;
            if (IsConnected())
                continue;

            cells[cut.Cell] = cubeShape;
            if (cut.Tip != null)
                cells[cut.Other] = cubeShape;
        }

        if (!IsConnected())
            throw new InvalidOperationException(EnglishText.DisconnectedCircle);

        var grid = new MyObjectBuilder_CubeGrid
        {
            DisplayName = EnglishText.CircleName,
            GridSizeEnum = size,
            PositionAndOrientation = MyPositionAndOrientation.Default,
            CubeBlocks = new List<MyObjectBuilder_CubeBlock>(cells.Count * height)
        };
        for (var y = 0; y < height; y++)
        foreach (var (cell, shape) in cells)
        {
            grid.CubeBlocks.Add(new MyObjectBuilder_CubeBlock
            {
                SubtypeName = shape.Definition.Id.SubtypeName,
                Min = cell + new Vector3I(0, y, 0),
                BlockOrientation = shape.Orientation,
                BuildPercent = 1,
                IntegrityPercent = 1
            });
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

    private static ulong Sample(Func<double, double, bool> contains)
    {
        ulong mask = 0;
        for (var z = 0; z < 8; z++)
        for (var x = 0; x < 8; x++)
        {
            if (contains((x + 0.5) / 8 - 0.5, (z + 0.5) / 8 - 0.5))
                mask |= 1UL << (z * 8 + x);
        }

        return mask;
    }

    private static int Gain(ulong desired, ulong candidate) =>
        BitOperations.PopCount(~desired) - BitOperations.PopCount(desired ^ candidate);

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



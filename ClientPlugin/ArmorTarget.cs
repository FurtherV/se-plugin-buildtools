using System.Collections.Generic;
using System.Linq;
using Sandbox.Engine.Physics;
using Sandbox.Game.Entities;
using Sandbox.Game.Multiplayer;
using Sandbox.Game.World;
using VRageMath;

namespace BuildTools;

internal static partial class ArmorConversion
{
    internal static string ConvertTarget(bool toHeavy)
    {
        var camera = MySector.MainCamera;
        if (camera == null)
            return EnglishText.CameraUnavailable;

        var origin = camera.Position;
        var hits = new List<MyPhysics.HitInfo>();
        MyPhysics.CastRay(origin, origin + camera.WorldMatrix.Forward * 200, hits);
        foreach (var hit in hits.OrderBy(hit => hit.HkHitInfo.HitFraction))
        {
            var entity = hit.HkHitInfo.GetHitEntity()?.GetTopMostParent();
            if (entity != null && ReferenceEquals(entity, MySession.Static.LocalCharacter))
                continue;
            if (entity is not MyCubeGrid grid)
                break;

            var pairs = ArmorPair.Defaults();
            var sourceIds = pairs.Select(pair =>
            {
                ArmorPair.TryId(toHeavy ? pair.Light : pair.Heavy, out var id);
                return id;
            }).ToHashSet();
            var candidates = grid.CubeBlocks.Count(block => sourceIds.Contains(block.BlockDefinition.Id));
            var error = Convert(grid, new BoundingBoxI(grid.Min, grid.Max), toHeavy, pairs, Sync.MyId, out var count);
            return error ?? EnglishText.Format(EnglishText.ConversionResult, count, candidates - count);
        }

        return EnglishText.GridTargetRequired;
    }
}


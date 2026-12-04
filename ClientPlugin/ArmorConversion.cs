using System;
using System.Collections.Generic;
using HarmonyLib;
using Sandbox.Definitions;
using Sandbox.Game.Entities;
using Sandbox.Game.Entities.Cube;
using Sandbox.Game.SessionComponents;
using Sandbox.Game.World;
using VRage.Game;
using VRage.Game.ObjectBuilders.Components;
using VRage.Utils;
using VRageMath;

namespace BuildTools
{
    [HarmonyPatch(typeof(MyCubeGrid), nameof(MyCubeGrid.DetectMerge))]
    internal static partial class ArmorConversion
    {
        [ThreadStatic]
        private static MyCubeGrid replacingGrid;

        private static bool Prefix(MyCubeGrid __instance) => !IsReplacing(__instance);

        private static bool IsReplacing(MyCubeGrid grid) => replacingGrid != null && replacingGrid == grid;

        private static string Convert(MyCubeGrid grid, BoundingBoxI box,
            bool toHeavy, ArmorPair[] pairs, ulong user, out int count)
        {
            count = 0;
            if (grid.Closed || grid.MarkedForClose || grid.IsPreview || grid.Physics == null)
                return EnglishText.GridUnavailable;
            var error = ArmorPair.Validate(pairs);
            if (error != null)
                return error;

            var targets = new Dictionary<MyDefinitionId, MyCubeBlockDefinition>();
            foreach (var pair in pairs)
            {
                ArmorPair.TryId(toHeavy ? pair.Light : pair.Heavy, out var source);
                ArmorPair.TryId(toHeavy ? pair.Heavy : pair.Light, out var target);
                var a = ArmorPair.Resolve(source);
                var b = ArmorPair.Resolve(target);
                if (a == null || b == null || (pair.VanillaOnly && (!a.Context.IsBaseGame || !b.Context.IsBaseGame)))
                    continue;
                targets.Add(source, b);
            }

            var changes = new List<(MySlimBlock Block, MyObjectBuilder_CubeBlock Original, MyObjectBuilder_CubeBlock Replacement)>();
            foreach (var block in grid.CubeBlocks)
            {
                if (block.FatBlock != null || !targets.TryGetValue(block.BlockDefinition.Id, out var target))
                    continue;

                if (!MySessionComponentSafeZones.IsActionAllowed(block.WorldAABB, MySafeZoneAction.Building, 0, user)
                    || !MySessionComponentSafeZones.IsActionAllowed(block.WorldAABB, MySafeZoneAction.Grinding, 0, user))
                    return EnglishText.SafeZonePreventsConversion;

                var original = block.GetObjectBuilder();
                if (original.MultiBlockId != 0 || original.ConstructionStockpile != null)
                    continue;
                if (!ArmorPair.MountsMatch(block.BlockDefinition, target, original.BuildPercent))
                    continue;

                if (MySession.Static.GetComponent<MySessionComponentDLC>()?.HasDefinitionDLC(target, user) == false)
                    return EnglishText.ArmorDlcRequired;

                var replacement = (MyObjectBuilder_CubeBlock)original.Clone();
                replacement.SubtypeName = target.Id.SubtypeName;
                changes.Add((block, original, replacement));
            }

            var attempted = 0;
            replacingGrid = grid;
            try
            {
                while (attempted < changes.Count)
                {
                    var change = changes[attempted++];
                    grid.RemoveBlock(change.Block, true);
                    grid.SendRemovedBlocks();
                    if (!Insert(grid, change.Block.Position, change.Block.Max, change.Replacement))
                        throw new InvalidOperationException(EnglishText.ReplacementFailed);
                }
                count = attempted;
                return null;
            }
            catch (Exception errorDuringBuild)
            {
                MyLog.Default.WriteLine($"BuildTools armor conversion failed: {errorDuringBuild}");
                var restored = true;
                while (attempted > 0)
                {
                    var previous = changes[--attempted];
                    try
                    {
                        var present = grid.GetCubeBlock(previous.Block.Min);
                        if (present == previous.Block)
                            continue;

                        if (present != null)
                            grid.RemoveBlock(present, true);
                        grid.SendRemovedBlocks();
                        restored &= Insert(grid, previous.Block.Position, previous.Block.Max, previous.Original);
                    }
                    catch (Exception rollbackError)
                    {
                        MyLog.Default.WriteLine($"BuildTools armor rollback failed: {rollbackError}");
                        restored = false;
                    }
                }
                return restored
                    ? EnglishText.OriginalArmorRestored
                    : EnglishText.ArmorRestoreFailed;
            }
            finally
            {
                replacingGrid = null;
                if (changes.Count != 0)
                {
                    RefreshBounds(grid);
                    grid.Physics?.AddDirtyArea(box.Min, box.Max);
                }
            }
        }

        private static readonly System.Action<MyCubeGrid> RefreshBounds = AccessTools.MethodDelegate<System.Action<MyCubeGrid>>(AccessTools.Method(typeof(MyCubeGrid), "RecalcBounds"));

        private static bool Insert(MyCubeGrid grid, Vector3I position, Vector3I max, MyObjectBuilder_CubeBlock block)
        {
            var id = block.GetId();
            ((MyBlockOrientation)block.BlockOrientation).GetQuaternion(out var rotation);
            var location = new MyCubeGrid.MyBlockLocation(id, block.Min, max, position, rotation, block.EntityId, block.Owner);
            var visuals = new MyCubeGrid.MyBlockVisuals(((Vector3)block.ColorMaskHSV).PackHSVToUint(), MyStringHash.GetOrCompute(block.SkinSubtypeId ?? ""));
            grid.BuildBlockSucess(visuals, location, block, 0, true, block.Owner);
            if (grid.GetCubeBlock(position)?.BlockDefinition.Id != id)
                return false;

            return true;
        }
    }
}







using System.Collections.Generic;
using System.Linq;
using Sandbox.Definitions;
using VRage.Game;

namespace BuildTools
{
    public sealed class ArmorPair
    {
        public string Light { get; set; }
        public string Heavy { get; set; }
        public bool VanillaOnly { get; set; }

        public ArmorPair Copy() => (ArmorPair)MemberwiseClone();

        private static ArmorPair Vanilla(string light, string heavy) => new ArmorPair
        {
            Light = "MyObjectBuilder_CubeBlock/" + light,
            Heavy = "MyObjectBuilder_CubeBlock/" + heavy,
            VanillaOnly = true,
        };

        public static ArmorPair[] Defaults() => new[]
        {
            Vanilla("HalfArmorBlock", "HeavyHalfArmorBlock"),
            Vanilla("HalfSlopeArmorBlock", "HeavyHalfSlopeArmorBlock"),
            Vanilla("LargeBlockArmorCornerSquare", "LargeBlockHeavyArmorCornerSquare"),
            Vanilla("LargeBlockArmorCornerSquareInverted", "LargeBlockHeavyArmorCornerSquareInverted"),
            Vanilla("LargeBlockArmorHalfCorner", "LargeBlockHeavyArmorHalfCorner"),
            Vanilla("LargeBlockArmorHalfSlopeCorner", "LargeBlockHeavyArmorHalfSlopeCorner"),
            Vanilla("LargeBlockArmorHalfSlopeCornerInverted", "LargeBlockHeavyArmorHalfSlopeCornerInverted"),
            Vanilla("LargeBlockArmorHalfSlopedCorner", "LargeBlockHeavyArmorHalfSlopedCorner"),
            Vanilla("LargeBlockArmorHalfSlopedCornerBase", "LargeBlockHeavyArmorHalfSlopedCornerBase"),
            Vanilla("LargeBlockArmorHalfSlopeInverted", "LargeBlockHeavyArmorHalfSlopeInverted"),
            Vanilla("LargeBlockArmorRaisedSlopedCorner", "LargeBlockHeavyArmorRaisedSlopedCorner"),
            Vanilla("LargeBlockArmorSlopedCorner", "LargeBlockHeavyArmorSlopedCorner"),
            Vanilla("LargeBlockArmorSlopedCornerBase", "LargeBlockHeavyArmorSlopedCornerBase"),
            Vanilla("LargeBlockArmorSlopedCornerTip", "LargeBlockHeavyArmorSlopedCornerTip"),
            Vanilla("LargeBlockArmorSlopeTransition", "LargeBlockHeavyArmorSlopeTransition"),
            Vanilla("LargeBlockArmorSlopeTransitionBase", "LargeBlockHeavyArmorSlopeTransitionBase"),
            Vanilla("LargeBlockArmorSlopeTransitionBaseMirrored", "LargeBlockHeavyArmorSlopeTransitionBaseMirrored"),
            Vanilla("LargeBlockArmorSlopeTransitionMirrored", "LargeBlockHeavyArmorSlopeTransitionMirrored"),
            Vanilla("LargeBlockArmorSlopeTransitionTip", "LargeBlockHeavyArmorSlopeTransitionTip"),
            Vanilla("LargeBlockArmorSlopeTransitionTipMirrored", "LargeBlockHeavyArmorSlopeTransitionTipMirrored"),
            Vanilla("LargeBlockArmorSquareSlopedCornerBase", "LargeBlockHeavyArmorSquareSlopedCornerBase"),
            Vanilla("LargeBlockArmorSquareSlopedCornerTip", "LargeBlockHeavyArmorSquareSlopedCornerTip"),
            Vanilla("LargeBlockArmorSquareSlopedCornerTipInv", "LargeBlockHeavyArmorSquareSlopedCornerTipInv"),
            Vanilla("LargeBlockArmorBlock", "LargeHeavyBlockArmorBlock"),
            Vanilla("LargeBlockArmorCorner", "LargeHeavyBlockArmorCorner"),
            Vanilla("LargeBlockArmorCorner2Base", "LargeHeavyBlockArmorCorner2Base"),
            Vanilla("LargeBlockArmorCorner2Tip", "LargeHeavyBlockArmorCorner2Tip"),
            Vanilla("LargeBlockArmorCornerInv", "LargeHeavyBlockArmorCornerInv"),
            Vanilla("LargeBlockArmorInvCorner2Base", "LargeHeavyBlockArmorInvCorner2Base"),
            Vanilla("LargeBlockArmorInvCorner2Tip", "LargeHeavyBlockArmorInvCorner2Tip"),
            Vanilla("LargeBlockArmorRoundCorner", "LargeHeavyBlockArmorRoundCorner"),
            Vanilla("LargeBlockArmorRoundCornerInv", "LargeHeavyBlockArmorRoundCornerInv"),
            Vanilla("LargeBlockArmorRoundSlope", "LargeHeavyBlockArmorRoundSlope"),
            Vanilla("LargeBlockArmorSlope", "LargeHeavyBlockArmorSlope"),
            Vanilla("LargeBlockArmorSlope2Base", "LargeHeavyBlockArmorSlope2Base"),
            Vanilla("LargeBlockArmorSlope2Tip", "LargeHeavyBlockArmorSlope2Tip"),
            Vanilla("LargeHalfArmorBlock", "LargeHeavyHalfArmorBlock"),
            Vanilla("LargeHalfSlopeArmorBlock", "LargeHeavyHalfSlopeArmorBlock"),
            Vanilla("SmallBlockArmorCornerSquare", "SmallBlockHeavyArmorCornerSquare"),
            Vanilla("SmallBlockArmorCornerSquareInverted", "SmallBlockHeavyArmorCornerSquareInverted"),
            Vanilla("SmallBlockArmorHalfCorner", "SmallBlockHeavyArmorHalfCorner"),
            Vanilla("SmallBlockArmorHalfSlopeCorner", "SmallBlockHeavyArmorHalfSlopeCorner"),
            Vanilla("SmallBlockArmorHalfSlopeCornerInverted", "SmallBlockHeavyArmorHalfSlopeCornerInverted"),
            Vanilla("SmallBlockArmorHalfSlopedCorner", "SmallBlockHeavyArmorHalfSlopedCorner"),
            Vanilla("SmallBlockArmorHalfSlopedCornerBase", "SmallBlockHeavyArmorHalfSlopedCornerBase"),
            Vanilla("SmallBlockArmorHalfSlopeInverted", "SmallBlockHeavyArmorHalfSlopeInverted"),
            Vanilla("SmallBlockArmorRaisedSlopedCorner", "SmallBlockHeavyArmorRaisedSlopedCorner"),
            Vanilla("SmallBlockArmorSlopedCorner", "SmallBlockHeavyArmorSlopedCorner"),
            Vanilla("SmallBlockArmorSlopedCornerBase", "SmallBlockHeavyArmorSlopedCornerBase"),
            Vanilla("SmallBlockArmorSlopedCornerTip", "SmallBlockHeavyArmorSlopedCornerTip"),
            Vanilla("SmallBlockArmorSlopeTransition", "SmallBlockHeavyArmorSlopeTransition"),
            Vanilla("SmallBlockArmorSlopeTransitionBase", "SmallBlockHeavyArmorSlopeTransitionBase"),
            Vanilla("SmallBlockArmorSlopeTransitionBaseMirrored", "SmallBlockHeavyArmorSlopeTransitionBaseMirrored"),
            Vanilla("SmallBlockArmorSlopeTransitionMirrored", "SmallBlockHeavyArmorSlopeTransitionMirrored"),
            Vanilla("SmallBlockArmorSlopeTransitionTip", "SmallBlockHeavyArmorSlopeTransitionTip"),
            Vanilla("SmallBlockArmorSlopeTransitionTipMirrored", "SmallBlockHeavyArmorSlopeTransitionTipMirrored"),
            Vanilla("SmallBlockArmorSquareSlopedCornerBase", "SmallBlockHeavyArmorSquareSlopedCornerBase"),
            Vanilla("SmallBlockArmorSquareSlopedCornerTip", "SmallBlockHeavyArmorSquareSlopedCornerTip"),
            Vanilla("SmallBlockArmorSquareSlopedCornerTipInv", "SmallBlockHeavyArmorSquareSlopedCornerTipInv"),
            Vanilla("SmallBlockArmorBlock", "SmallHeavyBlockArmorBlock"),
            Vanilla("SmallBlockArmorCorner", "SmallHeavyBlockArmorCorner"),
            Vanilla("SmallBlockArmorCorner2Base", "SmallHeavyBlockArmorCorner2Base"),
            Vanilla("SmallBlockArmorCorner2Tip", "SmallHeavyBlockArmorCorner2Tip"),
            Vanilla("SmallBlockArmorCornerInv", "SmallHeavyBlockArmorCornerInv"),
            Vanilla("SmallBlockArmorInvCorner2Base", "SmallHeavyBlockArmorInvCorner2Base"),
            Vanilla("SmallBlockArmorInvCorner2Tip", "SmallHeavyBlockArmorInvCorner2Tip"),
            Vanilla("SmallBlockArmorRoundCorner", "SmallHeavyBlockArmorRoundCorner"),
            Vanilla("SmallBlockArmorRoundCornerInv", "SmallHeavyBlockArmorRoundCornerInv"),
            Vanilla("SmallBlockArmorRoundSlope", "SmallHeavyBlockArmorRoundSlope"),
            Vanilla("SmallBlockArmorSlope", "SmallHeavyBlockArmorSlope"),
            Vanilla("SmallBlockArmorSlope2Base", "SmallHeavyBlockArmorSlope2Base"),
            Vanilla("SmallBlockArmorSlope2Tip", "SmallHeavyBlockArmorSlope2Tip"),
            Vanilla("LargeArmor2x1HalfSlopedPanelLightLeft", "LargeArmor2x1HalfSlopedPanelHeavyLeft"),
            Vanilla("LargeArmor2x1HalfSlopedPanelLightRight", "LargeArmor2x1HalfSlopedPanelHeavyRight"),
            Vanilla("LargeArmor2x1HalfSlopedTipPanelLightLeft", "LargeArmor2x1HalfSlopedTipPanelHeavyLeft"),
            Vanilla("LargeArmor2x1HalfSlopedTipPanelLightRight", "LargeArmor2x1HalfSlopedTipPanelHeavyRight"),
            Vanilla("LargeArmor2x1SlopedPanelLight", "LargeArmor2x1SlopedPanelHeavy"),
            Vanilla("LargeArmor2x1SlopedPanelTipLight", "LargeArmor2x1SlopedPanelTipHeavy"),
            Vanilla("LargeArmor2x1SlopedSideBasePanelLight", "LargeArmor2x1SlopedSideBasePanelHeavy"),
            Vanilla("LargeArmor2x1SlopedSideBasePanelLightInv", "LargeArmor2x1SlopedSideBasePanelHeavyInv"),
            Vanilla("LargeArmor2x1SlopedSideTipPanelLight", "LargeArmor2x1SlopedSideTipPanelHeavy"),
            Vanilla("LargeArmor2x1SlopedSideTipPanelLightInv", "LargeArmor2x1SlopedSideTipPanelHeavyInv"),
            Vanilla("LargeArmorCenterPanelLight", "LargeArmorCenterPanelHeavy"),
            Vanilla("LargeArmorHalfCenterPanelLight", "LargeArmorHalfCenterPanelHeavy"),
            Vanilla("LargeArmorHalfPanelLight", "LargeArmorHalfPanelHeavy"),
            Vanilla("LargeArmorHalfSlopedPanelLight", "LargeArmorHalfSlopedPanelHeavy"),
            Vanilla("LargeArmorPanelLight", "LargeArmorPanelHeavy"),
            Vanilla("LargeArmorQuarterPanelLight", "LargeArmorQuarterPanelHeavy"),
            Vanilla("LargeArmorSlopedPanelLight", "LargeArmorSlopedPanelHeavy"),
            Vanilla("LargeArmorSlopedSidePanelLight", "LargeArmorSlopedSidePanelHeavy"),
            Vanilla("LargeRoundArmorPanelCornerLight", "LargeRoundArmorPanelCornerHeavy"),
            Vanilla("LargeRoundArmorPanelFaceLight", "LargeRoundArmorPanelFaceHeavy"),
            Vanilla("LargeRoundArmorPanelInvertedCornerLight", "LargeRoundArmorPanelInvertedCornerHeavy"),
            Vanilla("LargeRoundArmorPanelLight", "LargeRoundArmorPanelHeavy"),
            Vanilla("SmallArmor2x1HalfSlopedPanelLightLeft", "SmallArmor2x1HalfSlopedPanelHeavyLeft"),
            Vanilla("SmallArmor2x1HalfSlopedPanelLightRight", "SmallArmor2x1HalfSlopedPanelHeavyRight"),
            Vanilla("SmallArmor2x1HalfSlopedTipPanelLightLeft", "SmallArmor2x1HalfSlopedTipPanelHeavyLeft"),
            Vanilla("SmallArmor2x1HalfSlopedTipPanelLightRight", "SmallArmor2x1HalfSlopedTipPanelHeavyRight"),
            Vanilla("SmallArmor2x1SlopedPanelLight", "SmallArmor2x1SlopedPanelHeavy"),
            Vanilla("SmallArmor2x1SlopedPanelTipLight", "SmallArmor2x1SlopedPanelTipHeavy"),
            Vanilla("SmallArmor2x1SlopedSideBasePanelLight", "SmallArmor2x1SlopedSideBasePanelHeavy"),
            Vanilla("SmallArmor2x1SlopedSideBasePanelLightInv", "SmallArmor2x1SlopedSideBasePanelHeavyInv"),
            Vanilla("SmallArmor2x1SlopedSideTipPanelLight", "SmallArmor2x1SlopedSideTipPanelHeavy"),
            Vanilla("SmallArmor2x1SlopedSideTipPanelLightInv", "SmallArmor2x1SlopedSideTipPanelHeavyInv"),
            Vanilla("SmallArmorCenterPanelLight", "SmallArmorCenterPanelHeavy"),
            Vanilla("SmallArmorHalfCenterPanelLight", "SmallArmorHalfCenterPanelHeavy"),
            Vanilla("SmallArmorHalfPanelLight", "SmallArmorHalfPanelHeavy"),
            Vanilla("SmallArmorHalfSlopedPanelLight", "SmallArmorHalfSlopedPanelHeavy"),
            Vanilla("SmallArmorPanelLight", "SmallArmorPanelHeavy"),
            Vanilla("SmallArmorQuarterPanelLight", "SmallArmorQuarterPanelHeavy"),
            Vanilla("SmallArmorSlopedPanelLight", "SmallArmorSlopedPanelHeavy"),
            Vanilla("SmallArmorSlopedSidePanelLight", "SmallArmorSlopedSidePanelHeavy"),
            Vanilla("SmallRoundArmorPanelCornerLight", "SmallRoundArmorPanelCornerHeavy"),
            Vanilla("SmallRoundArmorPanelFaceLight", "SmallRoundArmorPanelFaceHeavy"),
            Vanilla("SmallRoundArmorPanelInvertedCornerLight", "SmallRoundArmorPanelInvertedCornerHeavy"),
            Vanilla("SmallRoundArmorPanelLight", "SmallRoundArmorPanelHeavy"),
        };

        public static bool TryId(string text, out MyDefinitionId id) =>
            MyDefinitionId.TryParse(text ?? "", out id);

        public static MyCubeBlockDefinition Resolve(MyDefinitionId id)
        {
            var manager = MyDefinitionManager.Static;
            return manager != null && manager.TryGetCubeBlockDefinition(id, out var definition)
                ? definition
                : null;
        }

        public static string Validate(IEnumerable<ArmorPair> pairs)
        {
            var used = new HashSet<MyDefinitionId>();
            foreach (var row in pairs)
            {
                if (row == null || !TryId(row.Light, out var light) || !TryId(row.Heavy, out var heavy))
                    return EnglishText.InvalidArmorPairDefinitionId;
                if (!used.Add(light) || !used.Add(heavy))
                    return EnglishText.DuplicatePairing;
                var a = Resolve(light);
                var b = Resolve(heavy);
                if (a != null && b != null && (!row.VanillaOnly || (a.Context.IsBaseGame && b.Context.IsBaseGame)) && !Compatible(a, b))
                    return EnglishText.Format(EnglishText.IncompatiblePairing, light, heavy);
            }
            return null;
        }

        public static bool Compatible(MyCubeBlockDefinition a, MyCubeBlockDefinition b) =>
            a.Id.TypeId == typeof(MyObjectBuilder_CubeBlock)
            && b.Id.TypeId == typeof(MyObjectBuilder_CubeBlock)
            && a.CubeSize == b.CubeSize
            && a.Size == b.Size
            && a.Center == b.Center
            && !a.IsGeneratedBlock
            && !b.IsGeneratedBlock;

        public static bool MountsMatch(MyCubeBlockDefinition source, MyCubeBlockDefinition target, float integrity)
        {
            var sourceMounts = source.GetBuildProgressModelMountPoints(integrity);
            var targetMounts = target.GetBuildProgressModelMountPoints(integrity);
            if (sourceMounts == null || targetMounts == null)
                return sourceMounts == targetMounts;
            return Mounts(sourceMounts).ToHashSet().SetEquals(Mounts(targetMounts));
        }

        private static IEnumerable<(VRageMath.Vector3I, VRageMath.Vector3, VRageMath.Vector3, string, bool, byte, byte)> Mounts(
            MyCubeBlockDefinition.MountPoint[] points) =>
            points.Where(point => point.Enabled).Select(point => (point.Normal, point.Start, point.End,
                point.CouplingTag, point.AllowCouplingWithItself, point.ExclusionMask, point.PropertiesMask));
    }
}


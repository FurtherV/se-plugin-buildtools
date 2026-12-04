using System;
using HarmonyLib;
using Sandbox;
using Sandbox.Engine.Platform;
using Sandbox.Game.Entities.Cube;
using Sandbox.Game.Multiplayer;
using Sandbox.Game.SessionComponents.Clipboard;
using Sandbox.Game.World;
using Sandbox.ModAPI;
using VRage.Game;
using VRage.Plugins;
using VRage.Utils;
using VRageMath;

namespace BuildTools;

public sealed class Plugin : IPlugin
{
    private const string PluginName = "BuildTools";

    private Harmony harmony;
    private static MySession previewSession;
    private static MyGridClipboard previewClipboard;
    private static MyObjectBuilder_CubeGrid previewGrid;

    public void Init(object gameInstance)
    {
        if (Sync.IsDedicated)
            return;

        harmony = new Harmony(PluginName);
        harmony.PatchAll(typeof(Plugin).Assembly);
        MyAPIUtilities.Static.MessageEntered += OnMessage;
    }

    public void Update()
    {
        if (previewGrid != null && (!Allowed(previewSession) || !IsPreview(previewClipboard)))
            ClearPreview();
    }

    public void Dispose()
    {
        if (harmony == null)
            return;

        MyAPIUtilities.Static.MessageEntered -= OnMessage;
        ClearPreview();
        harmony.UnpatchAll(harmony.Id);
    }

    private static bool Allowed(MySession session) =>
        session != null && ReferenceEquals(session, MySession.Static)
        && session.OnlineMode == MyOnlineModeEnum.OFFLINE && session.CreativeMode
        && Sync.IsServer && !Sync.MultiplayerActive && !Sync.IsDedicated;

    private static void OnMessage(string message, ref bool sendToOthers)
    {
        var args = message.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
        if (args.Length == 0 || !args[0].Equals("/bt", StringComparison.OrdinalIgnoreCase))
            return;

        sendToOthers = false;
        var session = MySession.Static;
        MySandboxGame.Static.Invoke(() => Execute(session, args), PluginName);
    }

    private static void Execute(MySession session, string[] args)
    {
        if (!Allowed(session))
        {
            Reply(EnglishText.OfflineCreativeRequired);
            return;
        }

        try
        {
            var command = args.Length > 1 ? args[1].ToLowerInvariant() : "help";
            switch (command)
            {
                case "circle":
                case "sphere":
                case "box":
                case "cyl":
                case "cylinder":
                case "ellipsoid":
                case "torus":
                case "pyramid":
                    if (!session.IsCopyPastingEnabled || MyClipboardComponent.Static == null)
                        throw new InvalidOperationException(EnglishText.CopyPasteRequired);

                    var grid = command == "circle"
                        ? Circle.Create(args, out var distance)
                        : VoxelShape.Create(command == "cylinder" ? "cyl" : command, args, out distance);
                    if (!Allowed(session))
                        return;
                    MyClipboardComponent.Static.DeactivateCopyPaste();
                    var clipboard = MyClipboardComponent.Static.Clipboard;
                    clipboard.SetGridFromBuilders([grid], Vector3.Zero, distance);
                    previewSession = session;
                    previewClipboard = clipboard;
                    previewGrid = grid;
                    MyClipboardComponent.Static.Paste();
                    break;

                case "convert" when args.Length == 3 && args[2].ToLowerInvariant() is "light" or "heavy":
                    Reply(ArmorConversion.ConvertTarget(args[2].Equals("heavy", StringComparison.OrdinalIgnoreCase)));
                    break;

                default:
                    Reply(EnglishText.CircleUsage);
                    Reply(EnglishText.ConvertUsage);
                    Reply(EnglishText.ShapeHelp);
                    break;
            }
        }
        catch (Exception error)
        {
            MyLog.Default.WriteLine($"BuildTools: {error}");
            Reply(error.Message);
        }
    }

    private static bool IsPreview(MyGridClipboard clipboard) =>
        previewGrid != null && ReferenceEquals(clipboard, previewClipboard)
        && clipboard.CopiedGrids.Count > 0 && ReferenceEquals(clipboard.CopiedGrids[0], previewGrid);

    private static void ClearPreview()
    {
        if (IsPreview(previewClipboard))
            previewClipboard.ClearClipboard();

        previewGrid = null;
        previewClipboard = null;
        previewSession = null;
    }

    private static void Reply(string message) => MyAPIGateway.Utilities?.ShowMessage(PluginName, message);

    [HarmonyPatch(typeof(MyGridClipboard), "PasteGridInternal")]
    private static class PasteGuard
    {
        private static bool Prefix(MyGridClipboard __instance, ref bool __result)
        {
            if (!IsPreview(__instance) || Allowed(previewSession))
                return true;

            ClearPreview();
            __result = false;
            return false;
        }
    }
}

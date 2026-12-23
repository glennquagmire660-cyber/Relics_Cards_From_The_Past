/*
using HarmonyLib;
using Steamworks;
using System;
using System.Threading;
using System.Threading.Tasks;
using Godot;

namespace App1.App1Code.Patches;

[HarmonyPatch]
public static class RichPresencePatch
{
    private static bool _hooked;

    public static void Start()
    {
        GD.Print("[RichPresence] Start() 被调用");

        if (!_hooked)
        {
            TryHook();
            _hooked = true;
        }

        _ = Loop(CancellationToken.None);
    }

    private static void TryHook()
    {
        var harmony = new Harmony("app1.richpresence.hook");

        // 挂钩 SetRichPresence
        var setMethod = AccessTools.Method(typeof(SteamFriends), "SetRichPresence");
        if (setMethod != null)
        {
            harmony.Patch(setMethod, postfix: new HarmonyMethod(typeof(RichPresencePatch), nameof(OnSet)));
            GD.Print("[RichPresence] 已挂钩 SetRichPresence");
        }
        else
        {
            GD.Print("[RichPresence] 找不到 SetRichPresence");
        }

        // 挂钩 ClearRichPresence
        var clearMethod = AccessTools.Method(typeof(SteamFriends), "ClearRichPresence");
        if (clearMethod != null)
        {
            harmony.Patch(clearMethod, postfix: new HarmonyMethod(typeof(RichPresencePatch), nameof(OnClear)));
            GD.Print("[RichPresence] 已挂钩 ClearRichPresence");
        }
    }

    public static void OnSet(string key, string value)
    {
        GD.Print($"[RichPresence] >>> 游戏调用 Set key='{key}' value='{value}'");
    }

    public static void OnClear()
    {
        GD.Print("[RichPresence] >>> 游戏调用 ClearRichPresence");
    }

    private static async Task Loop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                string display = SafeGet("steam_display");
                string status  = SafeGet("status");
                string connect = SafeGet("connect");

                GD.Print($"[RichPresence] 读取 steam_display='{display}' status='{status}' connect='{connect}'");
            }
            catch (Exception e)
            {
                GD.Print($"[RichPresence] 读取异常: {e.Message}");
            }

            await Task.Delay(5000, token);
        }
    }

    private static string SafeGet(string key)
    {
        try
        {
            var method = typeof(SteamFriends).GetMethod("GetRichPresence", new[] { typeof(string) });
            return method?.Invoke(null, new object[] { key }) as string ?? "(null)";
        }
        catch
        {
            return "(error)";
        }
    }
}
*/
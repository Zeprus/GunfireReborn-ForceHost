using System;
using HarmonyLib;

namespace ForceHost;

/// <summary>
/// Forces the P2P fight branch when the local player is the lobby captain, so the
/// captain's client keeps hosting the war server instead of deferring to a DGW fight server.
/// </summary>
[HarmonyPatch(typeof(ShowTeamManager), nameof(ShowTeamManager.CompareServerQuality))]
internal static class ForceHostPatch
{
    [HarmonyPrefix]
    private static bool Prefix()
    {
        try
        {
            if (!LobbyDataManager.IsCaptain()) return true;
            ShowTeamManager.OnP2PStartFight(false);
            return false;
        }
        catch (Exception e)
        {
            Plugin.Log.LogError($"ForceHost patch failed: {e}");
            return true;
        }
    }
}

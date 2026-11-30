using HarmonyLib;
using RedLoader;
using SonsSdk;
using TheForest.Items.Inventory;

namespace QuickInventory;

public class QuickInventory : SonsMod
{
    public QuickInventory() => HarmonyPatchAll = true;

    protected override void OnSdkInitialized() =>
        SdkEvents.OnSonsSceneInitialized.Subscribe(_ => { Fx.StopSpin(); Grid.Reset(); });

    protected override void OnGameStart() => Safe(() => Grid.Warm(TheForest.Utils.LocalPlayer.Inventory));

    static readonly HashSet<string> Seen = new();

    public static void Safe(Action a)
    {
        try { a(); }
        catch (Exception e) { if (Seen.Add(e.Message)) RLog.Error("[QuickInventory] " + e); }
    }

    [HarmonyPatch(typeof(PlayerInventory), nameof(PlayerInventory.ToggleInventoryCallback))]
    static class Toggle
    {
        static bool Prefix(PlayerInventory __instance)
        {
            if (Grid.Busy) return false;
            if (__instance.CurrentView != PlayerInventory.PlayerViews.World || __instance.IsInventoryToggleBlocked()) return true;
            var open = false;
            Safe(() => open = Grid.Open(__instance));
            return !open;
        }
    }
}

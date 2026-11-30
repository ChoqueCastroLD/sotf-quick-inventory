using Sons.Inventory;
using Sons.Items.Core;
using TheForest.Utils;
using TheForest.Items.Inventory;
using UnityEngine;
using static ItemUiData;
using Types = Sons.Items.Core.Types;
using static QuickInventory.Lang;

namespace QuickInventory;

// Item actions go through the same game paths as hotkeys and the 3D mat, so modded items behave the same.
// Verified live: TryEquip (hands), DoConsumedItemHotkey (eat/drink), TriggerItemHotkeyFromInventory (wear, gadgets),
// UnequipItemAtSlot (unequip). DropItemFromInventory only spawns the pickup (on clients it asks the host and returns null), so the count is removed here.
public static class Actions
{
    public static string LeftLabel(ItemData d) => d._uiData == null || d._uiData._leftClick == LeftClickCommands.none ? null : Title(d._uiData._leftClick.ToString());

    public static bool Equipped(PlayerInventory inv, int id) => inv._equipmentSlotsIds?.Contains(id) == true;

    public static string RightLabel(PlayerInventory inv, ItemData d)
    {
        var r = d._uiData?._rightClick ?? RightClickCommands.None;
        return r switch
        {
            RightClickCommands.None => null,
            RightClickCommands.Unequip when !Equipped(inv, d._id) => null,
            RightClickCommands.Combine or RightClickCommands.Open or RightClickCommands.Remove => $"{Title(r.ToString())} ({L("3D mat")})",
            _ => Title(r.ToString()),
        };
    }

    static string Title(string s) => L(s.Replace('_', ' ') is var t && t.Length > 0 ? char.ToUpper(t[0]) + t[1..] : t);

    static ItemHotkeyController Hotkeys => ItemHotkeyController._instance;

    public static void Left(PlayerInventory inv, int id)
    {
        var d = ItemDatabaseManager.ItemById(id);
        switch (d?._uiData?._leftClick ?? LeftClickCommands.none)
        {
            case LeftClickCommands.none:
                return;
            case LeftClickCommands.equip:
                Grid.Close();
                inv.TryEquip(id, false, true, false);
                return;
            case LeftClickCommands.eat:
            case LeftClickCommands.drink:
                Hotkeys.DoConsumedItemHotkey(-1, id);
                return;
            case LeftClickCommands.wear:
                Wear(inv, d);
                return;
            default:
                Grid.Close(true);
                Hotkeys.TriggerItemHotkeyFromInventory(-1, id);
                return;
        }
    }

    public static void Right(PlayerInventory inv, int id)
    {
        var d = ItemDatabaseManager.ItemById(id);
        switch (d?._uiData?._rightClick ?? RightClickCommands.None)
        {
            case RightClickCommands.None:
                return;
            case RightClickCommands.Unequip:
                if (Equipped(inv, id)) inv.UnequipItemAtSlot(d._equipmentSlot, false, true, false, false, false, false);
                return;
            case RightClickCommands.Eat:
            case RightClickCommands.Drink:
                Hotkeys.DoConsumedItemHotkey(-1, id);
                return;
            case RightClickCommands.Wear:
                Wear(inv, d);
                return;
            default: // Combine, Open, Remove need the crafting mat.
                Grid.Close(true);
                inv.Open();
                return;
        }
    }

    // Clothes go on the body through the clothing system (the hotkey path would put them in the hand).
    // Verified live: TryWearClothingPiece(id, true) takes it out of the inventory and puts back what it replaces.
    static Sons.Wearable.Clothing.PlayerClothingSystem _clothing;

    static void Wear(PlayerInventory inv, ItemData d)
    {
        var id = d._id;
        if (d._type.HasFlag(Types.Armor)) { WearArmour(inv, id); return; }
        if (d._type.HasFlag(Types.Clothing))
        {
            if (!_clothing && LocalPlayer.Transform) _clothing = LocalPlayer.Transform.GetComponentInChildren<Sons.Wearable.Clothing.PlayerClothingSystem>(true);
            if (_clothing && _clothing.TryWearClothingPiece(id, true)) return;
            if (_clothing) { Fx.Sound("event:/ui/menu/back"); return; }
        }
        Hotkeys.TriggerItemHotkeyFromInventory(-1, id);
    }

    // Armour has no hotkey path: the game puts it on from the 3D mat's armour item, which then takes the piece away.
    // Those items sit inactive under the inventory until the mat is first opened, so their references are filled here.
    // Verified live: TryPerformAction equips the next free slot but leaves the count alone.
    static readonly Dictionary<int, InventoryArmourItem> Armour = new();

    static void WearArmour(PlayerInventory inv, int id)
    {
        if (!Armour.TryGetValue(id, out var it) || !it)
        {
            Armour.Clear();
            foreach (var a in inv.GetComponentsInChildren<InventoryArmourItem>(true))
                if (a.transform.parent && a.transform.parent.name == "InventoryLayoutGroups" && !Armour.ContainsKey(a._itemId)) Armour[a._itemId] = a;
            if (!Armour.TryGetValue(id, out it)) return;
        }
        var sys = LocalPlayer.Stats ? LocalPlayer.Stats.ArmourSystem : null;
        var one = inv._itemInstanceManager.GetSingleInstance(id);
        if (!sys || one == null) return;
        if (!it._armourSystem) it._armourSystem = sys;
        if (!it._playerAnimator) it._playerAnimator = LocalPlayer.Animator;
        if (!it._armourPiece) it._armourPiece = sys.GetArmourPieceById(id);
        if (it.TryPerformAction(one, false)) inv.RemoveItem(id, 1, false, false, false, null, false);
        else Fx.Sound("event:/ui/menu/back");
    }

    // Only one that is not in your hands.
    public static bool CanDrop(PlayerInventory inv, ItemData d) => d._type.HasFlag(Types.Droppable) && !inv.BlockDrop && inv.AmountOf(d._id, false, false) > 0;

    public static void Drop(PlayerInventory inv, int id)
    {
        var d = ItemDatabaseManager.ItemById(id);
        if (d == null || !CanDrop(inv, d)) return;
        var n = inv.AmountOf(id, false, false);
        inv.DropItemFromInventory(id, out GameObject go);
        if ((go || BoltNetwork.isClient) && inv.AmountOf(id, false, false) == n) inv._itemInstanceManager.RemoveItems(id, 1, false);
    }
}

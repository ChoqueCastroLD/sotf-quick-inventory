using Sons.Items.Core;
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
                Hotkeys.TriggerItemHotkeyFromInventory(-1, id);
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
                Hotkeys.TriggerItemHotkeyFromInventory(-1, id);
                return;
            default: // Combine, Open, Remove need the crafting mat.
                Grid.Close(true);
                inv.Open();
                return;
        }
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

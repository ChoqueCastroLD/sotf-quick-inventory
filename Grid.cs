using System.Text.RegularExpressions;
using RedLoader;
using Sons.Items.Core;
using SonsSdk;
using TheForest.Items.Inventory;
using TheForest.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using GameInput = Sons.Input.InputSystem;
using Object = UnityEngine.Object;
using Types = Sons.Items.Core.Types;
using static QuickInventory.Lang;

namespace QuickInventory;

public static class Grid
{
    const int Columns = 11;
    const float Cell = 80, Gap = 7, Pad = 22, Bar = 56, Width = 1600, Height = 900, GridW = 964, TipWidth = 420;
    const string Id = "QuickInventory";
    static readonly string[] Groups = { "Weapons", "Tools", "Clothing", "Food", "Ammo", "Materials", "Other" };
    static readonly int[] GroupIcons = { 355, 431, 490, 433, 362, 419, 521 };
    static readonly string[][] Subs =
    {
        new[] { "Melee", "Ranged", "Throwables", "Attachments" }, new[] { "Tools", "Devices" }, new[] { "Outfits", "Armor", "Gear" },
        new[] { "Meals", "Meat and fish", "Berries and mushrooms", "Medicine" }, new[] { "Cartridges", "Arrows and bolts", "Other" },
        new[] { "Basics", "Plants", "Seeds", "Animal parts", "Salvage" }, new[] { "Documents", "Keycards", "Trophies", "Misc" },
    };

    public static bool IsOpen { get; private set; }
    public static bool Busy => IsOpen || _closing || Time.unscaledTime < _guardUntil;
    public static string Needle => _needle;
    public static bool Shift => Keyboard.current is { } k && k.shiftKey.isPressed;
    static bool Ctrl => Keyboard.current is { } k && k.ctrlKey.isPressed;

    static bool _closing, _dirty, _backText, _seeded;
    static bool _handoff;
    static float _guardUntil, _watchUntil, _backAt, _tipAt, _tipGone;
    static int _tab = -1;
    static string _query = "", _needle = "";
    static PlayerInventory _inv;
    static GameObject _root;
    static CanvasScaler _scaler;
    static CanvasGroup _fade, _tipFade;
    static RectTransform _canvas, _window, _view, _content, _tip, _searchClear;
    static ScrollRect _scroll;
    static Keyboard _kb;
    static TextMeshProUGUI _search, _tipText, _empty;
    static Func<string> _tipFn;
    static readonly List<Toggle> Toggles = new();
    static readonly Dictionary<IntPtr, Action> Hovered = new();
    static readonly List<Slot> Slots = new();
    static readonly List<Head> Heads = new();
    static readonly List<(ButtonControl Button, bool Typed)> Keys = new();
    static readonly Dictionary<int, string> Names = new(), Tags = new();
    static readonly HashSet<int> Known = new(), Fresh = new();
    static readonly List<char> Typed = new();
    static string _keyName = "I";

    class Slot
    {
        public RectTransform Rt, Fill;
        public RawImage Icon;
        public TextMeshProUGUI Count, Tag;
        public Image Bg, Rim, TagBg, Bar, FillImg, Pip;
        public int Id;
        public bool Over, Shown;
        public (int Id, int N, int Free, bool Eq, bool Fresh, bool Over, float X, float Top) Last;
    }

    class Toggle
    {
        public RectTransform Rt;
        public Image Bg, Rim;
        public RawImage Icon;
        public int N;
        public bool Over;
    }

    class Head
    {
        public RectTransform Rt, Line;
        public RawImage Icon;
        public Image LineImg;
    }

    public static string Title(int id)
    {
        if (Names.TryGetValue(id, out var n)) return n;
        var d = ItemDatabaseManager.ItemById(id);
        n = d?._uiData?.GetTitleLocalized();
        if (string.IsNullOrEmpty(n)) n = d?._name ?? id.ToString();
        var tag = Tag(id);
        return Names[id] = tag.Length > 0 ? $"{n}: {tag}" : n;
    }

    static string Tag(int id)
    {
        if (Tags.TryGetValue(id, out var t)) return t;
        var n = ItemDatabaseManager.ItemById(id)?._name ?? "";
        t = n.StartsWith("EmailPrintout") ? n[13..] : n.StartsWith("PersonalNote") ? "Personal" + n[12..] : n.StartsWith("HolovilleNotice") ? n[15..] : n.EndsWith("Printout") ? n[..^8] : "";
        t = Regex.Replace(t, "(?<=[a-z])(?=[A-Z0-9])|(?<=[A-Z])(?=[A-Z][a-z])", " ");
        var k = t.Length > 2 && t[^2] == ' ' && char.IsUpper(t[^1]) ? t.Length - 2 : t.Length;
        return Tags[id] = L(t[..k]) + t[k..];
    }

    public static void Warm(PlayerInventory inv)
    {
        if (!inv) return;
        _inv = inv;
        if (!_root) Build();
        Relang();
        Hook(inv);
    }

    public static bool Open(PlayerInventory inv)
    {
        _inv = inv;
        if (!_root) Build();
        Relang();
        Hook(inv);
        FindKeys();
        HookKeyboard();
        Typed.Clear();
        Mat.Reset();
        _scaler.matchWidthOrHeight = Screen.width * 9 > Screen.height * 16 ? 1 : 0;
        _query = "\u0001";
        SetQuery("");
        Refresh();
        MenuMode(true);
        _fade.alpha = 0;
        _window.localScale = new Vector3(0.97f, 0.97f, 1);
        _root.SetActive(true);
        _scroll.verticalNormalizedPosition = 1;
        IsOpen = true;
        Fx.Run(0.2f, t =>
        {
            var e = Fx.Out(t);
            _fade.alpha = e;
            var s = 0.97f + 0.03f * e;
            _window.localScale = new Vector3(s, s, 1);
        });
        GlobalEvents.OnUpdate.Unsubscribe(Tick);
        GlobalEvents.OnUpdate.Subscribe(Tick);
        return true;
    }

    public static void Close(bool handoff = false)
    {
        if (!IsOpen) return;
        IsOpen = false;
        _closing = true;
        _handoff = handoff;
        Unhover();
        Fx.Clear();
        Mat.Reset();
        Tip(null);
        foreach (var s in Slots) s.Over = false;
        foreach (var t in Toggles) t.Over = false;
        _fade.alpha = 1;
        _window.localScale = Vector3.one;
        _root.SetActive(false);
        if (!CloseKeyHeld()) Release();
    }

    public static void Reset()
    {
        IsOpen = false;
        _closing = false;
        if (_root)
        {
            Unhover();
            Fx.Clear();
            Mat.Reset();
            _root.SetActive(false);
        }
        GlobalEvents.OnUpdate.Unsubscribe(Tick);
        MenuMode(false);
    }

    static void Relang()
    {
        if (!Lang.Load()) return;
        Names.Clear();
        Tags.Clear();
        foreach (var s in Slots) s.Last = default;
    }

    static void Release()
    {
        _closing = false;
        MenuMode(false);
        _guardUntil = Time.unscaledTime + 0.4f;
        _watchUntil = _handoff ? 0 : Time.unscaledTime + 1.5f;
    }

    static void Unhover()
    {
        var all = Hovered.Values.ToArray();
        Hovered.Clear();
        foreach (var exit in all) exit();
    }

    static void Watch()
    {
        if (Time.unscaledTime > _watchUntil) { GlobalEvents.OnUpdate.Unsubscribe(Tick); return; }
        if (!GameInput.GetState(InputState.Locked) || GameInput.GetState(InputState.Menu) || GameInput.GetState(InputState.Inventory) || GameInput.GetState(InputState.Console)
            || Sons.Gui.PauseMenu.IsActive || !_inv || _inv.CurrentView != PlayerInventory.PlayerViews.World) return;
        GameInput.SetState(InputState.Locked, false);
        _watchUntil = 0;
        RLog.Msg("[QuickInventory] cleared a stuck input lock after closing");
    }

    static bool CloseKeyHeld()
    {
        var kb = Keyboard.current;
        return kb != null && kb.escapeKey.isPressed || Keys.Exists(k => Live(k.Button) && k.Button.isPressed);
    }

    static void Tick() => QuickInventory.Safe(() =>
    {
        if (_closing)
        {
            if (!CloseKeyHeld()) Release();
            return;
        }
        if (!IsOpen) { Watch(); return; }
        if (!_inv || _inv.CurrentView != PlayerInventory.PlayerViews.World) { Close(); return; }
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame || Keys.Exists(k => Live(k.Button) && k.Button.wasPressedThisFrame && (_query.Length == 0 || !k.Typed))) { Close(); return; }
        if (kb != null) Edit(kb);
        if (!IsOpen) return;
        if (_dirty) Refresh();
        Fx.Tick();
        Mat.Tick();
        if (_tip.gameObject.activeSelf)
        {
            _tipFade.alpha = Mathf.Clamp01((Time.unscaledTime - _tipAt) / 0.1f);
            PlaceTip();
        }
    });

    static void Edit(Keyboard kb)
    {
        var q = _query;
        foreach (var c in Typed) q = c == '\b' ? Cut(q) : q.Length < 30 ? q + char.ToLowerInvariant(c) : q;
        Typed.Clear();
        var back = kb.backspaceKey;
        if (_backText) { if (back.wasPressedThisFrame && kb.ctrlKey.isPressed) q = ""; }
        else if (back.wasPressedThisFrame) { _backAt = Time.unscaledTime + 0.45f; q = kb.ctrlKey.isPressed ? "" : Cut(q); }
        else if (back.isPressed && Time.unscaledTime > _backAt) { _backAt = Time.unscaledTime + 0.04f; q = Cut(q); }
        if (kb.deleteKey.wasPressedThisFrame)
        {
            if (q.Length > 0) q = "";
            else Mat.Clear();
        }
        if (q != _query) SetQuery(q);
        if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) Mat.Make(kb.shiftKey.isPressed);
    }

    static bool Live(ButtonControl b) => b.device is { added: true };

    static string Cut(string q) => q.Length > 0 ? q[..^1] : q;

    static void HookKeyboard()
    {
        var kb = Keyboard.current;
        if (kb == null || _kb != null && _kb.Pointer == kb.Pointer) return;
        _kb = kb;
        kb.add_onTextInput((Il2CppSystem.Action<char>)(c => QuickInventory.Safe(() => OnText(c))));
    }

    static void OnText(char c)
    {
        if (IsOpen && c == '\b') { _backText = true; Typed.Add(c); return; }
        if (!IsOpen || char.IsControl(c) || _query.Length == 0 && (c == ' ' || Keys.Exists(k => k.Typed && Live(k.Button) && k.Button.isPressed))) return;
        Typed.Add(c);
    }

    static void FindKeys()
    {
        Keys.Clear();
        foreach (var a in UnityEngine.InputSystem.InputSystem.ListEnabledActions())
        {
            if (a.name != "OpenInventory") continue;
            foreach (var c in a.controls)
                if (c.TryCast<ButtonControl>() is { } b)
                    Keys.Add((b, b.TryCast<KeyControl>() is { } kc && (kc.keyCode == Key.Space || kc.keyCode >= Key.Backquote && kc.keyCode <= Key.Digit0)));
        }
        if (Keys.Count > 0) _keyName = Keys[0].Button.displayName;
    }

    static void MenuMode(bool on)
    {
        var p = SUI.SUI.GetPanel(Id);
        if (p == null || !p.Root)
        {
            if (!on) return;
            SUI.SUI._panels.Remove(Id);
            var hold = new GameObject("QuickInventoryHold");
            hold.SetActive(false);
            p = SUI.SUI.RegisterNewPanel(Id, hold.transform, true, null);
            p.Root.SetActive(false);
            p.Root.transform.SetParent(SUI.SUI.SUIViewport.transform, false);
            Object.Destroy(hold);
        }
        SUI.SUI.TogglePanel(Id, on);
    }

    static PlayerInventory _hooked;

    static void Hook(PlayerInventory inv)
    {
        if (_hooked && _hooked.Pointer == inv.Pointer) return;
        _hooked = inv;
        var dirty = (UnityEngine.Events.UnityAction<Sons.Inventory.ItemInstance, int>)((_, _) => _dirty = true);
        inv.OnItemAddedEvent.AddListener(dirty);
        inv.OnItemRemovedEvent.AddListener(dirty);
        inv.OnItemEquippedEvent.AddListener(dirty);
        inv.OnItemUnequippedEvent.AddListener(dirty);
    }

    static void SetQuery(string q)
    {
        if (q == _query) return;
        _query = q;
        _needle = q.Trim();
        _search.text = q.Length > 0 ? $"<noparse>{q}</noparse><color=#cc9e5c>|</color>" : "<color=#ffffff38>|</color>";
        _searchClear.gameObject.SetActive(q.Length > 0);
        _scroll.verticalNormalizedPosition = 1;
        _dirty = true;
    }

    static void SetTab(int tab)
    {
        _tab = tab;
        _scroll.verticalNormalizedPosition = 1;
        Refresh();
    }

    public static bool Match(string name) => _needle.Length == 0 || name.ToLowerInvariant().Contains(_needle);

    static bool Starts(string name) => L(name).ToLowerInvariant().StartsWith(_needle);

    static bool In(int mask, int g) => (mask >> g & 1) != 0;

    public static void Refresh()
    {
        if (!_root || !_inv) return;
        _dirty = false;
        var items = new List<(int Id, ItemData D, int N, int G, int S, int M)>();
        var seen = new HashSet<int>();
        foreach (var kv in _inv._itemInstanceManager._itemsMap) Add(kv.Key);
        Worn.Clear();
        if (_inv._equipmentSlotsIds is { } eq)
            foreach (var id in eq)
            {
                Worn.Add(id);
                Add(id);
            }

        void Add(int id)
        {
            if (id <= 0 || !seen.Add(id)) return;
            var n = _inv.AmountOf(id, true, false);
            if (n <= 0 || !ItemDatabaseManager.TryFindItemById(id, out var d) || d == null) return;
            var (g, m) = Kind(id, d);
            items.Add((id, d, n, g, Sub(id, d, _tab >= 0 && In(m, _tab) ? _tab : g), m));
            if (Known.Add(id) && _seeded) Fresh.Add(id);
        }

        _seeded = true;
        items = items.Where(i => Match(Title(i.Id)) || _needle.Length >= 3 && Enumerable.Range(0, Groups.Length).Any(g => In(i.M, g) && (Starts(Groups[g]) || Starts(Subs[g][Sub(i.Id, i.D, g)])))).ToList();
        for (var t = 0; t < Toggles.Count; t++)
        {
            Toggles[t].N = items.Count(i => In(i.M, t));
            Paint(Toggles[t], t);
        }
        var shown = items.Where(i => _tab < 0 || In(i.M, _tab)).ToList();
        shown.Sort((a, b) => _tab < 0 && a.G != b.G ? a.G - b.G : a.S != b.S ? a.S - b.S : string.CompareOrdinal(Title(a.Id), Title(b.Id)));

        var y = Gap;
        int si = 0, hi = 0, block = 0;
        foreach (var grp in shown.GroupBy(i => _tab < 0 ? i.G : i.S))
        {
            var list = grp.ToList();
            if (_tab < 0 || block > 0)
            {
                var h = hi < Heads.Count ? Heads[hi] : NewHead();
                hi++;
                y += ShowHead(h, _tab < 0, grp.Key, y);
            }
            block++;
            for (var i = 0; i < list.Count; i++)
            {
                var s = si < Slots.Count ? Slots[si] : NewSlot();
                si++;
                ShowSlot(s, list[i].Id, list[i].N, Gap + i % Columns * (Cell + Gap), y + i / Columns * (Cell + Gap));
            }
            y += (list.Count + Columns - 1) / Columns * (Cell + Gap) + Gap;
        }
        for (var i = si; i < Slots.Count; i++)
        {
            var s = Slots[i];
            if (s.Shown) s.Rt.gameObject.SetActive(false);
            s.Shown = false;
            s.Last = default;
            s.Id = 0;
            s.Over = false;
        }
        for (var i = hi; i < Heads.Count; i++) Heads[i].Rt.gameObject.SetActive(false);
        _empty.gameObject.SetActive(si == 0);
        _empty.text = _needle.Length > 0 ? string.Format(L("Nothing matches \"{0}\""), $"<noparse>{_needle}</noparse>") : L("Nothing here");
        _content.sizeDelta = new Vector2(_content.sizeDelta.x, y + Gap);
        Mat.Refresh(_inv);
        if (_tipFn != null) SetTip();
    }

    static float ShowHead(Head h, bool big, int key, float y)
    {
        h.Rt.gameObject.SetActive(true);
        var height = big ? 42f : 14f;
        Place(h.Rt, new Vector2(0, 1), new Vector2(1, 1), new Vector2(Gap, -y - height), new Vector2(-Gap, -y));
        h.Icon.gameObject.SetActive(big);
        if (big) Icons.Set(h.Icon, GroupIcons[key]);
        Place(h.Line, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(big ? 48 : 3, -1), new Vector2(-3, 1));
        h.LineImg.color = big ? Skin.Line : new Color(1, 1, 1, 0.06f);
        return height;
    }

    static void ShowSlot(Slot s, int id, int n, float x, float top)
    {
        var free = n - Mat.Count(id);
        var state = (id, n, free, Worn.Contains(id), Fresh.Contains(id), s.Over, x, top);
        if (s.Shown && s.Last == state) return;
        if (!s.Shown) s.Rt.gameObject.SetActive(true);
        if (s.Last.X != x || s.Last.Top != top || !s.Shown) Place(s.Rt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(x, -top - Cell), new Vector2(x + Cell, -top));
        var same = s.Shown && s.Last.Id == id;
        s.Shown = true;
        s.Last = state;
        s.Id = id;
        if (!same) Icons.Set(s.Icon, id);
        s.Bg.color = s.Over ? Skin.SlotHover : Skin.Slot;
        s.Rim.color = state.Item4 ? new Color(Skin.Bone.r, Skin.Bone.g, Skin.Bone.b, 0.6f) : Skin.Rim;
        s.Icon.color = free > 0 ? Color.white : new Color(1, 1, 1, 0.26f);
        s.Count.text = free > 1 ? Short(free) : "";
        var max = _inv.GetMaxAmountOf(id);
        s.Bar.gameObject.SetActive(max > 1);
        if (max > 1)
        {
            s.Fill.anchorMax = new Vector2(Mathf.Clamp01((float)n / max), 1);
            s.FillImg.color = n >= max ? new Color(Skin.Felt.r, Skin.Felt.g, Skin.Felt.b, 0.95f) : new Color(Skin.Felt.r, Skin.Felt.g, Skin.Felt.b, 0.45f);
        }
        s.Pip.gameObject.SetActive(state.Item5);
        if (same) return;
        var tag = Tag(id);
        s.Tag.text = tag;
        s.TagBg.gameObject.SetActive(tag.Length > 0);
    }

    static string Short(int n) => n >= 1000000 ? $"{n / 1000000}M" : n >= 10000 ? $"{n / 1000}k" : n.ToString();

    static void Paint(Toggle t, int g)
    {
        var on = g == _tab;
        t.Bg.color = on ? new Color(0.3f, 0.24f, 0.16f, 0.97f) : t.Over ? Skin.SlotHover : Skin.Slot;
        t.Rim.color = on ? new Color(Skin.Felt.r, Skin.Felt.g, Skin.Felt.b, 0.85f) : Skin.Rim;
        t.Icon.color = on || t.N > 0 ? Color.white : new Color(1, 1, 1, 0.22f);
    }

    static Slot Visible(int id) => Slots.Find(s => s.Id == id && s.Rt.gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(_view, s.Rt.position, null));

    static int GroupOf(int id) => ItemDatabaseManager.ItemById(id) is { } d ? Group(d) : 6;

    public static Vector3 SlotPos(int id) => Visible(id)?.Rt.position ?? Toggles[GroupOf(id)].Rt.position;

    public static void Pop(int id)
    {
        if (Visible(id) is { } s) Fx.Scale(s.Rt, s.Over ? 1.07f : 1, 1.2f);
        else if (Toggles[GroupOf(id)] is var t) Fx.Scale(t.Rt, t.Over ? 1.08f : 1, 1.2f);
    }

    static bool Equipped(int id) => Actions.Equipped(_inv, id);

    static readonly Dictionary<string, int> Fixed = new() { ["RepairTool"] = 1, ["Shovel"] = 1, ["Pickaxe"] = 1, ["Torch"] = 1, ["RopeGun"] = 1, ["ImprovisedRod"] = 1, ["CannedFood"] = 3 };
    static readonly HashSet<string> Dual = new() { "TacticalChainsaw", "Machete2", "Shovel", "StoneHoe", "SteelHoe" };

    static readonly Dictionary<int, (int G, int M)> Kinds = new();
    static readonly Dictionary<(int, int), int> Sections = new();
    static readonly HashSet<int> Worn = new();

    static (int G, int M) Kind(int id, ItemData d)
    {
        if (Kinds.TryGetValue(id, out var k)) return k;
        var g = Group(d);
        return Kinds[id] = (g, Mask(d, g));
    }

    static int Sub(int id, ItemData d, int g) => Sections.TryGetValue((id, g), out var s) ? s : Sections[(id, g)] = Sub(d, g);

    static int Mask(ItemData d, int g) => 1 << g | (Dual.Contains(d._name ?? "") || d._type.HasFlag(Types.Axe) ? 3 : 0);

    static int Group(ItemData d)
    {
        var t = d._type;
        var name = d._name ?? "";
        if (Fixed.TryGetValue(name, out var g)) return g;
        var hand = d._equipmentSlot is EquipmentSlot.RightHand or EquipmentSlot.LeftHand;
        if (t.HasFlag(Types.Weapon) && t.HasFlag(Types.CraftingMaterial) && t.HasFlag(Types.Droppable) && !t.HasFlag(Types.UniqueItem) && d._weaponType == ItemData.WeaponType.Melee && !t.HasFlag(Types.RangedWeapon)) return 5;
        if (d._guiType is ItemData.GuiType.Weapon or ItemData.GuiType.ThrownWeapon or ItemData.GuiType.WeaponMod || t.HasFlag(Types.Extension) || t.HasFlag(Types.Equippable) && (t.HasFlag(Types.Weapon) || t.HasFlag(Types.RangedWeapon))) return 0;
        if (t.HasFlag(Types.Ammo) || d._guiType == ItemData.GuiType.Ammo || name.Contains("AmmoBox")) return 4;
        if (t.HasFlag(Types.Clothing) || t.HasFlag(Types.Armor) || !hand || name.EndsWith("Mask")) return 2;
        if (t.HasFlag(Types.Edible)) return 3;
        if (name.EndsWith("Head") || t.HasFlag(Types.Equippable) && !t.HasFlag(Types.Droppable) && !t.HasFlag(Types.Craftable) && !t.HasFlag(Types.CraftingMaterial)) return 6;
        if (t.HasFlag(Types.Equippable) && (d._equipmentSlot == EquipmentSlot.LeftHand || !t.HasFlag(Types.CraftingMaterial))) return 1;
        return 5;
    }

    static readonly HashSet<string> Devices = new() { "GPSLocator", "GPSTracker", "Radio", "WalkieTalkie", "LightBulb", "GolfCartBattery", "Binoculars" },
        Meat = new() { "Meat", "Fish", "Oyster", "TurtleEgg" },
        Basics = new() { "Stick", "Rock", "Leaf", "Rope", "Cloth", "DuctTape", "Wire" },
        Animal = new() { "DeerHide", "Bone", "Feather", "Skull", "TurtleShell", "CreepySkin", "LootPouch" };

    static int Sub(ItemData d, int g)
    {
        var t = d._type;
        var name = d._name ?? "";
        return g switch
        {
            0 => t.HasFlag(Types.Extension) || d._guiType == ItemData.GuiType.WeaponMod ? 3
                : d._guiType == ItemData.GuiType.ThrownWeapon || t.HasFlag(Types.RangedWeapon) && (d._compatibleAmmo == null || d._compatibleAmmo.Count == 0) ? 2
                : t.HasFlag(Types.RangedWeapon) ? 1 : 0,
            1 => Devices.Contains(name) ? 1 : 0,
            2 => t.HasFlag(Types.Armor) || name.Contains("Armour") ? 1 : t.HasFlag(Types.Clothing) && name != "Backpack" ? 0 : 2,
            3 => name.Contains("Mix") || name == "Pills" ? 3 : Meat.Contains(name) || name.StartsWith("FoodCube") ? 1 : name.EndsWith("berries") || name.EndsWith("Berries") || name.EndsWith("Mushroom") ? 2 : 0,
            4 => name.Contains("Arrow") || name.Contains("Bolt") || name.Contains("BowAmmo") ? 1 : name.Contains("Ammo") ? 0 : 2,
            5 => name.EndsWith("Seed") ? 2 : Basics.Contains(name) ? 0 : Animal.Contains(name) ? 3 : t.HasFlag(Types.Edible) && t.HasFlag(Types.CraftingMaterial) ? 1 : 4,
            _ => name.StartsWith("KeyCard") ? 1 : name.EndsWith("Head") ? 2 : name == "GrabBag" ? 3 : 0,
        };
    }

    static string Describe(ItemData d)
    {
        var s = d?._uiData?.GetDescription();
        return string.IsNullOrWhiteSpace(s) || s.StartsWith("ITEM_") ? "" : s.Trim();
    }

    static string Act(string key, string what) => $"<color=#cc9e5c>{key}</color>  {what}";

    static string ItemTip(int id)
    {
        if (id == 0 || ItemDatabaseManager.ItemById(id) is not { } d) return null;
        var n = _inv.AmountOf(id, true, false);
        if (n <= 0) return null;
        var desc = Describe(d);
        var acts = new List<string>();
        if (Actions.LeftLabel(d) is { } l) acts.Add(Act(L("Left click"), l));
        if (Craft.Uses(id)) acts.Add(Act(L("Right click / drag"), L("Put on the mat")));
        else if (Actions.RightLabel(_inv, d) is { } r) acts.Add(Act(L("Right click"), r));
        if (Actions.CanDrop(_inv, d)) acts.Add(Act(L("Middle click"), L("Drop")));
        var g = Kind(id, d).G;
        return $"<size=24><b>{Title(id)}</b></size>\n<color=#9a9a9a>{L(Groups[g])} · {L(Subs[g][Sub(id, d, g)])}    {n}/{_inv.GetMaxAmountOf(id)}{(Equipped(id) ? $"    {L("Equipped")}" : "")}</color>"
               + (desc.Length > 0 ? $"\n\n{desc}" : "")
               + (acts.Count > 0 ? "\n\n" + string.Join("\n", acts) : "");
    }

    static string Need(int need, int have) => have >= need ? $"<color=#cc9e5c>×{need}</color>" : $"<color=#e07060>×{need}  ({have})</color>";

    public static string PileTip(int id, bool ghost)
    {
        if (id == 0) return null;
        var need = Mat.Shown?.Need(id) ?? 0;
        var have = _inv.AmountOf(id, true, false);
        var n = Mat.Count(id);
        var count = ghost ? Need(need, have) : $"<color=#9a9a9a>{n}{(need > 0 ? $" / {need}" : "")}</color>";
        var acts = ghost ? Act(L("Click"), L("Put on the mat"))
            : $"{Act(L("Click"), L("Take one back"))}\n{Act(L("Right click"), L("Take all back"))}\n{Act(L("Wheel"), L("One more / one less"))}";
        return $"<size=24><b>{Title(id)}</b></size>\n{count}\n\n{acts}";
    }

    public static string RecipeTip(Recipe r, bool plate)
    {
        var desc = Describe(ItemDatabaseManager.ItemById(r.Result));
        var parts = string.Join("\n", r.Parts.Select(p =>
        {
            var have = _inv.AmountOf(p.Id, true, false);
            return $"{Need(p.Need, have)}  {Title(p.Id)}{(p.Kept ? $" <color=#8a8a8a>({L("kept")})</color>" : "")}";
        }));
        var acts = plate ? $"{Act(L("Click"), L("Craft"))}\n{Act(L("Shift + click"), L("Craft all"))}" : $"{Act(L("Click"), L("Lay it out on the mat"))}\n{Act(L("Shift + click"), L("Craft now"))}";
        return $"<size=24><b>{r.Name}</b></size>" + (r.Kind.Length > 0 ? $"\n<color=#9a9a9a>{r.Kind}</color>" : "") + (desc.Length > 0 ? $"\n\n{desc}" : "") + "\n\n" + parts
               + (r.Full ? $"\n\n<color=#e07060>{L("You can't carry more")}</color>" : "") + "\n\n" + acts;
    }

    public static void Tip(Func<string> f)
    {
        if (!_tip || f != null && Mat.Dragging) return;
        var now = Time.unscaledTime;
        var was = _tip.gameObject.activeSelf && _tipFade.alpha > 0.5f;
        if (was) _tipGone = now;
        _tipFn = f;
        if (!SetTip()) return;
        _tipAt = was || now - _tipGone < 0.2f ? now - 1 : now + 0.35f;
        _tipFade.alpha = 0;
        PlaceTip();
    }

    static bool SetTip()
    {
        var text = _tipFn?.Invoke();
        var on = !string.IsNullOrEmpty(text);
        _tip.gameObject.SetActive(on);
        if (!on)
        {
            _tipFn = null;
            return false;
        }
        if (_tipText.text == text) return true;
        _tipText.text = text;
        var size = _tipText.GetPreferredValues(text, TipWidth - 28, 0);
        _tip.sizeDelta = new Vector2(Mathf.Min(TipWidth, size.x + 28), size.y + 24);
        return true;
    }

    static void PlaceTip()
    {
        if (Mouse.current == null) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvas, Mouse.current.position.ReadValue(), null, out var p);
        var half = _canvas.rect.size / 2;
        var s = _tip.sizeDelta;
        var x = p.x + 22 + s.x > half.x ? p.x - 14 - s.x : p.x + 22;
        var y = Mathf.Clamp(p.y - 10, -half.y + s.y, half.y);
        _tip.anchoredPosition = new Vector2(x, y);
    }

    static void Build()
    {
        _root = new GameObject("QuickInventory");
        _root.SetActive(false);
        Object.DontDestroyOnLoad(_root);
        var canvas = _root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        _scaler = _root.AddComponent<CanvasScaler>();
        _scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        _scaler.referenceResolution = new Vector2(1920, 1080);
        _root.AddComponent<GraphicRaycaster>();
        _fade = _root.AddComponent<CanvasGroup>();
        _canvas = _root.GetComponent<RectTransform>();
        Skin.Make();

        _window = Rect("Window", _root.transform);
        _window.sizeDelta = new Vector2(Width, Height);
        var shadow = Rect("Shadow", _window);
        Place(shadow, Vector2.zero, Vector2.one, new Vector2(-46, -56), new Vector2(46, 36));
        Skin.Box(shadow.gameObject, new Color(0, 0, 0, 0.8f), Skin.Soft).raycastTarget = false;
        var panel = Rect("Panel", _window);
        Place(panel, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Skin.Box(panel.gameObject, Skin.Panel);
        Place(Skin.Overlay(panel, Skin.Glow, new Color(1, 0.75f, 0.45f, 0.06f)).rectTransform, new Vector2(0.05f, 0.7f), new Vector2(0.65f, 1.2f), Vector2.zero, Vector2.zero);
        Skin.Frame(panel, new Color(Skin.Felt.r, Skin.Felt.g, Skin.Felt.b, 0.3f));

        for (var g = 0; g < Groups.Length; g++)
        {
            var group = g;
            var t = new Toggle { Rt = Rect("Filter", panel) };
            var x = Pad + g * (Bar + 6);
            Place(t.Rt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(x, -Pad - Bar), new Vector2(x + Bar, -Pad));
            t.Bg = Skin.Box(t.Rt.gameObject, Skin.Slot);
            var icon = Rect("Icon", t.Rt);
            Place(icon, Vector2.zero, Vector2.one, new Vector2(7, 7), new Vector2(-7, -7));
            t.Icon = icon.gameObject.AddComponent<RawImage>();
            t.Icon.raycastTarget = false;
            Icons.Set(t.Icon, GroupIcons[g]);
            t.Rim = Skin.Frame(t.Rt, Skin.Rim);
            Events(t.Rt.gameObject, () =>
            {
                t.Over = true;
                Fx.Scale(t.Rt, 1.08f);
                Paint(t, group);
                Tip(() => $"<b>{L(Groups[group])}</b>  <color=#9a9a9a>{t.N}</color>");
            }, () =>
            {
                t.Over = false;
                Fx.Scale(t.Rt, 1);
                Paint(t, group);
                Tip(null);
            }, e =>
            {
                if (e.button != PointerEventData.InputButton.Left) return;
                Fx.Scale(t.Rt, 1.08f, 0.92f);
                Fx.Sound("event:/ui/menu/select_mini");
                SetTab(_tab == group ? -1 : group);
            }, null);
            Toggles.Add(t);
        }

        var sx = Pad + Groups.Length * (Bar + 6) + 6;
        var box = Rect("Search", panel);
        Place(box, new Vector2(0, 1), new Vector2(0, 1), new Vector2(sx, -Pad - Bar), new Vector2(Pad + GridW - Bar - 10, -Pad));
        Skin.Box(box.gameObject, new Color(0.02f, 0.02f, 0.02f, 0.55f));
        Skin.Frame(box, Skin.Rim);
        var lens = Rect("Lens", box);
        Place(lens, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(14, -14), new Vector2(42, 14));
        var li = lens.gameObject.AddComponent<RawImage>();
        li.texture = Skin.Lens;
        li.color = new Color(1, 1, 1, 0.5f);
        li.raycastTarget = false;
        _search = Text("Text", box, 22, TextAlignmentOptions.MidlineLeft);
        Place(_search.rectTransform, Vector2.zero, Vector2.one, new Vector2(52, 0), new Vector2(-50, 0));
        _search.overflowMode = TextOverflowModes.Ellipsis;
        _search.raycastTarget = false;
        _search.color = Skin.Bone;
        _searchClear = Rect("Clear", box);
        Place(_searchClear, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-44, -16), new Vector2(-12, 16));
        var sc = Skin.Box(_searchClear.gameObject, new Color(1, 1, 1, 0.06f));
        Skin.Overlay(_searchClear, Skin.Cross, new Color(1, 1, 1, 0.6f));
        Events(_searchClear.gameObject, () => sc.color = new Color(1, 1, 1, 0.14f), () => sc.color = new Color(1, 1, 1, 0.06f), _ => SetQuery(""), null);
        Events(box.gameObject, () => Tip(() => $"<color=#d8d2c4>{L("Type to search")}</color>\n<color=#9a9a9a>{L("Backspace / Del: edit search")}\n{_keyName} / {L("Esc: close")}</color>"), () => Tip(null), null, null);

        var mat = Rect("Backpack", panel);
        Place(mat, new Vector2(0, 1), new Vector2(0, 1), new Vector2(Pad + GridW - Bar, -Pad - Bar), new Vector2(Pad + GridW, -Pad));
        var mb = Skin.Box(mat.gameObject, Skin.Slot);
        var mi = Rect("Icon", mat);
        Place(mi, Vector2.zero, Vector2.one, new Vector2(6, 6), new Vector2(-6, -6));
        var mIcon = mi.gameObject.AddComponent<RawImage>();
        mIcon.raycastTarget = false;
        Icons.Set(mIcon, 402);
        Skin.Frame(mat, Skin.Rim);
        Events(mat.gameObject, () =>
        {
            Fx.Scale(mat, 1.08f);
            mb.color = Skin.SlotHover;
            Tip(() => $"<color=#d8d2c4>{L("3D mat")}</color>");
        }, () =>
        {
            Fx.Scale(mat, 1);
            mb.color = Skin.Slot;
            Tip(null);
        }, e =>
        {
            if (e.button != PointerEventData.InputButton.Left) return;
            Close(true);
            _inv.Open();
        }, null);

        _view = Rect("View", panel);
        Place(_view, new Vector2(0, 1), new Vector2(0, 1), new Vector2(Pad, -Height + Pad), new Vector2(Pad + GridW, -Pad - Bar - 14));
        Skin.Box(_view.gameObject, new Color(0, 0, 0, 0.22f));
        _view.gameObject.AddComponent<RectMask2D>();
        _content = Rect("Content", _view);
        Place(_content, new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, Vector2.zero);
        _content.pivot = new Vector2(0.5f, 1);
        _scroll = _view.gameObject.AddComponent<ScrollRect>();
        _scroll.content = _content;
        _scroll.horizontal = false;
        _scroll.movementType = ScrollRect.MovementType.Clamped;
        _scroll.scrollSensitivity = 45;

        _empty = Text("Empty", _view, 24, TextAlignmentOptions.Center);
        Place(_empty.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        _empty.color = new Color(0.6f, 0.58f, 0.54f);
        _empty.raycastTarget = false;

        Mat.Build(panel, Pad + GridW + 20, Pad, Width - Pad * 2 - GridW - 20, Height - Pad * 2);

        var layer = Rect("Fx", _root.transform);
        Place(layer, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        layer.gameObject.AddComponent<Canvas>();
        Fx.Init(layer);

        _tip = Rect("Tooltip", _root.transform);
        _tip.pivot = new Vector2(0, 1);
        _tip.gameObject.AddComponent<Canvas>();
        Skin.Box(_tip.gameObject, new Color(0.05f, 0.045f, 0.04f, 1));
        Skin.Frame(_tip, new Color(Skin.Felt.r, Skin.Felt.g, Skin.Felt.b, 0.45f));
        _tipFade = _tip.gameObject.AddComponent<CanvasGroup>();
        _tipFade.blocksRaycasts = false;
        _tipText = Text("Text", _tip, 19, TextAlignmentOptions.TopLeft);
        Place(_tipText.rectTransform, Vector2.zero, Vector2.one, new Vector2(14, 12), new Vector2(-14, -12));
        _tipText.enableWordWrapping = true;
        _tipText.color = new Color(0.9f, 0.87f, 0.8f);
        _tip.gameObject.SetActive(false);

        MenuMode(false);
        RLog.Msg("[QuickInventory] built");
    }

    static Head NewHead()
    {
        var h = new Head { Rt = Rect("Head", _content) };
        var icon = Rect("Icon", h.Rt);
        Place(icon, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, -19), new Vector2(38, 19));
        h.Icon = icon.gameObject.AddComponent<RawImage>();
        h.Icon.raycastTarget = false;
        h.Line = Rect("Line", h.Rt);
        h.LineImg = h.Line.gameObject.AddComponent<Image>();
        h.LineImg.raycastTarget = false;
        Heads.Add(h);
        return h;
    }

    static Slot NewSlot()
    {
        var s = new Slot { Rt = Rect("Slot", _content) };
        s.Bg = Skin.Box(s.Rt.gameObject, Skin.Slot);
        Skin.Overlay(s.Rt, Skin.Glow, new Color(1, 0.85f, 0.6f, 0.08f));
        var icon = Rect("Icon", s.Rt);
        Place(icon, Vector2.zero, Vector2.one, new Vector2(7, 7), new Vector2(-7, -7));
        s.Icon = icon.gameObject.AddComponent<RawImage>();
        s.Icon.raycastTarget = false;
        Place(Skin.Overlay(s.Rt, Skin.Fade, new Color(0, 0, 0, 0.55f)).rectTransform, Vector2.zero, new Vector2(1, 0.4f), new Vector2(3, 3), new Vector2(-3, 0));
        s.Rim = Skin.Frame(s.Rt, Skin.Rim);
        var bar = Rect("Bar", s.Rt);
        Place(bar, Vector2.zero, new Vector2(1, 0), new Vector2(10, 5), new Vector2(-10, 8));
        s.Bar = bar.gameObject.AddComponent<Image>();
        s.Bar.color = new Color(1, 1, 1, 0.07f);
        s.Bar.raycastTarget = false;
        s.Fill = Rect("Fill", bar);
        Place(s.Fill, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        s.FillImg = s.Fill.gameObject.AddComponent<Image>();
        s.FillImg.raycastTarget = false;
        var pip = Rect("Pip", s.Rt);
        Place(pip, Vector2.one, Vector2.one, new Vector2(-18, -18), new Vector2(-7, -7));
        s.Pip = pip.gameObject.AddComponent<Image>();
        s.Pip.sprite = Skin.Round;
        s.Pip.color = Skin.Felt;
        s.Pip.raycastTarget = false;
        var band = Rect("TagBg", s.Rt);
        Place(band, new Vector2(0, 0.66f), Vector2.one, new Vector2(4, 0), new Vector2(-4, -4));
        s.TagBg = Skin.Box(band.gameObject, new Color(0.06f, 0.05f, 0.04f, 0.82f));
        s.TagBg.raycastTarget = false;
        s.Tag = Text("Tag", band, 13, TextAlignmentOptions.Center);
        Place(s.Tag.rectTransform, Vector2.zero, Vector2.one, new Vector2(3, 0), new Vector2(-3, 0));
        s.Tag.enableAutoSizing = true;
        s.Tag.fontSizeMin = 9;
        s.Tag.overflowMode = TextOverflowModes.Ellipsis;
        s.Tag.fontSizeMax = 13;
        s.Tag.color = Skin.Bone;
        s.Tag.raycastTarget = false;
        s.Count = Text("Count", s.Rt, 18, TextAlignmentOptions.BottomRight);
        Place(s.Count.rectTransform, Vector2.zero, Vector2.one, new Vector2(4, 8), new Vector2(-8, -2));
        s.Count.fontStyle = FontStyles.Bold;
        s.Count.color = Skin.Bone;
        s.Count.raycastTarget = false;
        Events(s.Rt.gameObject, () =>
        {
            s.Over = true;
            s.Bg.color = Skin.SlotHover;
            Fx.Scale(s.Rt, 1.07f);
            if (Fresh.Remove(s.Id)) s.Pip.gameObject.SetActive(false);
            Mat.Hint(s.Id);
            Tip(() => ItemTip(s.Id));
        }, () =>
        {
            s.Over = false;
            s.Bg.color = Skin.Slot;
            Fx.Scale(s.Rt, 1);
            Mat.Hint(0);
            Tip(null);
        }, e =>
        {
            var id = s.Id;
            if (id == 0) return;
            if (e.button == PointerEventData.InputButton.Left) Actions.Left(_inv, id);
            else if (e.button == PointerEventData.InputButton.Right)
            {
                if (Craft.Uses(id))
                {
                    Mat.Add(id, Ctrl ? 9999 : Shift ? Mat.Want(id) : 1, s.Rt.position);
                    return;
                }
                Actions.Right(_inv, id);
            }
            else Actions.Drop(_inv, id);
            _dirty = true;
        }, e => _scroll.OnScroll(e));
        Drags(s.Rt.gameObject, () => Mat.BeginDrag(s.Id, false));
        Slots.Add(s);
        return s;
    }

    public static void Events(GameObject go, Action enter, Action exit, Action<PointerEventData> click, Action<PointerEventData> scroll)
    {
        var t = go.AddComponent<EventTrigger>();
        if (enter != null) On(t, EventTriggerType.PointerEnter, _ =>
        {
            enter();
            if (exit != null) Hovered[go.Pointer] = exit;
        });
        if (exit != null) On(t, EventTriggerType.PointerExit, _ =>
        {
            Hovered.Remove(go.Pointer);
            exit();
        });
        if (scroll != null) On(t, EventTriggerType.Scroll, e => scroll(e.Cast<PointerEventData>()));
        if (click != null)
            On(t, EventTriggerType.PointerClick, e =>
            {
                var p = e.Cast<PointerEventData>();
                if (!p.dragging) click(p);
            });
    }

    public static void Drags(GameObject go, Action begin)
    {
        var t = go.GetComponent<EventTrigger>();
        if (!t) t = go.AddComponent<EventTrigger>();
        On(t, EventTriggerType.BeginDrag, e =>
        {
            if (e.Cast<PointerEventData>().button == PointerEventData.InputButton.Left) begin();
        });
    }

    static void On(EventTrigger t, EventTriggerType type, Action<BaseEventData> a)
    {
        var entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener((UnityEngine.Events.UnityAction<BaseEventData>)(e => QuickInventory.Safe(() => a(e))));
        t.triggers.Add(entry);
    }

    public static RectTransform Rect(string name, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go.AddComponent<RectTransform>();
    }

    public static void Place(RectTransform rt, Vector2 min, Vector2 max, Vector2 offMin, Vector2 offMax)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = offMin;
        rt.offsetMax = offMax;
    }

    static TMP_FontAsset _font;
    static TMP_FontAsset Font => _font ??= GameResources.GetFont("RobotoCondensed-Regular SDF") ?? GameResources.GetFont("Roboto-Regular SDF") ?? TMP_Settings.defaultFontAsset;

    public static TextMeshProUGUI Text(string name, Transform parent, float size, TextAlignmentOptions align)
    {
        var t = Rect(name, parent).gameObject.AddComponent<TextMeshProUGUI>();
        t.font = Font;
        t.fontSize = size;
        t.alignment = align;
        t.color = Color.white;
        t.enableWordWrapping = false;
        t.richText = true;
        return t;
    }
}

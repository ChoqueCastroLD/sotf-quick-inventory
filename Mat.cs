using TheForest.Items.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static QuickInventory.Lang;

namespace QuickInventory;

public static class Mat
{
    const int Cap = 12, Cols = 4, BookCols = 8;
    const float Step = 112, PileSize = 92, ClothH = 400, PlateSize = 124, Card = 62, CardGap = 8;
    static readonly Dictionary<int, int> On = new();
    static readonly List<int> Order = new();
    static readonly List<Pile> Piles = new();
    static readonly List<Tile> Tiles = new();
    static Recipe _pin, _shown;
    static bool _ready, _fromMat, _over;
    static int _drag, _hint;
    static float _flash, _glow;
    static PlayerInventory _inv;
    static RectTransform _cloth, _piles, _plate, _plateInner, _content, _clear;
    static RawImage _result, _cog, _mark, _clothGlow, _plateGlow, _dragImg;
    static TextMeshProUGUI _count;
    static ScrollRect _scroll;

    class Pile
    {
        public RectTransform Rt, Inner;
        public RawImage Icon;
        public TextMeshProUGUI Count;
        public Image Bg, Rim;
        public Vector2 Home;
        public int Id;
        public bool Ghost, Used;
    }

    class Tile
    {
        public RectTransform Rt;
        public RawImage Icon;
        public Image Bg, Rim;
        public Recipe Rec;
    }

    public static int Count(int id) => On.TryGetValue(id, out var n) ? n : 0;
    public static bool Dragging => _drag != 0;
    public static Recipe Shown => _shown;
    public static bool Ready => _ready;

    static int Free(int id) => _inv.AmountOf(id, true, false) - Count(id);
    static bool Fits(Recipe r) => Order.TrueForAll(id => r.Has(id) && On[id] <= r.Need(id));
    static bool Complete(Recipe r) => r.Parts.TrueForAll(p => Count(p.Id) >= p.Need);
    static int Left(Recipe r) => r.Parts.Sum(p => Mathf.Max(0, p.Need - Count(p.Id)));

    public static void Refresh(PlayerInventory inv)
    {
        _inv = inv;
        var recipes = Craft.Recipes(inv);
        foreach (var id in Order.ToArray())
        {
            var max = inv.AmountOf(id, true, false);
            if (max <= 0) Drop(id);
            else if (On[id] > max) On[id] = max;
        }
        if (_pin != null && !Fits(_pin)) _pin = null;
        _shown = _pin ?? (Order.Count == 0 ? null : recipes.Where(Fits).OrderByDescending(Complete).ThenBy(Left).ThenBy(r => r.Parts.Count).ThenBy(r => r.Name, StringComparer.Ordinal).FirstOrDefault());
        var ready = _shown != null && Complete(_shown) && !_shown.Full;
        ShowPiles(inv);
        ShowResult(ready);
        ShowBook(recipes);
        _clear.gameObject.SetActive(Order.Count > 0 || _pin != null);
    }

    static void ShowPiles(PlayerInventory inv)
    {
        var list = Order.Select(id => (Id: id, Ghost: false)).ToList();
        if (_shown != null)
            foreach (var p in _shown.Parts)
                if (!On.ContainsKey(p.Id) && list.Count < Cap)
                    list.Add((p.Id, true));
        foreach (var p in Piles) p.Used = false;
        var piles = new Pile[list.Count];
        for (var i = 0; i < list.Count; i++) piles[i] = Piles.Find(p => !p.Used && p.Rt.gameObject.activeSelf && p.Id == list[i].Id) is { } same ? Use(same) : null;
        var rows = (list.Count + Cols - 1) / Cols;
        for (var i = 0; i < list.Count; i++)
        {
            var (id, ghost) = list[i];
            var fresh = piles[i] == null;
            var pile = piles[i] ?? Use(Piles.Find(p => !p.Used && !p.Rt.gameObject.activeSelf) ?? Piles.Find(p => !p.Used) ?? NewPile());
            var row = i / Cols;
            var inRow = Mathf.Min(Cols, list.Count - row * Cols);
            var j = Jitter(id);
            pile.Home = new Vector2((i % Cols - (inRow - 1) / 2f) * Step + j.x, ((rows - 1) / 2f - row) * Step + j.y);
            pile.Id = id;
            pile.Rt.gameObject.SetActive(true);
            Fx.Move(pile.Rt, pile.Home, fresh);
            if (fresh) pile.Inner.localScale = Vector3.one;
            pile.Inner.localRotation = Quaternion.Euler(0, 0, j.z);
            Icons.Set(pile.Icon, id);
            var need = _shown?.Need(id) ?? 0;
            var n = Count(id);
            var free = inv.AmountOf(id, true, false) - n;
            if (ghost != pile.Ghost || fresh)
            {
                pile.Ghost = ghost;
                pile.Bg.color = ghost ? new Color(0, 0, 0, 0.18f) : new Color(0, 0, 0, 0.34f);
                pile.Rim.sprite = ghost ? Skin.Stitch : Skin.RimSprite;
                pile.Rim.type = ghost ? Image.Type.Tiled : Image.Type.Sliced;
            }
            pile.Rim.color = ghost ? (free >= need ? new Color(1, 1, 1, 0.45f) : new Color(1, 0.45f, 0.35f, 0.7f)) : Skin.Rim;
            pile.Icon.color = ghost ? new Color(1, 1, 1, 0.5f) : _drag == id && _fromMat ? new Color(1, 1, 1, 0.35f) : Color.white;
            pile.Count.text = ghost ? need.ToString() : need > n ? $"{n}<color=#ffffff60>/{need}</color>" : n > 1 ? n.ToString() : "";
            pile.Count.color = ghost && free < need || !ghost && need > n && free < need - n ? Skin.Blood : Skin.Bone;
        }
        foreach (var p in Piles)
            if (!p.Used)
            {
                p.Rt.gameObject.SetActive(false);
                p.Id = 0;
            }
    }

    static Pile Use(Pile p)
    {
        p.Used = true;
        return p;
    }

    static Vector3 Jitter(int id)
    {
        var h = (uint)id * 2654435761u;
        return new Vector3((h >> 8 & 15) - 7.5f, (h >> 12 & 15) - 7.5f, ((h >> 16 & 15) - 7.5f) * 0.9f);
    }

    static void ShowResult(bool ready)
    {
        _result.enabled = _shown != null;
        _mark.enabled = _shown == null;
        _count.text = _shown is { Count: > 1 } ? $"×{_shown.Count}" : "";
        if (_shown != null)
        {
            Icons.Set(_result, _shown.Result);
            _result.color = ready ? Color.white : _shown.Full && Complete(_shown) ? new Color(1, 0.45f, 0.38f, 0.85f) : new Color(1, 1, 1, 0.26f);
        }
        _cog.gameObject.SetActive(ready);
        if (ready && !_ready)
        {
            Fx.Scale(_cog.rectTransform, 1, 0.2f);
            Fx.Scale(_plateInner, 1, 1.12f);
            Fx.Sound("event:/ui/ingame/ui_cog_spin");
        }
        _ready = ready;
    }

    static void ShowBook(List<Recipe> recipes)
    {
        var list = recipes.Where(r => (Order.Count == 0 || Fits(r)) && (Grid.Needle.Length == 0 || Grid.Match(r.Name) || r.Parts.Exists(p => Grid.Match(Grid.Title(p.Id)))))
            .OrderBy(r => r.Ready ? 0 : 1).ThenBy(r => r.Missing).ThenBy(r => r.Name, StringComparer.Ordinal).ToList();
        for (var i = 0; i < list.Count; i++)
        {
            var t = i < Tiles.Count ? Tiles[i] : NewTile();
            var r = list[i];
            t.Rec = r;
            t.Rt.gameObject.SetActive(true);
            var x = CardGap + i % BookCols * (Card + CardGap);
            var y = CardGap + i / BookCols * (Card + CardGap);
            Grid.Place(t.Rt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(x, -y - Card), new Vector2(x + Card, -y));
            Icons.Set(t.Icon, r.Icon);
            t.Icon.color = r.Ready ? Color.white : r.Missing == 0 ? new Color(1, 0.45f, 0.38f, 0.8f) : new Color(1, 1, 1, 0.28f);
            t.Bg.color = r.Ready ? new Color(0.27f, 0.22f, 0.15f, 0.95f) : new Color(0.1f, 0.095f, 0.085f, 0.9f);
            Tint(t);
        }
        for (var i = list.Count; i < Tiles.Count; i++)
        {
            Tiles[i].Rt.gameObject.SetActive(false);
            Tiles[i].Rec = null;
        }
        _content.sizeDelta = new Vector2(_content.sizeDelta.x, CardGap + (list.Count + BookCols - 1) / BookCols * (Card + CardGap));
    }

    static void Tint(Tile t) => t.Rim.color = t.Rec == _shown && _shown != null ? new Color(Skin.Felt.r, Skin.Felt.g, Skin.Felt.b, 0.9f)
        : _hint != 0 && t.Rec != null && t.Rec.Has(_hint) ? new Color(1, 1, 1, 0.55f) : Skin.Rim;

    public static void Hint(int id)
    {
        if (_hint == id) return;
        _hint = id;
        foreach (var t in Tiles) if (t.Rt.gameObject.activeSelf) Tint(t);
    }

    public static int Want(int id)
    {
        var r = _shown != null && _shown.Has(id) ? _shown : Craft.Recipes(_inv).Where(x => x.Has(id) && Order.TrueForAll(x.Has)).OrderBy(x => x.Missing).ThenBy(x => x.Parts.Count).FirstOrDefault();
        return r == null ? 1 : Mathf.Max(1, r.Need(id) - Count(id));
    }

    public static bool Add(int id, int n, Vector3 from)
    {
        if (!Craft.Uses(id) || n <= 0) return false;
        n = Mathf.Min(n, Free(id));
        if (n <= 0 || !On.ContainsKey(id) && Order.Count >= Cap)
        {
            Fx.Sound("event:/ui/menu/back");
            return false;
        }
        var ghost = Piles.Find(p => p.Rt.gameObject.activeSelf && p.Id == id) is { Ghost: true };
        var fresh = !On.ContainsKey(id);
        if (fresh)
        {
            Order.Add(id);
            On[id] = 0;
        }
        On[id] += n;
        Grid.Refresh();
        Land(id, from, fresh && !ghost, 0);
        Fx.Sound("event:/ui/menu/select_mini");
        return true;
    }

    static void Land(int id, Vector3 from, bool appear, float delay)
    {
        var p = Piles.Find(x => x.Rt.gameObject.activeSelf && x.Id == id);
        if (p == null) return;
        if (appear) p.Inner.localScale = Vector3.zero;
        Fx.Fly(id, from, _piles.TransformPoint(p.Home), PileSize * 0.78f, delay, () => Fx.Scale(p.Inner, 1, appear ? 0.25f : 1.16f));
    }

    public static void Take(int id, int n, Vector3? from = null)
    {
        if (!On.TryGetValue(id, out var have) || n <= 0) return;
        var at = from ?? Piles.Find(x => x.Rt.gameObject.activeSelf && x.Id == id)?.Rt.position ?? _cloth.position;
        if (have - n <= 0) Drop(id);
        else On[id] = have - n;
        Grid.Refresh();
        Fx.Fly(id, at, Grid.SlotPos(id), PileSize * 0.78f, 0, () => Grid.Pop(id));
        Fx.Sound("event:/ui/ingame/ui_remove");
    }

    static void Drop(int id)
    {
        On.Remove(id);
        Order.Remove(id);
    }

    public static void Clear()
    {
        if (Order.Count == 0 && _pin == null) return;
        var i = 0;
        foreach (var id in Order.ToArray())
        {
            var p = Piles.Find(x => x.Rt.gameObject.activeSelf && x.Id == id);
            if (p != null) Fx.Fly(id, p.Rt.position, Grid.SlotPos(id), PileSize * 0.78f, i++ * 0.03f);
        }
        On.Clear();
        Order.Clear();
        _pin = null;
        Grid.Refresh();
        Fx.Sound("event:/ui/ingame/ui_remove");
    }

    public static void Reset()
    {
        Cancel();
        On.Clear();
        Order.Clear();
        _pin = null;
        _shown = null;
        _ready = false;
        _hint = 0;
    }

    public static void Fill(Recipe r)
    {
        var back = 0;
        foreach (var id in Order.ToArray())
        {
            var over = Count(id) - (r.Has(id) ? r.Need(id) : 0);
            if (over <= 0) continue;
            var p = Piles.Find(x => x.Rt.gameObject.activeSelf && x.Id == id);
            if (p != null) Fx.Fly(id, p.Rt.position, Grid.SlotPos(id), PileSize * 0.78f, back++ * 0.03f);
            if (over >= Count(id)) Drop(id);
            else On[id] -= over;
        }
        _pin = r;
        var moved = new List<(int Id, bool Appear)>();
        foreach (var p in r.Parts)
        {
            var n = Mathf.Min(p.Need - Count(p.Id), Free(p.Id));
            if (n <= 0) continue;
            if (!On.ContainsKey(p.Id))
            {
                Order.Add(p.Id);
                On[p.Id] = 0;
                moved.Add((p.Id, true));
            }
            else moved.Add((p.Id, false));
            On[p.Id] += n;
        }
        var from = moved.Select(m => Grid.SlotPos(m.Id)).ToList();
        Grid.Refresh();
        for (var i = 0; i < moved.Count; i++) Land(moved[i].Id, from[i], moved[i].Appear, i * 0.045f);
        Fx.Sound(moved.Count > 0 ? "event:/ui/menu/select_mini" : "event:/ui/menu/back");
    }

    public static void Make(bool all)
    {
        var r = _shown;
        if (r == null || !Complete(r) || r.Full)
        {
            Fx.Shake(_plate);
            Fx.Sound("event:/ui/menu/back");
            return;
        }
        var from = Order.Where(id => !r.Parts.Find(p => p.Id == id).Kept)
            .Select(id => (Id: id, At: Piles.Find(x => x.Rt.gameObject.activeSelf && x.Id == id)?.Rt.position)).Where(x => x.At.HasValue).ToList();
        var made = 0;
        while (made < (all ? 99 : 1) && Complete(r) && Craft.Make(_inv, r))
        {
            made++;
            foreach (var id in Order.ToArray())
            {
                var max = _inv.AmountOf(id, true, false);
                if (max <= 0) Drop(id);
                else if (On[id] > max) On[id] = max;
            }
        }
        if (made == 0)
        {
            Fx.Shake(_plate);
            Fx.Sound("event:/ui/menu/back");
            return;
        }
        _pin = r;
        Grid.Refresh();
        var plate = _plate.position;
        for (var i = 0; i < from.Count; i++) Fx.Fly(from[i].Id, from[i].At.Value, plate, PileSize * 0.7f, i * 0.025f, null, 0.2f, 0.35f);
        Fx.Run(0.01f, _ => { }, () =>
        {
            Fx.Scale(_plateInner, 1, 1.32f);
            _flash = Time.unscaledTime;
            Fx.Sound("event:/ui/ingame/ui_crafting_complete2");
            var result = r.Result;
            Fx.Fly(result, plate, Grid.SlotPos(result), PlateSize * 0.8f, 0.12f, () => Grid.Pop(result), 0.34f, 0.7f);
        }, 0.2f);
    }

    public static void BeginDrag(int id, bool fromMat)
    {
        if (id == 0 || _drag != 0 || !fromMat && (!Craft.Uses(id) || Free(id) <= 0)) return;
        _drag = id;
        _fromMat = fromMat;
        _dragImg = Fx.Ghost(id, 78);
        var m = Mouse.current?.position.ReadValue() ?? Vector2.zero;
        _dragImg.rectTransform.position = new Vector3(m.x, m.y, 0);
        _dragImg.rectTransform.localRotation = Quaternion.Euler(0, 0, -7);
        _dragImg.rectTransform.localScale = new Vector3(1.12f, 1.12f, 1);
        _dragImg.color = new Color(1, 1, 1, 0.92f);
        Grid.Tip(null);
        if (fromMat) Grid.Refresh();
    }

    public static void EndDrag()
    {
        if (_drag == 0) return;
        var id = _drag;
        var at = _dragImg.rectTransform.position;
        var over = Over();
        _drag = 0;
        Fx.Drop(_dragImg);
        _dragImg = null;
        if (_fromMat)
        {
            if (over) Grid.Refresh();
            else Take(id, Count(id), at);
            return;
        }
        if (!over || !Add(id, Want(id), at)) Fx.Fly(id, at, Grid.SlotPos(id), 62, 0, () => Grid.Pop(id), 0.15f);
    }

    public static void Cancel()
    {
        if (_drag == 0) return;
        _drag = 0;
        if (_dragImg) Fx.Drop(_dragImg);
        _dragImg = null;
    }

    static bool Over()
    {
        var m = Mouse.current?.position.ReadValue() ?? Vector2.zero;
        return RectTransformUtility.RectangleContainsScreenPoint(_cloth, m, null);
    }

    public static void Tick()
    {
        var dt = Time.unscaledDeltaTime;
        if (_drag != 0)
        {
            var mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.isPressed) EndDrag();
            else
            {
                var m = mouse.position.ReadValue();
                var rt = _dragImg.rectTransform;
                rt.position = Vector3.Lerp(rt.position, new Vector3(m.x, m.y, 0), 1 - Mathf.Exp(-dt * 40));
                _over = Over();
            }
        }
        var glow = _drag != 0 && !_fromMat ? _over ? 0.3f : 0.12f : 0;
        if (Mathf.Abs(_glow - glow) > 0.002f || _clothGlow.color.a > 0)
        {
            _glow = Mathf.Lerp(_glow, glow, 1 - Mathf.Exp(-dt * 14));
            _clothGlow.color = new Color(Skin.Felt.r, Skin.Felt.g, Skin.Felt.b, _glow < 0.003f ? 0 : _glow);
        }
        var flash = Mathf.Clamp01(1 - (Time.unscaledTime - _flash) / 0.6f);
        var pulse = _ready ? 0.16f + 0.08f * Mathf.Sin(Time.unscaledTime * 3.2f) : 0;
        _plateGlow.color = new Color(Skin.Felt.r, Skin.Felt.g, Skin.Felt.b, Mathf.Max(pulse, flash * 0.75f));
        if (_ready) _cog.rectTransform.Rotate(0, 0, -dt * 50);
    }

    public static void Build(RectTransform panel, float x, float top, float w, float h)
    {
        var col = Grid.Rect("Mat", panel);
        Grid.Place(col, new Vector2(0, 1), new Vector2(0, 1), new Vector2(x, -top - h), new Vector2(x + w, -top));

        _cloth = Grid.Rect("Cloth", col);
        Grid.Place(_cloth, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -ClothH), Vector2.zero);
        Skin.Box(_cloth.gameObject, new Color(0.02f, 0.02f, 0.02f, 0.7f));
        var weave = Skin.Overlay(_cloth, Skin.Weave, Skin.Tarp);
        Grid.Place(weave.rectTransform, Vector2.zero, Vector2.one, new Vector2(5, 5), new Vector2(-5, -5));
        weave.uvRect = new Rect(0, 0, (w - 10) / 96f, (ClothH - 10) / 96f);
        var shade = Skin.Overlay(_cloth, Skin.Glow, new Color(1, 1, 1, 0.07f));
        Grid.Place(shade.rectTransform, new Vector2(0.05f, 0.15f), new Vector2(0.95f, 1.1f), Vector2.zero, Vector2.zero);
        var low = Skin.Overlay(_cloth, Skin.Fade, new Color(0, 0, 0, 0.35f));
        Grid.Place(low.rectTransform, Vector2.zero, new Vector2(1, 0.35f), new Vector2(5, 5), new Vector2(-5, 0));
        var stitch = Skin.Frame(_cloth, new Color(0.92f, 0.94f, 0.95f, 0.3f), Skin.Stitch);
        Grid.Place(stitch.rectTransform, Vector2.zero, Vector2.one, new Vector2(9, 9), new Vector2(-9, -9));
        _clothGlow = Skin.Overlay(_cloth, Skin.Glow, new Color(1, 1, 1, 0));
        _piles = Grid.Rect("Piles", _cloth);
        Grid.Place(_piles, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        _clear = Grid.Rect("Clear", _cloth);
        Grid.Place(_clear, Vector2.one, Vector2.one, new Vector2(-50, -50), new Vector2(-14, -14));
        var cb = Skin.Box(_clear.gameObject, new Color(0, 0, 0, 0.35f));
        var cx = Skin.Overlay(_clear, Skin.Cross, new Color(1, 1, 1, 0.75f));
        Grid.Events(_clear.gameObject, () => { Fx.Scale(_clear, 1.12f); cb.color = new Color(0, 0, 0, 0.6f); Grid.Tip(() => $"<color=#d8d2c4>{L("Clear the mat")}</color>"); },
            () => { Fx.Scale(_clear, 1); cb.color = new Color(0, 0, 0, 0.35f); Grid.Tip(null); }, _ => Clear(), null);
        cx.raycastTarget = false;

        var mid = -ClothH - 22 - PlateSize / 2;
        foreach (var side in new[] { -1, 1 })
        {
            var line = Grid.Rect("Line", col);
            line.anchorMin = line.anchorMax = new Vector2(0.5f, 1);
            line.sizeDelta = new Vector2(w / 2 - PlateSize / 2 - 24, 2);
            line.anchoredPosition = new Vector2(side * (w / 4 + PlateSize / 4 + 12), mid);
            line.gameObject.AddComponent<Image>().color = Skin.Line;
        }
        _plate = Grid.Rect("Result", col);
        _plate.anchorMin = _plate.anchorMax = new Vector2(0.5f, 1);
        _plate.sizeDelta = new Vector2(PlateSize, PlateSize);
        _plate.anchoredPosition = new Vector2(0, mid);
        _plate.gameObject.AddComponent<Canvas>();
        _plate.gameObject.AddComponent<GraphicRaycaster>();
        var pb = Skin.Box(_plate.gameObject, new Color(0.05f, 0.048f, 0.044f, 0.95f));
        _plateInner = Grid.Rect("Inner", _plate);
        Grid.Place(_plateInner, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        _plateGlow = Skin.Overlay(_plateInner, Skin.Glow, new Color(1, 1, 1, 0));
        Grid.Place(_plateGlow.rectTransform, Vector2.zero, Vector2.one, new Vector2(-30, -30), new Vector2(30, 30));
        var mark = Grid.Rect("Mark", _plateInner);
        Grid.Place(mark, Vector2.zero, Vector2.one, new Vector2(34, 34), new Vector2(-34, -34));
        _mark = mark.gameObject.AddComponent<RawImage>();
        _mark.texture = Skin.Cog;
        _mark.color = new Color(1, 1, 1, 0.07f);
        _mark.raycastTarget = false;
        var ri = Grid.Rect("Icon", _plateInner);
        Grid.Place(ri, Vector2.zero, Vector2.one, new Vector2(12, 12), new Vector2(-12, -12));
        _result = ri.gameObject.AddComponent<RawImage>();
        _result.raycastTarget = false;
        Skin.Frame(_plate, new Color(Skin.Felt.r, Skin.Felt.g, Skin.Felt.b, 0.45f));
        _count = Grid.Text("Count", _plate, 22, TextAlignmentOptions.BottomRight);
        Grid.Place(_count.rectTransform, Vector2.zero, Vector2.one, new Vector2(6, 6), new Vector2(-10, -4));
        _count.color = Skin.Bone;
        _count.raycastTarget = false;
        var cog = Grid.Rect("Cog", _plate);
        Grid.Place(cog, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-26, -26), new Vector2(26, 26));
        _cog = cog.gameObject.AddComponent<RawImage>();
        _cog.texture = Skin.Cog;
        _cog.color = Skin.Bone;
        _cog.raycastTarget = false;
        cog.gameObject.SetActive(false);
        Grid.Events(_plate.gameObject, () => { Fx.Scale(_plate, 1.05f); pb.color = new Color(0.09f, 0.085f, 0.075f, 0.95f); Grid.Tip(() => _shown != null ? Grid.RecipeTip(_shown, true) : null); },
            () => { Fx.Scale(_plate, 1); pb.color = new Color(0.05f, 0.048f, 0.044f, 0.95f); Grid.Tip(null); },
            e => { if (e.button == PointerEventData.InputButton.Left) Make(Grid.Shift); }, null);

        var bookTop = ClothH + 44 + PlateSize;
        var view = Grid.Rect("Book", col);
        Grid.Place(view, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(0, -bookTop));
        Skin.Box(view.gameObject, new Color(0, 0, 0, 0.22f));
        view.gameObject.AddComponent<RectMask2D>();
        _content = Grid.Rect("Content", view);
        Grid.Place(_content, new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, Vector2.zero);
        _content.pivot = new Vector2(0.5f, 1);
        _scroll = view.gameObject.AddComponent<ScrollRect>();
        _scroll.content = _content;
        _scroll.horizontal = false;
        _scroll.movementType = ScrollRect.MovementType.Clamped;
        _scroll.scrollSensitivity = 40;
    }

    static Pile NewPile()
    {
        var p = new Pile();
        p.Rt = Grid.Rect("Pile", _piles);
        p.Rt.anchorMin = p.Rt.anchorMax = new Vector2(0.5f, 0.5f);
        p.Rt.sizeDelta = new Vector2(PileSize, PileSize);
        var hit = p.Rt.gameObject.AddComponent<Image>();
        hit.color = Color.clear;
        p.Inner = Grid.Rect("Inner", p.Rt);
        Grid.Place(p.Inner, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        p.Bg = Skin.Box(p.Inner.gameObject, new Color(0, 0, 0, 0.34f));
        p.Bg.raycastTarget = false;
        var icon = Grid.Rect("Icon", p.Inner);
        Grid.Place(icon, Vector2.zero, Vector2.one, new Vector2(8, 8), new Vector2(-8, -8));
        p.Icon = icon.gameObject.AddComponent<RawImage>();
        p.Icon.raycastTarget = false;
        p.Rim = Skin.Frame(p.Inner, Skin.Rim);
        p.Count = Grid.Text("Count", p.Inner, 21, TextAlignmentOptions.BottomRight);
        Grid.Place(p.Count.rectTransform, Vector2.zero, Vector2.one, new Vector2(4, 8), new Vector2(-12, -2));
        p.Count.raycastTarget = false;
        p.Count.fontStyle = FontStyles.Bold;
        Grid.Events(p.Rt.gameObject, () => { Fx.Scale(p.Rt, 1.08f); Grid.Tip(() => Grid.PileTip(p.Id, p.Ghost)); }, () => { Fx.Scale(p.Rt, 1); Grid.Tip(null); }, e =>
        {
            if (p.Id == 0 || _drag != 0) return;
            if (p.Ghost)
            {
                if (!Add(p.Id, Want(p.Id), Grid.SlotPos(p.Id))) Fx.Shake(p.Inner);
                return;
            }
            if (e.button == PointerEventData.InputButton.Left) Take(p.Id, Grid.Shift ? Count(p.Id) : 1);
            else if (e.button == PointerEventData.InputButton.Right) Take(p.Id, Count(p.Id));
        }, e =>
        {
            if (p.Id == 0 || _drag != 0) return;
            if (e.scrollDelta.y > 0) Add(p.Id, 1, Grid.SlotPos(p.Id));
            else if (e.scrollDelta.y < 0 && !p.Ghost) Take(p.Id, 1);
        });
        Grid.Drags(p.Rt.gameObject, () => { if (!p.Ghost) BeginDrag(p.Id, true); });
        Piles.Add(p);
        return p;
    }

    static Tile NewTile()
    {
        var t = new Tile();
        t.Rt = Grid.Rect("Recipe", _content);
        t.Bg = Skin.Box(t.Rt.gameObject, new Color(0.1f, 0.095f, 0.085f, 0.9f));
        var icon = Grid.Rect("Icon", t.Rt);
        Grid.Place(icon, Vector2.zero, Vector2.one, new Vector2(6, 6), new Vector2(-6, -6));
        t.Icon = icon.gameObject.AddComponent<RawImage>();
        t.Icon.raycastTarget = false;
        t.Rim = Skin.Frame(t.Rt, Skin.Rim);
        Grid.Events(t.Rt.gameObject, () => { Fx.Scale(t.Rt, 1.1f); Grid.Tip(() => t.Rec != null ? Grid.RecipeTip(t.Rec, false) : null); }, () => { Fx.Scale(t.Rt, 1); Grid.Tip(null); }, e =>
        {
            if (t.Rec == null || e.button != PointerEventData.InputButton.Left) return;
            Fx.Scale(t.Rt, 1.1f, 0.9f);
            Fill(t.Rec);
            if (Grid.Shift && _shown == t.Rec && Complete(t.Rec)) Make(false);
        }, e => _scroll.OnScroll(e));
        Tiles.Add(t);
        return t;
    }
}

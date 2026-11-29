using Sons.Crafting;
using SonsSdk;
using TheForest.Items.Inventory;
using static QuickInventory.Lang;

namespace QuickInventory;

public class Recipe
{
    public string Name => Grid.Title(Result);
    public string Kind => Count > 1 ? string.Format(L("Makes {0}"), Count) : "";
    public int Icon, Result, Count;
    public List<(int Id, int Need, bool Kept)> Parts = new();
    public int Missing;
    public bool Full;
    public bool Ready => Missing == 0 && !Full;
    public int Need(int id) => Parts.FirstOrDefault(p => p.Id == id).Need;
    public bool Has(int id) => Parts.Exists(p => p.Id == id);
}

public static class Craft
{
    static readonly List<Recipe> All = new();
    static readonly HashSet<int> Parts = new();

    static int _loaded = -1;

    public static bool Uses(int id)
    {
        Load();
        return Parts.Contains(id);
    }

    public static List<Recipe> Recipes(PlayerInventory inv)
    {
        Load();
        foreach (var r in All) Check(inv, r);
        return All;
    }

    static void Check(PlayerInventory inv, Recipe r)
    {
        r.Missing = r.Parts.Count(p => inv.AmountOf(p.Id, true, false) < p.Need);
        r.Full = !inv.HasRoomFor(r.Result, r.Count);
    }

    static void Load()
    {
        var cs = GameState.CraftingSystem;
        if (!cs || !cs._recipeDatabase || cs._recipeDatabase._recipes is not { } list || list.Count == _loaded) return;
        _loaded = list.Count;
        All.Clear();
        Parts.Clear();
        foreach (var r in list)
        {
            if (!r || r._recipeType != CraftingRecipe.Type.CraftNewItem || r._useContainerDataForResultingItems || r._ingredients == null || r._ingredients.Count == 0 || r._resultingItems == null) continue;
            var items = r._resultingItems.ToArray();
            var parts = r._ingredients.ToArray();
            if (items.Any(x => x == null) || parts.Any(i => i == null)) continue;
            var results = items.Select(x => x.Id).ToList();
            if (results.Count == 0 || results.Distinct().Count() > 1) continue;
            var rec = new Recipe { Result = results[0], Count = results.Count, Icon = results[0] };
            foreach (var i in parts) rec.Parts.Add((i.ItemId, i.Count, i.IsReusable));
            if (rec.Parts.Any(p => p.Id == rec.Result) || rec.Parts.Select(p => p.Id).Distinct().Count() != rec.Parts.Count) continue;
            All.Add(rec);
            foreach (var p in rec.Parts) Parts.Add(p.Id);
        }
    }

    public static bool Make(PlayerInventory inv, Recipe rec)
    {
        Check(inv, rec);
        if (!rec.Ready) return false;
        var used = new List<(int Id, int Need)>();
        foreach (var p in rec.Parts.Where(p => !p.Kept))
        {
            if (!inv.RemoveItem(p.Id, p.Need, false, false, false, null, false)) return Undo(inv, used);
            used.Add((p.Id, p.Need));
        }
        return inv.AddItem(rec.Result, rec.Count, true, true, null) || Undo(inv, used);
    }

    static bool Undo(PlayerInventory inv, List<(int Id, int Need)> used)
    {
        foreach (var (id, need) in used) inv.AddItem(id, need, true, false, null);
        return false;
    }
}

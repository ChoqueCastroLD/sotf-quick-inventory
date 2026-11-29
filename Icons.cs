using System.Reflection;
using RedLoader;
using Sons.Items.Core;
using UnityEngine;
using UnityEngine.UI;

namespace QuickInventory;

static class Icons
{
    static readonly Dictionary<int, Rect> Cells = new();
    static readonly Rect Full = new(0, 0, 1, 1);
    static Texture2D _atlas;
    static bool _tried;

    public static void Set(RawImage img, int id)
    {
        Load();
        if (_atlas && Cells.TryGetValue(id, out var r))
        {
            img.texture = _atlas;
            img.uvRect = r;
        }
        else
        {
            img.texture = ItemDatabaseManager.ItemById(id)?._uiData?._icon;
            img.uvRect = Full;
        }
        img.enabled = img.texture;
    }

    static void Load()
    {
        if (_tried && (_atlas || Cells.Count == 0)) return;
        _tried = true;
        Cells.Clear();
        var asm = Assembly.GetExecutingAssembly();
        using var png = asm.GetManifestResourceStream("QuickInventory.Assets.icons.png");
        using var txt = asm.GetManifestResourceStream("QuickInventory.Assets.icons.txt");
        if (png == null || txt == null) return;
        using var ms = new MemoryStream();
        png.CopyTo(ms);
        _atlas = new Texture2D(2, 2, TextureFormat.RGBA32, true) { name = "QuickInventoryIcons", hideFlags = HideFlags.HideAndDontSave };
        if (!ImageConversion.LoadImage(_atlas, ms.ToArray(), false)) { _atlas = null; return; }
        _atlas.ignoreMipmapLimit = true;
        _atlas.Apply(false, true);
        _atlas.filterMode = FilterMode.Trilinear;
        _atlas.wrapMode = TextureWrapMode.Clamp;
        _atlas.anisoLevel = 2;
        var lines = new StreamReader(txt).ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries);
        float size = int.Parse(lines[0]), w = _atlas.width, h = _atlas.height;
        var cols = (int)(w / size);
        foreach (var line in lines.Skip(1))
        {
            var p = line.Split(' ');
            var cell = int.Parse(p[1]);
            Cells[int.Parse(p[0])] = new Rect(cell % cols * size / w, 1 - (cell / cols + 1) * size / h, size / w, size / h);
        }
        RLog.Msg($"[QuickInventory] icons {Cells.Count} items, atlas {_atlas.width}x{_atlas.height} mips={_atlas.mipmapCount} limit={QualitySettings.globalTextureMipmapLimit} ignore={_atlas.ignoreMipmapLimit}");
    }
}

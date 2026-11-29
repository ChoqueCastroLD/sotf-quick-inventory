using UnityEngine;
using UnityEngine.UI;

namespace QuickInventory;

static class Skin
{
    public static readonly Color Panel = new(0.075f, 0.07f, 0.062f, 1), Slot = new(0.135f, 0.125f, 0.11f, 0.94f), SlotHover = new(0.215f, 0.195f, 0.165f, 0.97f),
        Felt = new(0.8f, 0.62f, 0.36f, 1), Bone = new(0.93f, 0.9f, 0.83f, 1), Tarp = new(0.3f, 0.34f, 0.355f, 1), Blood = new(0.88f, 0.4f, 0.3f, 1),
        Faint = new(1, 1, 1, 0.05f), Line = new(0.8f, 0.62f, 0.36f, 0.22f), Rim = new(1, 0.88f, 0.7f, 0.13f);

    public static Sprite Round, RimSprite, Soft, Stitch;
    public static Texture2D Glow, Fade, Cog, Lens, Cross, Weave;

    public static void Make()
    {
        if (Round) return;
        Round = Sliced(32, 12, 15, (d, _, _) => Mathf.Clamp01(0.5f - d));
        RimSprite = Sliced(32, 12, 15, (d, _, v) => Mathf.Clamp01(1 - Mathf.Abs(d + 1)) * Mathf.Lerp(0.35f, 1, v));
        Soft = Sliced(96, 40, 47, (d, _, _) => Mathf.SmoothStep(0, 1, Mathf.Clamp01(-d / 34f)));
        Stitch = Sliced(48, 14, 16, (d, along, _) => Mathf.Clamp01(1.3f - Mathf.Abs(d + 7)) * (along % 8 < 4.5f ? 1 : 0));
        Glow = Tex(64, 64, (x, y) => { var r = Mathf.Clamp01(new Vector2(x - 0.5f, y - 0.5f).magnitude * 2); return 1 - r * r * (3 - 2 * r); });
        Fade = Tex(4, 64, (_, y) => (1 - y) * (1 - y));
        Cog = Tex(128, 128, (x, y) =>
        {
            var v = new Vector2(x - 0.5f, y - 0.5f);
            var r = v.magnitude;
            var tooth = Mathf.Clamp01((Mathf.Cos(Mathf.Atan2(v.y, v.x) * 8) - 0.05f) * 3);
            return Mathf.Clamp01((0.35f + 0.11f * tooth - r) * 128) * Mathf.Clamp01((r - 0.15f) * 128);
        });
        Lens = Tex(64, 64, (x, y) =>
        {
            var ring = Mathf.Abs(new Vector2(x - 0.42f, y - 0.58f).magnitude - 0.22f);
            return Mathf.Max(Mathf.Clamp01((0.05f - ring) * 64), Mathf.Clamp01((0.06f - Segment(new Vector2(x, y), new Vector2(0.6f, 0.4f), new Vector2(0.84f, 0.16f))) * 64));
        });
        Cross = Tex(48, 48, (x, y) =>
        {
            var p = new Vector2(x, y);
            var d = Mathf.Min(Segment(p, new Vector2(0.25f, 0.25f), new Vector2(0.75f, 0.75f)), Segment(p, new Vector2(0.25f, 0.75f), new Vector2(0.75f, 0.25f)));
            return Mathf.Clamp01((0.07f - d) * 48);
        });
        Weave = Tex(64, 64, (x, y) =>
        {
            float u = x * 16, v = y * 16;
            var over = ((int)u + (int)v) % 2 == 0;
            return Mathf.Sin((over ? v - Mathf.Floor(v) : u - Mathf.Floor(u)) * Mathf.PI);
        }, true);
    }

    static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        return (p - (a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude))).magnitude;
    }

    public static Image Box(GameObject go, Color c, Sprite s = null)
    {
        var img = go.AddComponent<Image>();
        img.sprite = s ?? Round;
        img.type = Image.Type.Sliced;
        img.color = c;
        return img;
    }

    public static RawImage Overlay(RectTransform parent, Texture tex, Color c)
    {
        var img = Fill(parent, "Fx").gameObject.AddComponent<RawImage>();
        img.texture = tex;
        img.color = c;
        img.raycastTarget = false;
        return img;
    }

    public static Image Frame(RectTransform parent, Color c, Sprite s = null)
    {
        var img = Box(Fill(parent, "Rim").gameObject, c, s ?? RimSprite);
        if (s == Stitch) img.type = Image.Type.Tiled;
        img.fillCenter = false;
        img.raycastTarget = false;
        return img;
    }

    static RectTransform Fill(RectTransform parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return rt;
    }

    static Sprite Sliced(int size, int radius, float border, Func<float, float, float, float> alpha)
    {
        var tex = Tex(size, size, (x, y) =>
        {
            float px = x * size, py = y * size, h = size / 2f;
            var q = new Vector2(Mathf.Max(Mathf.Abs(px - h) - (h - radius), 0), Mathf.Max(Mathf.Abs(py - h) - (h - radius), 0));
            return alpha(q.magnitude - radius, Mathf.Abs(px - h) > Mathf.Abs(py - h) ? py : px, y);
        });
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
    }

    static Texture2D Tex(int w, int h, Func<float, float, float> value, bool grey = false)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = grey ? TextureWrapMode.Repeat : TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        var px = new Color32[w * h];
        for (var y = 0; y < h; y++)
        for (var x = 0; x < w; x++)
        {
            var v = (byte)(Mathf.Clamp01(value((x + 0.5f) / w, (y + 0.5f) / h)) * 255);
            px[y * w + x] = grey ? new Color32((byte)(210 + v / 6), (byte)(210 + v / 6), (byte)(210 + v / 6), 255) : new Color32(255, 255, 255, v);
        }
        tex.SetPixels32(px);
        tex.Apply(false, true);
        return tex;
    }
}

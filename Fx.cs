using System.Collections;
using FMODUnity;
using RedLoader;
using TheForest.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace QuickInventory;

static class Fx
{
    class Tween
    {
        public float At, Dur;
        public Action<float> Step;
        public Action Done;
    }

    class Spring
    {
        public RectTransform Rt;
        public float Now, Target, Speed;
    }

    class Glide
    {
        public RectTransform Rt;
        public Vector2 Target;
    }

    static readonly List<Tween> Tweens = new();
    static readonly List<Spring> Springs = new();
    static readonly List<Glide> Glides = new();
    static readonly List<RawImage> Pool = new();
    static RectTransform _layer;

    public static void Init(RectTransform layer) => _layer = layer;

    public static float Out(float t) => 1 - (1 - t) * (1 - t) * (1 - t);

    public static void Run(float dur, Action<float> step, Action done = null, float delay = 0) =>
        Tweens.Add(new Tween { At = Time.unscaledTime + delay, Dur = dur, Step = step, Done = done });

    public static void Scale(RectTransform rt, float target, float kick = 0)
    {
        var s = Springs.Find(x => x.Rt.Pointer == rt.Pointer);
        if (s == null) Springs.Add(s = new Spring { Rt = rt, Now = rt.localScale.x });
        s.Target = target;
        if (kick > 0) s.Now = kick;
    }

    public static void Move(RectTransform rt, Vector2 to, bool snap)
    {
        var g = Glides.Find(x => x.Rt.Pointer == rt.Pointer);
        if (snap)
        {
            if (g != null) Glides.Remove(g);
            rt.anchoredPosition = to;
            return;
        }
        if (g == null) Glides.Add(g = new Glide { Rt = rt });
        g.Target = to;
    }

    static readonly HashSet<IntPtr> Shaking = new();

    public static void Shake(RectTransform rt)
    {
        if (!Shaking.Add(rt.Pointer)) return;
        var home = rt.anchoredPosition;
        Run(0.28f, t => rt.anchoredPosition = home + Vector2.right * (Mathf.Sin(t * 38) * (1 - t) * 7), () =>
        {
            rt.anchoredPosition = home;
            Shaking.Remove(rt.Pointer);
        });
    }

    public static RawImage Ghost(int id, float size)
    {
        var img = Take();
        Icons.Set(img, id);
        img.rectTransform.sizeDelta = new Vector2(size, size);
        img.color = Color.white;
        img.gameObject.SetActive(true);
        img.rectTransform.SetAsLastSibling();
        return img;
    }

    public static void Drop(RawImage img)
    {
        img.gameObject.SetActive(false);
        img.rectTransform.localRotation = Quaternion.identity;
        img.rectTransform.localScale = Vector3.one;
        Pool.Add(img);
    }

    public static void Fly(int id, Vector3 from, Vector3 to, float size, float delay = 0, Action land = null, float dur = 0.26f, float endScale = 1)
    {
        var img = Take();
        Icons.Set(img, id);
        var rt = img.rectTransform;
        rt.sizeDelta = new Vector2(size, size);
        rt.position = from;
        rt.SetAsLastSibling();
        img.color = Color.white;
        var lift = Vector3.up * Mathf.Min(70, Vector3.Distance(from, to) * 0.18f) * (_layer ? _layer.lossyScale.y : 1);
        Run(dur, t =>
        {
            img.gameObject.SetActive(true);
            var e = Out(t);
            rt.position = Vector3.Lerp(from, to, e) + lift * Mathf.Sin(t * Mathf.PI);
            var s = Mathf.Lerp(1, endScale, e) * (1 + 0.12f * Mathf.Sin(t * Mathf.PI));
            rt.localScale = new Vector3(s, s, 1);
        }, () =>
        {
            Drop(img);
            land?.Invoke();
        }, delay);
    }

    static RawImage Take()
    {
        if (Pool.Count > 0)
        {
            var img = Pool[^1];
            Pool.RemoveAt(Pool.Count - 1);
            return img;
        }
        var go = new GameObject("Flyer");
        go.transform.SetParent(_layer, false);
        var r = go.AddComponent<RawImage>();
        r.raycastTarget = false;
        go.SetActive(false);
        return r;
    }

    public static void Sound(string path)
    {
        if (LocalPlayer.MainCamTr && FMOD_StudioSystem.TryGetInstance(out var fmod, false)) fmod.PlayOneShot(path, LocalPlayer.MainCamTr.position, null);
    }

    // The cog sound loops until stopped: a short spin, cut when it ends, when the grid closes or the game is left.
    static FMOD.Studio.EventInstance _spin;
    static int _spinGen;

    public static void Spin()
    {
        StopSpin();
        if (!LocalPlayer.MainCamTr || !FMOD_StudioSystem.TryGetInstance(out var fmod, false)) return;
        _spin = fmod.PlayOneShot("event:/ui/ingame/ui_cog_spin", LocalPlayer.MainCamTr.position, null);
        StopLater(++_spinGen).RunCoro();
    }

    static IEnumerator StopLater(int g)
    {
        yield return new WaitForSecondsRealtime(0.7f);
        if (g == _spinGen) StopSpin();
    }

    public static void StopSpin()
    {
        _spinGen++;
        if (_spin.isValid()) _spin.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        _spin = default;
    }

    public static void Tick()
    {
        var now = Time.unscaledTime;
        var dt = Mathf.Min(Time.unscaledDeltaTime, 0.033f);
        for (var i = 0; i < Tweens.Count; i++)
        {
            var tw = Tweens[i];
            if (now < tw.At) continue;
            var t = Mathf.Clamp01((now - tw.At) / tw.Dur);
            tw.Step(t);
            if (t < 1) continue;
            Tweens.RemoveAt(i--);
            tw.Done?.Invoke();
        }
        for (var i = Springs.Count - 1; i >= 0; i--)
        {
            var s = Springs[i];
            if (!s.Rt)
            {
                Springs.RemoveAt(i);
                continue;
            }
            s.Speed += (s.Target - s.Now) * 420 * dt;
            s.Speed *= Mathf.Exp(-24 * dt);
            s.Now += s.Speed * dt;
            if (Mathf.Abs(s.Target - s.Now) < 0.001f && Mathf.Abs(s.Speed) < 0.01f)
            {
                s.Now = s.Target;
                Springs.RemoveAt(i);
            }
            s.Rt.localScale = new Vector3(s.Now, s.Now, 1);
        }
        var k = 1 - Mathf.Exp(-dt * 22);
        for (var i = Glides.Count - 1; i >= 0; i--)
        {
            var g = Glides[i];
            if (!g.Rt)
            {
                Glides.RemoveAt(i);
                continue;
            }
            var p = Vector2.Lerp(g.Rt.anchoredPosition, g.Target, k);
            if ((p - g.Target).sqrMagnitude < 0.04f)
            {
                p = g.Target;
                Glides.RemoveAt(i);
            }
            g.Rt.anchoredPosition = p;
        }
    }

    public static void Clear()
    {
        StopSpin();
        for (var pass = 0; pass < 4 && Tweens.Count > 0; pass++)
        {
            var all = Tweens.ToArray();
            Tweens.Clear();
            foreach (var tw in all)
            {
                tw.Step(1);
                tw.Done?.Invoke();
            }
        }
        Tweens.Clear();
        foreach (var s in Springs) if (s.Rt) s.Rt.localScale = new Vector3(s.Target, s.Target, 1);
        Springs.Clear();
        foreach (var g in Glides) if (g.Rt) g.Rt.anchoredPosition = g.Target;
        Glides.Clear();
    }
}

using System.Collections.Generic;
using UnityEngine;

// Petits bruitages générés par code (aucun fichier audio nécessaire).
// Pour utiliser tes vrais sons plus tard, remplace le contenu de Play().
public static class Sfx
{
    static AudioSource src;
    static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

    public static void Play(string name)
    {
        if (src == null)
        {
            var go = new GameObject("Sfx");
            UnityEngine.Object.DontDestroyOnLoad(go);
            src = go.AddComponent<AudioSource>();
        }
        AudioClip clip;
        if (!cache.TryGetValue(name, out clip) || clip == null) { clip = Make(name); cache[name] = clip; }
        if (clip != null) src.PlayOneShot(clip, 0.6f);
    }

    static AudioClip Make(string n)
    {
        switch (n)
        {
            case "jump": return Tone(n, 320f, 700f, 0.14f);
            case "pickup": return Tone(n, 700f, 1300f, 0.12f);
            case "switch": return Tone(n, 220f, 220f, 0.09f);
            case "door": return Tone(n, 180f, 60f, 0.35f);
            case "hurt": return Tone(n, 420f, 70f, 0.35f);
            case "win": return Tone(n, 400f, 1200f, 0.7f);
            default: return null;
        }
    }

    static AudioClip Tone(string name, float f0, float f1, float dur)
    {
        int rate = 44100, n = (int)(rate * dur);
        var d = new float[n];
        float phase = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / n;
            phase += 2f * Mathf.PI * Mathf.Lerp(f0, f1, t) / rate;
            d[i] = Mathf.Sign(Mathf.Sin(phase)) * 0.25f * (1f - t);
        }
        var c = AudioClip.Create(name, n, 1, rate, false);
        c.SetData(d, 0);
        return c;
    }
}

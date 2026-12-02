using UnityEngine;

// Plonge le niveau dans le noir : seul un cercle de lumière autour du joueur (et des lampes ajoutées) reste visible.
// A mettre sur un objet vide "Darkness". Tout est créé par le code (aucun sprite à importer).
// Utilise un SpriteMask : l'écran noir n'est visible qu'en dehors des cercles de lumière.
public class DarknessEffect : MonoBehaviour
{
    [Header("Joueur")]
    [SerializeField] Transform player;
    [SerializeField] float lightRadius = 2.2f;            // rayon de la lumière du joueur (sans lampe)
    [SerializeField] string boostItemId = "lampe";        // objet qui agrandit la lumière (vide = aucun)
    [SerializeField] float boostedRadius = 4.5f;

    [Header("Ambiance")]
    [SerializeField, Range(0f, 1f)] float darkness = 0.94f;
    [SerializeField] float flicker = 0.04f;               // petit scintillement (0 = aucun)

    [Header("Lampes fixes (optionnel)")]
    [SerializeField] Transform[] extraLights;             // ex : lampes de secours près des missions
    [SerializeField] float extraRadius = 2.2f;

    Transform playerMask, playerHalo;
    Transform[] extraMasks, extraHalos;
    Transform overlay;
    Camera cam;
    float current;

    static Sprite circleSprite, haloSprite, squareSprite;

    void Start()
    {
        cam = Camera.main;
        if (!player)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }
        BuildSprites();

        // Ecran noir qui suit la caméra
        var ov = new GameObject("Darkness_Overlay");
        ov.transform.SetParent(cam.transform, false);
        ov.transform.localPosition = new Vector3(0f, 0f, 10f);
        var sr = ov.AddComponent<SpriteRenderer>();
        sr.sprite = squareSprite;
        sr.color = new Color(0f, 0f, 0f, darkness);
        sr.sortingOrder = 90;
        sr.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
        overlay = ov.transform;

        // Lumière du joueur
        if (player) MakeLight(player, out playerMask, out playerHalo);

        // Lampes fixes
        if (extraLights != null)
        {
            extraMasks = new Transform[extraLights.Length];
            extraHalos = new Transform[extraLights.Length];
            for (int i = 0; i < extraLights.Length; i++)
                if (extraLights[i]) MakeLight(extraLights[i], out extraMasks[i], out extraHalos[i]);
        }
        current = lightRadius;
    }

    void MakeLight(Transform parent, out Transform mask, out Transform halo)
    {
        var m = new GameObject("LightMask");
        m.transform.SetParent(parent, false);
        var sm = m.AddComponent<SpriteMask>();
        sm.sprite = circleSprite;
        mask = m.transform;

        var h = new GameObject("LightHalo");
        h.transform.SetParent(parent, false);
        var hr = h.AddComponent<SpriteRenderer>();
        hr.sprite = haloSprite;
        hr.color = Color.white;
        hr.sortingOrder = 91;
        halo = h.transform;
    }

    void LateUpdate()
    {
        if (!cam || overlay == null) return;

        // L'écran noir couvre toute la caméra
        float h = cam.orthographicSize * 2f * 1.3f;
        overlay.localScale = new Vector3(h * cam.aspect, h, 1f);

        // Rayon de la lumière du joueur (plus grand avec la lampe torche)
        bool boosted = !string.IsNullOrEmpty(boostItemId) && Inventory.Has(boostItemId);
        float target = boosted ? boostedRadius : lightRadius;
        current = Mathf.MoveTowards(current, target, Time.deltaTime * 4f);
        float r = current * (1f + Mathf.Sin(Time.time * 9f) * flicker);

        SetRadius(playerMask, playerHalo, r);
        if (extraMasks != null)
            for (int i = 0; i < extraMasks.Length; i++)
                SetRadius(extraMasks[i], extraHalos[i], extraRadius * (1f + Mathf.Sin(Time.time * 7f + i) * flicker));
    }

    static void SetRadius(Transform mask, Transform halo, float r)
    {
        if (mask) mask.localScale = new Vector3(r, r, 1f);
        if (halo) halo.localScale = new Vector3(r, r, 1f);
    }

    // ---------- Sprites générés par le code ----------
    void BuildSprites()
    {
        if (circleSprite != null) return;
        const int N = 256;

        var circle = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        var halo = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        float c = (N - 1) / 2f;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / c;
                circle.SetPixel(x, y, new Color(1, 1, 1, d <= 1f ? 1f : 0f));
                float a = d <= 1f ? darkness * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 1f, d)) : 0f;
                halo.SetPixel(x, y, new Color(0, 0, 0, a));
            }
        circle.Apply(); halo.Apply();

        var sq = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        for (int y = 0; y < 4; y++) for (int x = 0; x < 4; x++) sq.SetPixel(x, y, Color.white);
        sq.Apply();

        circleSprite = Sprite.Create(circle, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), N / 2f);
        haloSprite = Sprite.Create(halo, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), N / 2f);
        squareSprite = Sprite.Create(sq, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
    }
}

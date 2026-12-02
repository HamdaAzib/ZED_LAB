using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// MENU PAUSE COMPLET CRÉÉ PAR LE CODE : bouton II, fond, cadre, titre, 3 boutons, options avec volume.
// Aucune hiérarchie à construire : mets ce script sur un objet vide "PauseSystem" et glisse 2 sprites.
// Remplace Canvas_Pause + PauseManager (supprime-les pour éviter les doublons).
public class AutoPauseMenu : MonoBehaviour
{
    [Header("Images (optionnel mais recommandé)")]
    [SerializeField] Sprite backgroundSprite;     // Pause_Fond
    [SerializeField] Sprite frameSprite;          // Pause_Cadre

    [Header("Comportement")]
    [SerializeField] bool quitToMainMenu = false; // true : "Quit Game" ramène au menu principal (scène 0)

    GameObject panel, mainButtons, optionsPanel;
    bool paused;

    static readonly Color Cyan = new Color(0.30f, 0.79f, 0.94f);
    static readonly Color Navy = new Color(0.07f, 0.09f, 0.22f);

    void Start()
    {
        Time.timeScale = 1f;
        EnsureEventSystem();
        BuildUI();
    }

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (!paused) Pause();
        else if (optionsPanel.activeSelf) CloseOptions();
        else Resume();
    }

    // ---------- Actions ----------
    public void Pause()
    {
        paused = true;
        Time.timeScale = 0f;
        panel.SetActive(true);
        mainButtons.SetActive(true);
        optionsPanel.SetActive(false);
    }

    public void Resume()
    {
        paused = false;
        Time.timeScale = 1f;
        panel.SetActive(false);
    }

    void OpenOptions() { mainButtons.SetActive(false); optionsPanel.SetActive(true); }
    void CloseOptions() { optionsPanel.SetActive(false); mainButtons.SetActive(true); }

    void Quit()
    {
        Time.timeScale = 1f;
        if (quitToMainMenu) { SceneManager.LoadScene(0); return; }
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void OnDestroy() { Time.timeScale = 1f; }

    // ---------- Construction de l'interface ----------
    static void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    void BuildUI()
    {
        // Canvas
        var canvasGO = new GameObject("PauseCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.transform.SetParent(transform, false);
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Bouton pause (en haut à droite)
        var pauseBtn = MakeButton(canvasGO.transform, "II", new Vector2(100f, 100f), Pause, 52f);
        var prt = pauseBtn.GetComponent<RectTransform>();
        prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(1f, 1f);
        prt.anchoredPosition = new Vector2(-40f, -40f);
        pauseBtn.GetComponent<LayoutElement>().ignoreLayout = true;

        // Fond plein écran
        var bg = NewRect("PauseBackground", canvasGO.transform);
        Stretch(bg);
        var bgImg = bg.gameObject.AddComponent<Image>();
        if (backgroundSprite) { bgImg.sprite = backgroundSprite; bgImg.color = Color.white; }
        else bgImg.color = new Color(0.03f, 0.04f, 0.11f, 0.85f);
        panel = bg.gameObject;

        // Cadre central
        var frame = NewRect("Frame", bg);
        Center(frame, Vector2.zero, new Vector2(800f, 900f));
        var frameImg = frame.gameObject.AddComponent<Image>();
        if (frameSprite) { frameImg.sprite = frameSprite; frameImg.color = Color.white; }
        else frameImg.color = new Color(0.1f, 0.13f, 0.28f, 1f);

        // Titre
        var title = Label(frame, "PAUSE", 90f, Color.white);
        Center(title.rectTransform, new Vector2(0f, 300f), new Vector2(600f, 120f));
        title.fontStyle = FontStyles.Bold;

        // Les 3 boutons
        var mb = NewRect("PauseButtons", frame);
        Center(mb, new Vector2(0f, -60f), new Vector2(460f, 360f));
        var vlg = mb.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 30f;
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = vlg.childControlHeight = true;
        vlg.childForceExpandWidth = vlg.childForceExpandHeight = false;
        MakeButton(mb, "Continue", new Vector2(420f, 90f), Resume);
        MakeButton(mb, "Options", new Vector2(420f, 90f), OpenOptions);
        MakeButton(mb, "Quit Game", new Vector2(420f, 90f), Quit);
        mainButtons = mb.gameObject;

        // Options
        var op = NewRect("OptionsPanel", frame);
        Center(op, new Vector2(0f, -40f), new Vector2(700f, 560f));
        var optTitle = Label(op, "OPTIONS", 70f, Color.white);
        Center(optTitle.rectTransform, new Vector2(0f, 190f), new Vector2(600f, 100f));
        var vol = Label(op, "Volume", 44f, Cyan);
        Center(vol.rectTransform, new Vector2(0f, 70f), new Vector2(400f, 70f));
        MakeVolumeSlider(op);
        var back = MakeButton(op, "Back", new Vector2(320f, 90f), CloseOptions);
        Center(back.GetComponent<RectTransform>(), new Vector2(0f, -190f), new Vector2(320f, 90f));
        back.GetComponent<LayoutElement>().ignoreLayout = true;
        optionsPanel = op.gameObject;

        panel.SetActive(false);
        optionsPanel.SetActive(false);
    }

    void MakeVolumeSlider(RectTransform parent)
    {
        var go = DefaultControls.CreateSlider(new DefaultControls.Resources());
        go.name = "VolumeSlider";
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        Center(rt, new Vector2(0f, -40f), new Vector2(520f, 44f));

        var slider = go.GetComponent<Slider>();
        slider.minValue = 0f; slider.maxValue = 1f; slider.wholeNumbers = false;
        slider.SetValueWithoutNotify(AudioListener.volume);
        slider.onValueChanged.AddListener(v => AudioListener.volume = v);
        slider.navigation = new Navigation { mode = Navigation.Mode.None };

        foreach (var img in go.GetComponentsInChildren<Image>())
        {
            if (img.name == "Background") img.color = new Color(0.12f, 0.15f, 0.30f);
            else if (img.name == "Fill") img.color = Cyan;
            else if (img.name == "Handle") img.color = Color.white;
        }
        if (slider.handleRect) slider.handleRect.sizeDelta = new Vector2(40f, 0f);
    }

    // ---------- Petits outils ----------
    static RectTransform NewRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }

    static void Center(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static TextMeshProUGUI Label(Transform parent, string text, float size, Color color)
    {
        var rt = NewRect("Text", parent);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = size; t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        return t;
    }

    Button MakeButton(Transform parent, string label, Vector2 size, UnityAction onClick, float fontSize = 48f)
    {
        var rt = NewRect(label + "_Button", parent);
        rt.sizeDelta = size;
        var img = rt.gameObject.AddComponent<Image>();
        img.color = Cyan;
        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        var cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1f, 0.95f, 0.65f);
        cb.pressedColor = new Color(0.7f, 0.7f, 0.7f);
        btn.colors = cb;
        btn.navigation = new Navigation { mode = Navigation.Mode.None };   // Espace ne "reclique" pas
        var le = rt.gameObject.AddComponent<LayoutElement>();
        le.preferredWidth = size.x; le.preferredHeight = size.y;

        var t = Label(rt, label, fontSize, Navy);
        t.fontStyle = FontStyles.Bold;
        Stretch(t.rectTransform);

        btn.onClick.AddListener(() => { if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null); });
        btn.onClick.AddListener(onClick);
        return btn;
    }
}

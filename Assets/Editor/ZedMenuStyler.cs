using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// ZED-LAB > Appliquer le style au menu principal
// Applique le fond, le logo et les boutons illustrés sur ta scène de menu (objets nommés comme dans ta Hierarchy :
// Canvas / Background / Title / MainButtons / StartButton / OptionsButton / QuitButton / BackButton).
public static class ZedMenuStyler
{
    static readonly Color Navy = new Color32(0x1B, 0x2A, 0x49, 255);

    static Sprite Sp(string name)
    {
        foreach (var guid in AssetDatabase.FindAssets(name + " t:Sprite"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.Contains("/ZedMenu/") && System.IO.Path.GetFileNameWithoutExtension(path) == name)
                return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        return null;
    }

    static TMP_FontAsset FindFont()
    {
        var guids = AssetDatabase.FindAssets("TitanOne t:TMP_FontAsset");
        if (guids.Length == 0) return null;
        return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
    }

    static Button FindButton(Canvas canvas, string name)
    {
        foreach (var b in canvas.GetComponentsInChildren<Button>(true))
            if (b.name == name) return b;
        return null;
    }

    [MenuItem("ZED-LAB/Appliquer le style au menu principal")]
    public static void Apply()
    {
#if UNITY_2023_1_OR_NEWER
        var canvas = Object.FindFirstObjectByType<Canvas>();
#else
        var canvas = Object.FindObjectOfType<Canvas>();
#endif
        if (canvas == null) { EditorUtility.DisplayDialog("ZED-LAB", "Aucun Canvas dans la scène ouverte. Ouvre ta scène de menu.", "OK"); return; }
        var bg = Sp("Bg_MainMenu"); var logo = Sp("Logo_ZedLab");
        if (bg == null || logo == null)
        {
            EditorUtility.DisplayDialog("ZED-LAB", "Images introuvables. Le dossier ZedMenu doit être dans Assets (ex. Assets/UI/ZedMenu).", "OK");
            return;
        }

        // Échelle du Canvas
        var scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        // Fond
        var bgT = canvas.transform.Find("Background");
        if (bgT != null)
        {
            var img = bgT.GetComponent<Image>();
            if (img == null) img = bgT.gameObject.AddComponent<Image>();
            img.sprite = bg; img.type = Image.Type.Simple; img.color = Color.white; img.preserveAspect = false;
            img.raycastTarget = false;
            var rt = (RectTransform)bgT;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            rt.localScale = Vector3.one;
            bgT.SetAsFirstSibling();
        }

        // Titre : l'ancien texte est désactivé, un logo image le remplace
        var oldTitle = canvas.transform.Find("Title");
        if (oldTitle != null) oldTitle.gameObject.SetActive(false);
        var tl = canvas.transform.Find("TitleLogo");
        if (tl == null)
        {
            var go = new GameObject("TitleLogo", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(canvas.transform, false);
            tl = go.transform;
        }
        var limg = tl.GetComponent<Image>();
        limg.sprite = logo; limg.preserveAspect = true; limg.raycastTarget = false; limg.color = Color.white;
        var lrt = (RectTransform)tl;
        lrt.anchorMin = new Vector2(0.5f, 1f); lrt.anchorMax = new Vector2(0.5f, 1f); lrt.pivot = new Vector2(0.5f, 1f);
        lrt.anchoredPosition = new Vector2(0f, -40f);
        lrt.sizeDelta = new Vector2(1000f, 1000f * logo.rect.height / logo.rect.width);
        lrt.localScale = Vector3.one;
        tl.SetSiblingIndex(1);

        // Zone des boutons
        var mb = canvas.transform.Find("MainButtons");
        if (mb != null)
        {
            var rt = (RectTransform)mb;
            rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f); rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, -150f);
            rt.sizeDelta = new Vector2(600f, 460f);
            rt.localScale = Vector3.one;
            var v = mb.GetComponent<VerticalLayoutGroup>();
            if (v == null) v = mb.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = 28f; v.childAlignment = TextAnchor.MiddleCenter;
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = false; v.childForceExpandHeight = false;
        }

        // Boutons
        var font = FindFont();
        StyleButton(FindButton(canvas, "StartButton"), "Yellow", "Start Game", Navy, font, false);
        StyleButton(FindButton(canvas, "OptionsButton"), "Blue", "Options", Color.white, font, false);
        StyleButton(FindButton(canvas, "QuitButton"), "Red", "Quit Game", Color.white, font, false);
        StyleButton(FindButton(canvas, "BackButton"), "Blue", "Back", Color.white, font, true);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        string msg = "Style appliqué ! Enregistre la scène (Ctrl+S).";
        if (font == null) msg += "\n\nPolice Titan One introuvable : crée d'abord son Font Asset TextMeshPro (voir LISEZ-MOI), puis relance cette commande.";
        EditorUtility.DisplayDialog("ZED-LAB", msg, "OK");
    }

    static void StyleButton(Button b, string color, string label, Color textColor, TMP_FontAsset font, bool setSize)
    {
        if (b == null) return;
        var normal = Sp("Btn_" + color + "_normal");
        if (normal == null) return;
        var img = b.GetComponent<Image>();
        img.sprite = normal; img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 2f; img.color = Color.white;
        b.targetGraphic = img;
        b.transition = Selectable.Transition.SpriteSwap;
        var ss = new SpriteState();
        ss.highlightedSprite = Sp("Btn_" + color + "_hover");
        ss.selectedSprite = Sp("Btn_" + color + "_hover");
        ss.pressedSprite = Sp("Btn_" + color + "_pressed");
        ss.disabledSprite = normal;
        b.spriteState = ss;

        var rt = (RectTransform)b.transform;
        rt.localScale = Vector3.one;
        if (setSize) rt.sizeDelta = new Vector2(420f, 100f);
        var le = b.GetComponent<LayoutElement>();
        if (le == null) le = b.gameObject.AddComponent<LayoutElement>();
        le.preferredWidth = 560f; le.preferredHeight = 120f;

        var tmp = b.GetComponentInChildren<TMP_Text>(true);
        if (tmp != null)
        {
            tmp.text = label;
            tmp.fontSize = 58f;
            tmp.enableAutoSizing = false;
            tmp.color = textColor;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            if (font != null) tmp.font = font;
            var trt = tmp.rectTransform;
            trt.localScale = Vector3.one;
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(0f, 14f); trt.offsetMax = Vector2.zero;
        }
        EditorUtility.SetDirty(b);
    }
}

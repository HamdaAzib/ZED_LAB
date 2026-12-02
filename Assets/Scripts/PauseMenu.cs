using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// A mettre sur un objet vide "PauseManager" (actif, à la racine de la Hierarchy).
// Menu pause : Continue / Options / Quit Game. La touche Échap ouvre et ferme la pause.
// Cette version répare automatiquement les erreurs les plus courantes :
//  - champs vides (elle cherche PausePanel, PauseButtons, OptionsPanel par leur nom),
//  - panneau placé dans un parent désactivé,
//  - Canvas trop bas, CanvasGroup transparent, panneau de taille nulle.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;      // le panneau complet (fond + titre + boutons)
    [SerializeField] GameObject pauseButtons;    // l'objet qui contient Continue / Options / Quit
    [SerializeField] GameObject optionsPanel;    // le panneau des options (inactif au départ)
    [SerializeField] Slider volumeSlider;        // optionnel : pour afficher le volume actuel

    public bool IsPaused { get; private set; }

    void Start()
    {
        Time.timeScale = 1f;
        EnsureReferences();
        if (pausePanel) pausePanel.SetActive(false);
        if (optionsPanel) optionsPanel.SetActive(false);
        if (!volumeSlider) volumeSlider = FindByName("VolumeSlider") ? FindByName("VolumeSlider").GetComponent<Slider>() : null;
        if (volumeSlider) volumeSlider.SetValueWithoutNotify(AudioListener.volume);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (!IsPaused) Pause();
            else if (optionsPanel && optionsPanel.activeSelf) CloseOptions();
            else Resume();
        }
    }

    public void Pause()
    {
        ClearSelection();
        EnsureReferences();
        IsPaused = true;
        Time.timeScale = 0f;

        if (!pausePanel)
        {
            Debug.LogError("[PauseMenu] Aucun objet nommé 'PausePanel' trouvé : le menu ne peut pas s'afficher. " +
                           "Glisse ton panneau dans le champ 'Pause Panel' de PauseManager.");
            return;
        }

        Show(pausePanel);
        if (pauseButtons) pauseButtons.SetActive(true);
        if (optionsPanel) optionsPanel.SetActive(false);
    }

    public void Resume()
    {
        ClearSelection();
        IsPaused = false;
        Time.timeScale = 1f;
        if (pausePanel) pausePanel.SetActive(false);
        if (optionsPanel) optionsPanel.SetActive(false);
    }

    public void OpenOptions()
    {
        if (pauseButtons) pauseButtons.SetActive(false);
        if (optionsPanel) optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        if (optionsPanel) optionsPanel.SetActive(false);
        if (pauseButtons) pauseButtons.SetActive(true);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
    }

    // Même comportement que le menu principal : ferme le jeu (arrête le Play dans l'éditeur)
    public void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Variante : retourner au menu principal (scène à l'index 0 du Build)
    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    // ---------- Réparations automatiques ----------

    void EnsureReferences()
    {
        if (!pausePanel) pausePanel = FindByName("PausePanel");
        if (!pauseButtons) pauseButtons = FindByName("PauseButtons");
        if (!optionsPanel) optionsPanel = FindByName("OptionsPanel");
    }

    static GameObject FindByName(string objectName)
    {
        foreach (var t in FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == objectName && t.gameObject.scene.IsValid()) return t.gameObject;
        return null;
    }

    // Affiche le panneau, quoi qu'il arrive autour
    static void Show(GameObject panel)
    {
        // 1) Active tous les parents (un parent désactivé cache tout)
        for (var t = panel.transform.parent; t != null; t = t.parent) t.gameObject.SetActive(true);
        panel.SetActive(true);

        // 2) Canvas actif et au premier plan
        var canvas = panel.GetComponentInParent<Canvas>();
        if (canvas)
        {
            canvas.enabled = true;
            canvas.overrideSorting = true;
            canvas.sortingOrder = Mathf.Max(canvas.sortingOrder, 100);
        }

        // 3) CanvasGroup transparent ou non interactif
        foreach (var cg in panel.GetComponentsInParent<CanvasGroup>())
        {
            cg.alpha = 1f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
        }

        // 4) Au-dessus du bouton pause
        panel.transform.SetAsLastSibling();

        // 5) Taille nulle : on étire sur tout l'écran
        var rt = panel.GetComponent<RectTransform>();
        if (rt != null)
        {
            Canvas.ForceUpdateCanvases();
            if (rt.rect.width < 10f || rt.rect.height < 10f)
            {
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }
        }

        // 6) Echelle à zéro (arrive après une animation ou une erreur)
        if (panel.transform.localScale.sqrMagnitude < 0.0001f) panel.transform.localScale = Vector3.one;
    }

    // Évite que la touche Espace (saut) "reclique" sur le dernier bouton utilisé
    void ClearSelection()
    {
        if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null);
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}

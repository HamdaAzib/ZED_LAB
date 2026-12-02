using UnityEngine;
using UnityEngine.InputSystem;

// Mission "réparer" : le joueur reste appuyé sur E dans la zone (le trigger de cet objet).
// Peut exiger un objet de l'inventaire (extincteur, échantillons...).
// Option difficile : la réparation recule si le joueur se fait toucher.
// Les dégâts sont gérés à part (HazardZone, LightningStrike...).
[RequireComponent(typeof(Collider2D))]
public class Repairable : Mission
{
    [Header("Réglages")]
    [SerializeField] float holdTime = 2f;          // secondes à maintenir E (augmente avec les niveaux)

    [Header("Objet requis (optionnel)")]
    [SerializeField] string requiredItemId = "";   // ex : "extincteur" (vide = aucun objet nécessaire)
    [SerializeField] string requiredItemLabel = "";// ex : "l'extincteur" (affiché au joueur)

    [Header("Difficulté (optionnel)")]
    [SerializeField] bool interruptedByDamage = false; // si le joueur est blessé, la barre recule vite

    [Header("Visuels")]
    [SerializeField] GameObject brokenVisual;      // dessin "cassé"
    [SerializeField] GameObject fixedVisual;       // dessin "réparé" (peut rester vide)
    [SerializeField] Transform progressBar;        // objet "Barre" dont l'échelle X va de 0 à 1
    [SerializeField] GameObject hint;              // petit texte "E"

    public bool IsFixed { get; private set; }
    public override bool IsDone => IsFixed;

    bool playerInside;
    bool wasHurt;
    float progress;
    PlayerHealth playerHealth;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        if (fixedVisual) fixedVisual.SetActive(false);
        if (hint) hint.SetActive(false);
        SetBar(0f);
        playerHealth = FindFirstObjectByType<PlayerHealth>();
    }

    void Update()
    {
        if (IsFixed) return;

        bool canRepair = Inventory.Has(requiredItemId);
        bool hurt = interruptedByDamage && playerHealth != null && Time.time - playerHealth.LastDamageTime < 0.25f;

        if (hurt && !wasHurt && progress > 0.05f)
            ObstacleManager.Instance?.Notify("Réparation interrompue !", 1.5f);
        wasHurt = hurt;

        if (hint) hint.SetActive(playerInside && canRepair);

        bool holding = playerInside && canRepair && !hurt && Keyboard.current != null && Keyboard.current.eKey.isPressed;

        if (holding) progress += Time.deltaTime / holdTime;
        else if (hurt) progress = Mathf.Max(0f, progress - Time.deltaTime * 1.5f);
        else progress = Mathf.Max(0f, progress - Time.deltaTime * 0.5f);

        SetBar(progress);
        if (progress >= 1f) Fix();
    }

    void SetBar(float p)
    {
        if (!progressBar) return;
        progressBar.gameObject.SetActive(p > 0.01f);
        var s = progressBar.localScale;
        s.x = Mathf.Clamp01(p);
        progressBar.localScale = s;
    }

    void Fix()
    {
        IsFixed = true;
        if (brokenVisual) brokenVisual.SetActive(false);
        if (fixedVisual) fixedVisual.SetActive(true);
        if (hint) hint.SetActive(false);
        SetBar(0f);
        ObstacleManager.Instance?.Notify("Terminé : " + missionTitle);
        ObstacleManager.Instance?.Refresh();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || IsFixed) return;
        playerInside = true;
        if (!Inventory.Has(requiredItemId))
            ObstacleManager.Instance?.Notify("Il te faut " + requiredItemLabel + " !");
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInside = false;
        if (hint) hint.SetActive(false);
    }
}

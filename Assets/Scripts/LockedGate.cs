using UnityEngine;
using UnityEngine.InputSystem;

// Porte de sécurité verrouillée : une barrière solide qui bloque le passage tant que le joueur
// n'a pas l'objet requis (ex : "fusible") et n'a pas appuyé sur E devant la porte.
// Structure : objet parent (ce script + Box Collider 2D trigger = zone d'interaction),
// enfant "Barriere" (sprite + Box Collider 2D NON trigger = mur).
[RequireComponent(typeof(Collider2D))]
public class LockedGate : Mission
{
    [Header("Objet requis")]
    [SerializeField] string requiredItemId = "fusible";
    [SerializeField] string requiredItemLabel = "le fusible";

    [Header("Visuels")]
    [SerializeField] GameObject closedBarrier;   // enfant : sprite + collider solide (disparaît à l'ouverture)
    [SerializeField] GameObject openVisual;      // optionnel : dessin de la porte ouverte
    [SerializeField] GameObject hint;            // petit texte "E"

    bool playerInside;
    bool open;

    public override bool IsDone => open;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        if (hint) hint.SetActive(false);
        if (openVisual) openVisual.SetActive(false);
    }

    void Update()
    {
        if (open) return;

        bool hasItem = Inventory.Has(requiredItemId);
        if (hint) hint.SetActive(playerInside && hasItem);

        if (playerInside && hasItem && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            Open();
    }

    void Open()
    {
        open = true;
        if (closedBarrier) closedBarrier.SetActive(false);
        if (openVisual) openVisual.SetActive(true);
        if (hint) hint.SetActive(false);
        ObstacleManager.Instance?.Notify("Porte de sécurité ouverte !");
        ObstacleManager.Instance?.Refresh();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || open) return;
        playerInside = true;
        if (!Inventory.Has(requiredItemId))
            ObstacleManager.Instance?.Notify("Porte verrouillée : il te faut " + requiredItemLabel + " !");
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = false;
    }
}

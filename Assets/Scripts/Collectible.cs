using UnityEngine;

// Objet à ramasser en le touchant : outil (extincteur), échantillon, bonus de temps...
[RequireComponent(typeof(Collider2D))]
public class Collectible : MonoBehaviour
{
    [Header("Objet de l'inventaire (optionnel)")]
    [SerializeField] string itemId = "";        // ex : "extincteur" (vide pour un simple échantillon)
    [SerializeField] string itemLabel = "";     // ex : "Extincteur"

    [Header("Bonus (optionnel)")]
    [SerializeField] float bonusSeconds = 0f;   // temps ajouté au chronomètre
    [SerializeField] float healAmount = 0f;     // points de vie rendus (trousse de soin)

    [Header("Message")]
    [SerializeField] string pickupMessage = "Échantillon récupéré !";   // affiché pour un objet sans nom ni bonus

    [Header("Animation")]
    [SerializeField] float bobHeight = 0.12f;
    [SerializeField] float bobSpeed = 3f;

    public bool Collected { get; private set; }

    Vector3 startPos;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (Collected) return;
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (Collected || !other.CompareTag("Player")) return;
        Collected = true;

        var manager = ObstacleManager.Instance;
        Inventory.Add(itemId, itemLabel);

        if (bonusSeconds > 0f)
        {
            manager?.AddTime(bonusSeconds);
            manager?.Notify("+" + Mathf.RoundToInt(bonusSeconds) + " secondes !");
        }
        else if (healAmount > 0f)
        {
            var health = other.GetComponentInParent<PlayerHealth>();
            if (health) health.Heal(healAmount);
            manager?.Notify("+" + Mathf.RoundToInt(healAmount) + " points de vie !");
        }
        else if (!string.IsNullOrEmpty(itemLabel))
        {
            manager?.Notify("Objet obtenu : " + itemLabel);
        }
        else
        {
            manager?.Notify(pickupMessage);
        }

        gameObject.SetActive(false);
        manager?.Refresh();
    }
}

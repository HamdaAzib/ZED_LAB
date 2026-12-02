using UnityEngine;

// A mettre sur un enfant "Danger" de l'obstacle, avec un Box Collider 2D (Is Trigger).
// Tant que l'obstacle n'est pas réparé, le joueur qui reste dans cette zone perd de la vie.
// Option : un objet de l'inventaire (masque à gaz...) réduit les dégâts.
[RequireComponent(typeof(Collider2D))]
public class HazardZone : MonoBehaviour
{
    [SerializeField] Repairable linkedObstacle;    // l'obstacle parent (Repairable)
    [SerializeField] float damagePerSecond = 20f;  // augmente avec les niveaux

    [Header("Protection (optionnel)")]
    [SerializeField] string protectionItemId = ""; // ex : "masque_gaz" (vide = aucune protection)
    [SerializeField, Range(0f, 1f)] float protectedMultiplier = 0.3f; // 0.3 = 70 % de dégâts en moins

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (linkedObstacle != null && linkedObstacle.IsFixed) return;
        if (!other.CompareTag("Player")) return;

        float dmg = damagePerSecond * Time.deltaTime;
        if (!string.IsNullOrEmpty(protectionItemId) && Inventory.Has(protectionItemId))
            dmg *= protectedMultiplier;

        var health = other.GetComponentInParent<PlayerHealth>();
        if (health != null) health.TakeDamage(dmg);
    }
}

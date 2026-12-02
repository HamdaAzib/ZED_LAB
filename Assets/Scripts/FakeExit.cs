using UnityEngine;

// Fausse sortie : une porte qui a l'air ouverte mais qui est un PIÈGE.
// Au contact : dégâts, la contamination accélère un moment, et la porte se referme.
[RequireComponent(typeof(Collider2D))]
public class FakeExit : MonoBehaviour
{
    [SerializeField] float damage = 25f;
    [SerializeField] float boostMultiplier = 2f;     // accélération de la contamination
    [SerializeField] float boostSeconds = 8f;
    [SerializeField] SpriteRenderer visual;          // le dessin de la porte
    [SerializeField] Sprite trapSprite;              // dessin après le piège (porte fermée rouge)

    bool used;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used || !other.CompareTag("Player")) return;
        used = true;

        var health = other.GetComponentInParent<PlayerHealth>();
        if (health) health.TakeDamage(damage);
        AdvancingHazard.Instance?.Boost(boostMultiplier, boostSeconds);
        ObstacleManager.Instance?.Notify("PIÈGE ! Ce n'était pas la vraie sortie !", 3.5f);

        if (visual)
        {
            if (trapSprite) visual.sprite = trapSprite;
            else visual.color = new Color(1f, 0.3f, 0.3f);
        }
    }
}

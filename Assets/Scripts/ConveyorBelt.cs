using UnityEngine;

// Tapis roulant : pousse le joueur dans une direction et change de sens régulièrement
// (avec un clignotement d'avertissement avant l'inversion).
// A mettre sur un objet avec un Box Collider 2D (Is Trigger) posé sur le sol.
[RequireComponent(typeof(Collider2D))]
public class ConveyorBelt : MonoBehaviour
{
    [SerializeField] float speed = 2.5f;           // vitesse de poussée (unités / seconde)
    [SerializeField] float reverseEvery = 5f;      // secondes entre deux inversions
    [SerializeField] float warnTime = 0.8f;        // clignotement avant l'inversion
    [SerializeField] int startDirection = 1;       // 1 = vers la droite, -1 = vers la gauche
    [SerializeField] float startOffset = 0f;       // décale le premier changement de sens
    [SerializeField] SpriteRenderer arrows;        // dessin du tapis (retourné selon le sens)

    int dir;
    float timer;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Awake()
    {
        dir = startDirection >= 0 ? 1 : -1;
        timer = Mathf.Max(0.5f, reverseEvery - startOffset);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            dir = -dir;
            timer = reverseEvery;
        }

        if (arrows)
        {
            arrows.flipX = dir < 0;
            var c = arrows.color;
            c.a = (timer < warnTime && Mathf.Sin(Time.time * 30f) > 0f) ? 0.3f : 1f;
            arrows.color = c;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        var rb = other.attachedRigidbody;
        if (rb == null) return;
        rb.position = rb.position + new Vector2(dir * speed * Time.fixedDeltaTime, 0f);
    }
}

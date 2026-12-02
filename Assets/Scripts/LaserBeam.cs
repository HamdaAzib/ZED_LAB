using UnityEngine;

// Laser qui s'allume et s'éteint en boucle. A mettre sur un objet avec un Box Collider 2D (Is Trigger)
// et un SpriteRenderer (un Square rouge, étiré en hauteur). Le joueur doit passer pendant qu'il est éteint.
[RequireComponent(typeof(Collider2D))]
public class LaserBeam : MonoBehaviour
{
    [SerializeField] float offTime = 2.5f;       // éteint (on peut passer)
    [SerializeField] float warnTime = 0.7f;      // avertissement (clignote, sans danger)
    [SerializeField] float onTime = 1.8f;        // allumé (dangereux)
    [SerializeField] float startOffset = 0f;     // décale le cycle pour désynchroniser plusieurs lasers
    [SerializeField] float damagePerSecond = 60f;

    Collider2D col;
    SpriteRenderer sr;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Awake()
    {
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
        if (!sr) sr = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        float cycle = offTime + warnTime + onTime;
        float p = (Time.time + startOffset) % cycle;

        if (p < offTime)
        {
            SetBeam(false, 0f);
        }
        else if (p < offTime + warnTime)
        {
            float blink = Mathf.Sin(Time.time * 30f) > 0f ? 0.35f : 0.1f;
            SetBeam(false, blink);
        }
        else
        {
            SetBeam(true, 1f);
        }
    }

    void SetBeam(bool dangerous, float alpha)
    {
        col.enabled = dangerous;
        if (!sr) return;
        var c = sr.color;
        c.a = alpha;
        sr.color = c;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        var health = other.GetComponentInParent<PlayerHealth>();
        if (health) health.TakeDamage(damagePerSecond * Time.deltaTime);
    }
}

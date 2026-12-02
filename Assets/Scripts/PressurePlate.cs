using UnityEngine;

// Plaque de pression colorée, enfant d'un objet PlateSequence.
// Elle s'allume pendant la démonstration de la séquence, et signale au parent quand le joueur marche dessus.
[RequireComponent(typeof(Collider2D))]
public class PressurePlate : MonoBehaviour
{
    [SerializeField] int id = 0;                    // 0, 1, 2, 3... (un numéro différent par plaque)
    [SerializeField] Color color = Color.red;       // couleur de la plaque
    [SerializeField] SpriteRenderer lamp;           // le dessin de la plaque (teinté par le script)

    PlateSequence sequence;
    float flashUntil;

    public int Id => id;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Awake()
    {
        sequence = GetComponentInParent<PlateSequence>();
        if (!lamp) lamp = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (!lamp) return;
        bool lit = Time.time < flashUntil;
        lamp.color = lit
            ? Color.Lerp(color, Color.white, 0.4f)
            : new Color(color.r * 0.4f, color.g * 0.4f, color.b * 0.4f, 1f);
    }

    public void Flash(float duration)
    {
        flashUntil = Time.time + duration;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) sequence?.Step(this);
    }
}

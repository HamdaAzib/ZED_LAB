using UnityEngine;
using UnityEngine.InputSystem;

// Une vanne à fermer en appuyant UNE FOIS sur E. A mettre sur un enfant de l'objet ValveSequence.
[RequireComponent(typeof(Collider2D))]
public class Valve : MonoBehaviour
{
    [SerializeField] int number = 1;              // ordre dans lequel il faut la fermer (1, 2, 3...)
    [SerializeField] GameObject openVisual;       // dessin vanne ouverte (rouge)
    [SerializeField] GameObject closedVisual;     // dessin vanne fermée (verte)
    [SerializeField] GameObject hint;             // petit texte "E"

    public int Number => number;
    public bool IsClosed { get; private set; }

    ValveSequence sequence;
    bool playerInside;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Awake()
    {
        sequence = GetComponentInParent<ValveSequence>();
    }

    void Start()
    {
        SetClosed(false);
        if (hint) hint.SetActive(false);
    }

    void Update()
    {
        if (hint) hint.SetActive(playerInside && !IsClosed);
        if (!playerInside || IsClosed) return;
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            sequence?.Press(this);
    }

    public void SetClosed(bool closed)
    {
        IsClosed = closed;
        if (openVisual) openVisual.SetActive(!closed);
        if (closedVisual) closedVisual.SetActive(closed);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = false;
    }
}

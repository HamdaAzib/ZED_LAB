using UnityEngine;
using UnityEngine.InputSystem;

// Un levier à tirer en appuyant sur E. A mettre sur un enfant de l'objet TimedLevers.
[RequireComponent(typeof(Collider2D))]
public class Lever : MonoBehaviour
{
    [SerializeField] int number = 1;              // 1 = premier levier, 2 = second levier
    [SerializeField] GameObject offVisual;        // levier désactivé
    [SerializeField] GameObject onVisual;         // levier activé
    [SerializeField] GameObject hint;             // petit texte "E"

    public int Number => number;
    public bool IsOn { get; private set; }

    TimedLevers owner;
    bool inside;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Awake()
    {
        owner = GetComponentInParent<TimedLevers>();
    }

    void Start()
    {
        SetOn(false);
        if (hint) hint.SetActive(false);
    }

    void Update()
    {
        if (hint) hint.SetActive(inside && !IsOn);
        if (!inside || IsOn) return;
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            owner?.Pull(this);
    }

    public void SetOn(bool on)
    {
        IsOn = on;
        if (offVisual) offVisual.SetActive(!on);
        if (onVisual) onVisual.SetActive(on);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) inside = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) inside = false;
    }
}

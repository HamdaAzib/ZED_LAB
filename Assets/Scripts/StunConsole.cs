using UnityEngine;
using UnityEngine.InputSystem;

// Console de brouillage : appuyer sur E neutralise tous les robots (Patroller) pendant quelques secondes,
// puis la console se recharge. A mettre sur un objet avec un Box Collider 2D (Is Trigger).
[RequireComponent(typeof(Collider2D))]
public class StunConsole : MonoBehaviour
{
    [SerializeField] float stunSeconds = 8f;
    [SerializeField] float cooldown = 14f;           // délai avant la prochaine utilisation
    [SerializeField] GameObject hint;                // petit texte "E"
    [SerializeField] SpriteRenderer indicator;       // optionnel : voyant (vert = prête, rouge = recharge)

    bool playerInside;
    float readyAt;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        if (hint) hint.SetActive(false);
        SetIndicator(true);
    }

    void Update()
    {
        bool ready = Time.time >= readyAt;
        if (hint) hint.SetActive(playerInside && ready);
        SetIndicator(ready);

        if (!playerInside || Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;

        if (ready)
        {
            Patroller.StunAll(stunSeconds);
            readyAt = Time.time + cooldown;
            ObstacleManager.Instance?.Notify("Robots neutralisés pendant " + Mathf.RoundToInt(stunSeconds) + " s !");
        }
        else
        {
            ObstacleManager.Instance?.Notify("Console en recharge : " + Mathf.CeilToInt(readyAt - Time.time) + " s", 1.5f);
        }
    }

    void SetIndicator(bool ready)
    {
        if (indicator) indicator.color = ready ? new Color(0.3f, 1f, 0.5f) : new Color(1f, 0.3f, 0.3f);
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

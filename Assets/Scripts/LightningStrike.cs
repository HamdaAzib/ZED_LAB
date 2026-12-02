using UnityEngine;

// Foudre qui s'abat à intervalle régulier autour d'un obstacle (ex : le réacteur).
// 1) un éclair clignote à l'endroit visé (avertissement), 2) il frappe et blesse le joueur s'il y est encore.
// Une fois l'obstacle lié réparé, la foudre s'arrête.
public class LightningStrike : MonoBehaviour
{
    [SerializeField] Repairable linkedObstacle;
    [SerializeField] Transform bolt;               // enfant avec le SpriteRenderer de l'éclair
    [SerializeField] float halfRange = 2.2f;       // la foudre tombe à +/- cette distance du centre de cet objet
    [SerializeField] float interval = 3f;          // pause entre deux frappes
    [SerializeField] float warnTime = 0.9f;        // durée de l'avertissement (temps pour s'écarter)
    [SerializeField] float flashTime = 0.25f;
    [SerializeField] float width = 0.9f;           // largeur de la zone touchée
    [SerializeField] float damage = 25f;
    [SerializeField, Range(0f, 1f)] float aimAtPlayer = 0.5f; // chance de viser le joueur

    enum Phase { Wait, Warn, Flash }
    Phase phase = Phase.Wait;
    float t;
    float targetX;
    SpriteRenderer sr;
    Transform player;
    PlayerHealth health;

    void Start()
    {
        if (bolt) sr = bolt.GetComponentInChildren<SpriteRenderer>();
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) { player = p.transform; health = p.GetComponent<PlayerHealth>(); }
        t = interval * 0.5f;
        SetAlpha(0f);
    }

    void Update()
    {
        if (linkedObstacle != null && linkedObstacle.IsFixed)
        {
            SetAlpha(0f);
            enabled = false;
            return;
        }

        t -= Time.deltaTime;

        switch (phase)
        {
            case Phase.Wait:
                if (t <= 0f) StartWarning();
                break;

            case Phase.Warn:
                SetAlpha(Mathf.Sin(Time.time * 30f) > 0f ? 0.55f : 0.15f);
                if (t <= 0f) Strike();
                break;

            case Phase.Flash:
                if (t <= 0f)
                {
                    SetAlpha(0f);
                    phase = Phase.Wait;
                    t = interval;
                }
                break;
        }
    }

    void StartWarning()
    {
        float cx = transform.position.x;
        targetX = cx + Random.Range(-halfRange, halfRange);
        if (player != null && Random.value < aimAtPlayer)
            targetX = player.position.x + Random.Range(-0.5f, 0.5f);
        targetX = Mathf.Clamp(targetX, cx - halfRange, cx + halfRange);

        if (bolt)
        {
            var pos = bolt.position;
            pos.x = targetX;
            bolt.position = pos;
        }
        phase = Phase.Warn;
        t = warnTime;
    }

    void Strike()
    {
        SetAlpha(1f);
        phase = Phase.Flash;
        t = flashTime;

        if (player != null && health != null && Mathf.Abs(player.position.x - targetX) < width * 0.5f + 0.375f)
            health.TakeDamage(damage);
    }

    void SetAlpha(float a)
    {
        if (!sr) return;
        var c = sr.color;
        c.a = a;
        sr.color = c;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position + Vector3.left * halfRange, transform.position + Vector3.right * halfRange);
    }
}

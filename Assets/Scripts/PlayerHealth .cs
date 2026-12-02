using UnityEngine;

// A mettre sur l'objet Player (celui qui a le Rigidbody2D et le tag Player).
// Gère la vie, un clignotement rouge, la régénération et le retour au départ à 0 PV.
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] float maxHealth = 100f;
    [SerializeField] float regenPerSecond = 8f;    // 0 pour désactiver (utile aux niveaux difficiles)
    [SerializeField] float regenDelay = 2f;        // secondes sans dégâts avant la régénération

    float health;
    float lastDamageTime = -100f;
    Vector3 startPosition;
    Rigidbody2D rb;
    SpriteRenderer[] sprites;

    public static event System.Action Respawned;   // déclenché quand Dexter est renvoyé au départ
    public float Health => health;
    public float LastDamageTime => lastDamageTime;   // utilisé par Repairable (réparation interrompue)

    void Awake()
    {
        health = maxHealth;
        startPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
        sprites = GetComponentsInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (Time.time - lastDamageTime > regenDelay && health < maxHealth)
            health = Mathf.Min(maxHealth, health + regenPerSecond * Time.deltaTime);

        bool hurt = Time.time - lastDamageTime < 0.15f;
        foreach (var s in sprites)
            if (s) s.color = hurt ? new Color(1f, 0.4f, 0.4f) : Color.white;
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        lastDamageTime = Time.time;
        if (health <= 0f) Respawn();
    }

    public void Heal(float amount)
    {
        health = Mathf.Min(maxHealth, health + amount);
    }

    void Respawn()
    {
        health = maxHealth;
        transform.position = startPosition;
        if (rb) rb.linearVelocity = Vector2.zero;
        Debug.Log("Dexter est retourné au départ.");
        Respawned?.Invoke();
    }

    // Barre de vie simple en haut à gauche (aucune configuration d'UI nécessaire)
    void OnGUI()
    {
        if (Time.timeScale == 0f) return;   // masqué pendant la pause
        float w = 260f, h = 22f, x = 20f, y = 20f;
        GUI.color = new Color(0.1f, 0.12f, 0.2f, 0.9f);
        GUI.DrawTexture(new Rect(x - 3, y - 3, w + 6, h + 6), Texture2D.whiteTexture);
        GUI.color = Color.Lerp(new Color(0.9f, 0.2f, 0.2f), new Color(0.2f, 0.85f, 0.4f), health / maxHealth);
        GUI.DrawTexture(new Rect(x, y, w * (health / maxHealth), h), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}

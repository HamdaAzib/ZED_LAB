using System.Collections.Generic;
using UnityEngine;

// Robot de patrouille : va et vient autour de sa position de départ et blesse le joueur au contact.
// Il accélère quand le joueur est proche (alerte). Peut être neutralisé par une StunConsole.
// A mettre sur un objet avec un Box Collider 2D (Is Trigger) et un enfant SpriteRenderer.
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Patroller : MonoBehaviour
{
    [Header("Déplacement")]
    [SerializeField] float patrolDistance = 2.5f;        // va et vient de +/- cette distance
    [SerializeField] float speed = 2.2f;
    [SerializeField] float detectionRange = 3.5f;        // en dessous, le robot passe en alerte
    [SerializeField] float alertSpeedMultiplier = 1.8f;

    [Header("Dégâts")]
    [SerializeField] float damage = 20f;
    [SerializeField] float hitCooldown = 1f;             // délai entre deux coups

    [Header("Visuel")]
    [SerializeField] SpriteRenderer visual;              // le dessin (retourné selon la direction)
    [SerializeField] bool spriteFacesRight = true;

    static readonly List<Patroller> all = new List<Patroller>();

    Rigidbody2D rb;
    float startX;
    int dir = 1;
    float stunUntil;
    float lastHit = -100f;
    Transform player;

    public bool IsStunned => Time.time < stunUntil;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        startX = transform.position.x;
        if (!visual) visual = GetComponentInChildren<SpriteRenderer>();
    }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
    }

    void OnEnable() { all.Add(this); }
    void OnDisable() { all.Remove(this); }

    // Appelé par la console : arrête tous les robots pendant N secondes
    public static void StunAll(float seconds)
    {
        foreach (var p in all) p.stunUntil = Time.time + seconds;
    }

    void Update()
    {
        if (visual)
        {
            visual.color = IsStunned ? new Color(0.5f, 0.75f, 1f) : Color.white;
            visual.flipX = spriteFacesRight ? dir < 0 : dir > 0;
        }
    }

    void FixedUpdate()
    {
        if (IsStunned) return;

        float s = speed;
        if (player != null)
        {
            float dx = Mathf.Abs(player.position.x - rb.position.x);
            float dy = Mathf.Abs(player.position.y - rb.position.y);
            if (dx < detectionRange && dy < 1.5f) s *= alertSpeedMultiplier;
        }

        float x = rb.position.x + dir * s * Time.fixedDeltaTime;
        if (x > startX + patrolDistance) { x = startX + patrolDistance; dir = -1; }
        else if (x < startX - patrolDistance) { x = startX - patrolDistance; dir = 1; }
        rb.MovePosition(new Vector2(x, rb.position.y));
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (IsStunned || !other.CompareTag("Player")) return;
        if (Time.time - lastHit < hitCooldown) return;
        lastHit = Time.time;

        var health = other.GetComponentInParent<PlayerHealth>();
        if (health) health.TakeDamage(damage);
    }

    void OnDrawGizmosSelected()
    {
        float cx = Application.isPlaying ? startX : transform.position.x;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(cx - patrolDistance, transform.position.y, 0), new Vector3(cx + patrolDistance, transform.position.y, 0));
    }
}

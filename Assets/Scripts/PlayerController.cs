using System.Collections;
using UnityEngine;

// Le petit scientifique : déplacement, saut, mort, réapparition au checkpoint.
// Fonctionne aussi seul (sans GameManager) pour tester le personnage dans une scène vide.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController I;

    public float speed = 6f;
    public float jumpSpeed = 11.5f;
    public float killY = -9f;          // en dessous de cette hauteur : mort (chute)
    public Transform visual;           // enfant qui porte le dessin (optionnel)

    public BoxCollider2D Col { get; private set; }
    public bool IsDead { get; private set; }

    Rigidbody2D rb;
    float coyote, jumpBuffer, bob;
    int facing = 1;
    Vector3 visualPos, visualScale;
    Vector2 startPos;

    Vector2 Vel
    {
        get
        {
#if UNITY_6000_0_OR_NEWER
            return rb.linearVelocity;
#else
            return rb.velocity;
#endif
        }
        set
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = value;
#else
            rb.velocity = value;
#endif
        }
    }

    void Awake()
    {
        I = this;
        rb = GetComponent<Rigidbody2D>();
        Col = GetComponent<BoxCollider2D>();
        rb.gravityScale = 3f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        var mat = new PhysicsMaterial2D();   // sans friction : ne colle pas aux murs
        mat.friction = 0f; mat.bounciness = 0f;
        rb.sharedMaterial = mat;
        if (visual == null) { var s = GetComponentInChildren<SpriteRenderer>(); if (s != null) visual = s.transform; }
        if (visual == null) visual = transform;
        visualPos = visual.localPosition;
        visualScale = visual.localScale;
    }

    void Start()
    {
        startPos = transform.position;
        if (GameManager.I != null) transform.position = GameManager.checkpoint;
    }

    void OnDestroy() { if (I == this) I = null; }

    void Update()
    {
        if (IsDead || GameManager.paused || GameManager.won) return;

        float x = Inp.Horizontal();
        bool grounded = CheckGround() && Vel.y <= 0.1f;
        coyote = grounded ? 0.1f : coyote - Time.deltaTime;
        jumpBuffer = Inp.JumpDown() ? 0.1f : jumpBuffer - Time.deltaTime;

        Vector2 v = Vel;
        v.x = x * speed;
        if (jumpBuffer > 0f && coyote > 0f)
        {
            v.y = jumpSpeed; jumpBuffer = 0f; coyote = 0f;
            Sfx.Play("jump");
        }
        if (Inp.JumpUp() && v.y > 0f) v.y *= 0.5f;   // saut plus court si on relâche
        Vel = v;

        if (x != 0f) facing = x > 0f ? 1 : -1;
        visual.localScale = new Vector3(Mathf.Abs(visualScale.x) * facing, visualScale.y, visualScale.z);
        if (grounded && x != 0f)
        {
            bob += Time.deltaTime * 14f;
            visual.localPosition = visualPos + Vector3.up * Mathf.Abs(Mathf.Sin(bob)) * 0.06f;
        }
        else visual.localPosition = visualPos;

        if (transform.position.y < killY) Die();
    }

    bool CheckGround()
    {
        Bounds b = Col.bounds;
        Vector2 p = new Vector2(b.center.x, b.min.y - 0.05f);
        var hits = Physics2D.OverlapBoxAll(p, new Vector2(b.size.x * 0.8f, 0.1f), 0f);
        foreach (var h in hits)
            if (h != Col && !h.isTrigger) return true;
        return false;
    }

    // Test de chevauchement 2D avec une zone (danger, clé, porte...). pad > 0 agrandit la zone.
    public bool Touches(Bounds b, float padX = 0f, float padY = 0f)
    {
        Bounds a = Col.bounds;
        return a.min.x < b.max.x + padX && a.max.x > b.min.x - padX &&
               a.min.y < b.max.y + padY && a.max.y > b.min.y - padY;
    }

    public void Die()
    {
        if (IsDead) return;
        IsDead = true;
        Sfx.Play("hurt");
        rb.simulated = false;
        if (visual != transform) visual.localRotation = Quaternion.Euler(0f, 0f, 90f);   // "animation" Death provisoire
        if (GameManager.I != null)
        {
            GameManager.I.LoseLife();
            if (GameManager.gameOver) return;
        }
        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(0.9f);
        Vector2 p = GameManager.I != null ? GameManager.checkpoint : startPos;
        transform.position = p;
        rb.position = p;
        visual.localRotation = Quaternion.identity;
        rb.simulated = true;
        Vel = Vector2.zero;
        IsDead = false;
    }
}

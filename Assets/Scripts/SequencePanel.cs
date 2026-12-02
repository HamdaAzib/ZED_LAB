using UnityEngine;
using UnityEngine.InputSystem;

// Mini-jeu : rétablir le courant en tapant une suite de flèches avant la fin du temps.
// Le joueur s'arrête pendant le mini-jeu. E pour commencer (ou annuler), flèches du clavier pour jouer.
// Une erreur remet la séquence à zéro et inflige des dégâts.
[RequireComponent(typeof(Collider2D))]
public class SequencePanel : Mission
{
    [Header("Mini-jeu")]
    [SerializeField] int sequenceLength = 5;
    [SerializeField] float timeLimit = 9f;         // secondes pour finir
    [SerializeField] float wrongKeyDamage = 8f;
    [SerializeField] float showSeconds = 0f;       // 0 = séquence toujours visible ; sinon elle se cache après N secondes (mémoire)

    [Header("Objet requis (optionnel)")]
    [SerializeField] string requiredItemId = "";    // ex : "cartes" (vide = aucun objet nécessaire)
    [SerializeField] string requiredItemLabel = ""; // ex : "les cartes mémoire"

    [Header("Visuels")]
    [SerializeField] GameObject brokenVisual;
    [SerializeField] GameObject fixedVisual;
    [SerializeField] GameObject hint;

    static readonly string[] arrows = { "↑", "→", "↓", "←" };

    int[] seq;
    int index;
    float timer, startTime;
    bool playerInside, active, done;
    PlayerController controller;
    Rigidbody2D rb;
    PlayerHealth health;
    GUIStyle titleStyle, arrowStyle, infoStyle;

    public override bool IsDone => done;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        if (fixedVisual) fixedVisual.SetActive(false);
        if (hint) hint.SetActive(false);
    }

    void OnDisable()
    {
        if (controller) controller.enabled = true;
    }

    void Update()
    {
        if (done) return;
        var kb = Keyboard.current;
        if (kb == null) return;

        if (!active)
        {
            bool hasItem = Inventory.Has(requiredItemId);
            if (hint) hint.SetActive(playerInside && hasItem);
            if (playerInside && kb.eKey.wasPressedThisFrame)
            {
                if (hasItem) Begin();
                else ObstacleManager.Instance?.Notify("Il te faut " + requiredItemLabel + " !");
            }
            return;
        }

        if (hint) hint.SetActive(false);

        if (!playerInside) { Cancel("Connexion perdue !"); return; }

        timer -= Time.deltaTime;
        if (timer <= 0f) { Cancel("Trop lent ! Recommence."); return; }
        if (kb.eKey.wasPressedThisFrame) { Cancel("Annulé."); return; }

        int pressed = -1;
        if (kb.upArrowKey.wasPressedThisFrame) pressed = 0;
        else if (kb.rightArrowKey.wasPressedThisFrame) pressed = 1;
        else if (kb.downArrowKey.wasPressedThisFrame) pressed = 2;
        else if (kb.leftArrowKey.wasPressedThisFrame) pressed = 3;
        if (pressed < 0) return;

        if (pressed == seq[index])
        {
            index++;
            if (index >= seq.Length) Complete();
        }
        else
        {
            index = 0;
            startTime = Time.time;     // la séquence réapparaît si elle était cachée
            if (health) health.TakeDamage(wrongKeyDamage);
            ObstacleManager.Instance?.Notify("Erreur ! Recommence la séquence.", 1.5f);
        }
    }

    void Begin()
    {
        seq = new int[Mathf.Max(1, sequenceLength)];
        for (int i = 0; i < seq.Length; i++) seq[i] = Random.Range(0, 4);
        index = 0;
        timer = timeLimit;
        startTime = Time.time;
        active = true;
        if (controller)
        {
            controller.enabled = false;           // le joueur ne bouge plus pendant le mini-jeu
            if (rb) rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    void Cancel(string msg)
    {
        active = false;
        if (controller) controller.enabled = true;
        ObstacleManager.Instance?.Notify(msg, 2f);
    }

    void Complete()
    {
        done = true;
        active = false;
        if (controller) controller.enabled = true;
        if (brokenVisual) brokenVisual.SetActive(false);
        if (fixedVisual) fixedVisual.SetActive(true);
        if (hint) hint.SetActive(false);
        ObstacleManager.Instance?.Notify("Courant rétabli !");
        ObstacleManager.Instance?.Refresh();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInside = true;
        controller = other.GetComponentInParent<PlayerController>();
        rb = other.attachedRigidbody;
        health = other.GetComponentInParent<PlayerHealth>();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = false;
    }

    // ---------- Affichage du mini-jeu (aucune configuration d'UI) ----------
    void OnGUI()
    {
        if (!active || seq == null || Time.timeScale == 0f) return;

        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            arrowStyle = new GUIStyle(GUI.skin.label) { fontSize = 76, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            infoStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, alignment = TextAnchor.MiddleCenter };
        }

        float w = Mathf.Max(520f, seq.Length * 120f + 80f), h = 300f;
        var box = new Rect(Screen.width / 2f - w / 2f, Screen.height / 2f - h / 2f - 40f, w, h);
        GUI.color = new Color(0.05f, 0.07f, 0.16f, 0.92f);
        GUI.DrawTexture(box, Texture2D.whiteTexture);
        GUI.color = Color.white;

        titleStyle.normal.textColor = new Color(0.3f, 0.8f, 1f);
        GUI.Label(new Rect(box.x, box.y + 10f, w, 44f), "RÉTABLIS LE COURANT !", titleStyle);

        bool hidden = showSeconds > 0f && Time.time - startTime > showSeconds;
        for (int i = 0; i < seq.Length; i++)
        {
            var cell = new Rect(box.x + 40f + i * 120f, box.y + 70f, 110f, 110f);
            Color c = i < index ? new Color(0.3f, 0.95f, 0.5f) : (i == index ? new Color(1f, 0.85f, 0.2f) : Color.white);
            arrowStyle.normal.textColor = c;
            string s = (hidden && i >= index) ? "?" : arrows[seq[i]];
            GUI.Label(cell, s, arrowStyle);
        }

        // Barre de temps
        var bar = new Rect(box.x + 40f, box.y + 200f, w - 80f, 18f);
        GUI.color = new Color(0.2f, 0.22f, 0.35f);
        GUI.DrawTexture(bar, Texture2D.whiteTexture);
        GUI.color = Color.Lerp(new Color(0.95f, 0.25f, 0.25f), new Color(0.3f, 0.85f, 1f), timer / timeLimit);
        GUI.DrawTexture(new Rect(bar.x, bar.y, bar.width * Mathf.Clamp01(timer / timeLimit), bar.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        infoStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(box.x, box.y + 235f, w, 40f), "Tape les flèches dans l'ordre  -  E pour annuler", infoStyle);
    }
}

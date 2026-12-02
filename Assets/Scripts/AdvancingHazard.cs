using UnityEngine;

// Mur de contamination qui avance de gauche à droite et blesse le joueur qui reste derrière son bord.
// Il accélère avec le temps, recule à chaque mission terminée, et se remet au début si le joueur est renvoyé au départ.
// L'objet doit être placé EXACTEMENT sur le bord avant (côté droit) du mur : son sprite est un enfant décalé vers la gauche.
public class AdvancingHazard : MonoBehaviour
{
    public static AdvancingHazard Instance { get; private set; }

    [Header("Avancée")]
    [SerializeField] float speed = 0.5f;                 // unités par seconde au départ
    [SerializeField] float acceleration = 0.004f;        // gain de vitesse par seconde
    [SerializeField] float pushBackPerMission = 3f;      // recul à chaque mission terminée
    [SerializeField] float maxFrontX = 23f;              // le mur ne dépasse jamais ce X

    [Header("Dégâts")]
    [SerializeField] float damagePerSecond = 70f;

    [Header("Indicateur à l'écran")]
    [SerializeField] bool showDistance = true;

    float startX, currentSpeed, boostUntil, boostMultiplier = 1f;
    int lastDone;
    Transform player;
    PlayerHealth health;
    GUIStyle style;

    void Awake()
    {
        Instance = this;
        startX = transform.position.x;
        currentSpeed = speed;
    }

    void OnEnable() { PlayerHealth.Respawned += ResetWall; }
    void OnDisable() { PlayerHealth.Respawned -= ResetWall; }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) { player = p.transform; health = p.GetComponent<PlayerHealth>(); }
    }

    void Update()
    {
        // Recul quand une mission vient d'être terminée
        var mgr = ObstacleManager.Instance;
        if (mgr != null && mgr.DoneCount > lastDone)
        {
            lastDone = mgr.DoneCount;
            MoveBy(-pushBackPerMission);
            mgr.Notify("La contamination recule !", 2.5f);
        }

        currentSpeed += acceleration * Time.deltaTime;
        float mult = Time.time < boostUntil ? boostMultiplier : 1f;
        MoveBy(currentSpeed * mult * Time.deltaTime);

        if (player != null && health != null && player.position.x < transform.position.x)
            health.TakeDamage(damagePerSecond * Time.deltaTime);
    }

    void MoveBy(float dx)
    {
        var pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + dx, startX, maxFrontX);
        transform.position = pos;
    }

    void ResetWall()
    {
        var pos = transform.position;
        pos.x = startX;
        transform.position = pos;
        currentSpeed = speed;
        boostUntil = 0f;
    }

    // Accélération temporaire (utilisée par la fausse sortie)
    public void Boost(float multiplier, float seconds)
    {
        boostMultiplier = multiplier;
        boostUntil = Time.time + seconds;
    }

    void OnGUI()
    {
        if (!showDistance || player == null || Time.timeScale == 0f) return;
        if (style == null)
            style = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };

        float dist = player.position.x - transform.position.x;
        bool danger = dist < 5f;
        float blink = danger ? (Mathf.Sin(Time.unscaledTime * 10f) * 0.5f + 0.5f) : 0f;
        var rect = new Rect(Screen.width / 2f - 190f, 76f, 380f, 40f);
        GUI.color = new Color(0.1f, 0.12f, 0.2f, 0.85f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = Color.white;
        style.normal.textColor = Color.Lerp(new Color(0.55f, 1f, 0.45f), new Color(1f, 0.25f, 0.25f), danger ? 0.6f + 0.4f * blink : 0f);
        GUI.Label(rect, "CONTAMINATION : " + Mathf.Max(0f, dist).ToString("0.0") + " m", style);
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// A mettre sur l'objet "ObstacleManager" du niveau.
// Gère : la liste des missions (affichée à l'écran), le chronomètre, le sac à dos,
// les messages, et le verrouillage de la porte de sortie.
public class ObstacleManager : MonoBehaviour
{
    public static ObstacleManager Instance { get; private set; }
    public int DoneCount { get; private set; }   // nombre de missions terminées (utilisé par la contamination)

    [Header("Missions du niveau")]
    [SerializeField] Mission[] obstacles;

    [Header("Porte de sortie")]
    [SerializeField] LevelExit exitDoor;
    [SerializeField] SpriteRenderer exitDoorSprite;
    [SerializeField] Color lockedColor = new Color(0.8f, 0.15f, 0.15f);
    [SerializeField] Color unlockedColor = new Color(0.2f, 0.8f, 0.4f);
    [SerializeField] Sprite lockedSprite;      // optionnel : dessin de la porte fermée
    [SerializeField] Sprite unlockedSprite;    // optionnel : dessin de la porte ouverte

    [Header("Chronomètre")]
    [SerializeField] float timeLimit = 150f;          // secondes (0 = pas de chronomètre)
    [SerializeField] bool stopTimerWhenDone = true;   // arrêt du chrono quand toutes les missions sont finies

    float remaining;
    bool allDone, failed;
    string message = "";
    float messageUntil;
    GUIStyle listStyle, timeStyle, msgStyle;

    void Awake()
    {
        Instance = this;
        Inventory.Clear();
        remaining = timeLimit;
    }

    void Start()
    {
        Refresh();
    }

    void Update()
    {
        if (timeLimit <= 0f || failed) return;
        if (allDone && stopTimerWhenDone) return;

        remaining -= Time.deltaTime;
        if (remaining <= 0f)
        {
            remaining = 0f;
            failed = true;
            StartCoroutine(FailRoutine());
        }
    }

    IEnumerator FailRoutine()
    {
        Notify("Temps écoulé ! Le labo est perdu...", 3f);
        Time.timeScale = 0.3f;
        yield return new WaitForSecondsRealtime(2.5f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddTime(float seconds)
    {
        remaining += seconds;
    }

    public void Notify(string text, float seconds = 2.5f)
    {
        message = text;
        messageUntil = Time.unscaledTime + seconds;
    }

    public void Refresh()
    {
        int doneCount = 0;
        foreach (var m in obstacles)
            if (m != null && m.IsDone) doneCount++;
        DoneCount = doneCount;

        bool done = true;
        foreach (var m in obstacles)
            if (m != null && !m.Optional && !m.IsDone) { done = false; break; }

        bool justFinished = done && !allDone;
        allDone = done;

        if (exitDoor) exitDoor.enabled = allDone;
        if (exitDoorSprite)
        {
            if (lockedSprite != null && unlockedSprite != null)
            {
                // Vrais dessins : on change de sprite (la couleur reste blanche)
                exitDoorSprite.sprite = allDone ? unlockedSprite : lockedSprite;
                exitDoorSprite.color = Color.white;
            }
            else
            {
                // Sans dessins : on teinte le sprite (rouge / vert)
                exitDoorSprite.color = allDone ? unlockedColor : lockedColor;
            }
        }
        if (justFinished) Notify("Labo réparé ! Cours vers la sortie !", 4f);
    }

    // ---------- Affichage (aucune configuration d'UI nécessaire) ----------

    void BuildStyles()
    {
        listStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold };
        timeStyle = new GUIStyle(GUI.skin.label) { fontSize = 36, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        msgStyle = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
    }

    static void Box(Rect r, Color c)
    {
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void OnGUI()
    {
        if (Time.timeScale == 0f) return;   // masqué pendant la pause
        if (listStyle == null) BuildStyles();

        // Chronomètre
        if (timeLimit > 0f)
        {
            int t = Mathf.CeilToInt(remaining);
            bool low = remaining < 30f && !allDone;
            var rect = new Rect(Screen.width / 2f - 100f, 15f, 200f, 54f);
            Box(rect, new Color(0.1f, 0.12f, 0.2f, 0.85f));
            float blink = low ? (Mathf.Sin(Time.unscaledTime * 8f) * 0.5f + 0.5f) : 0f;
            timeStyle.normal.textColor = Color.Lerp(Color.white, new Color(1f, 0.3f, 0.3f), blink);
            GUI.Label(rect, (t / 60).ToString("00") + ":" + (t % 60).ToString("00"), timeStyle);
        }

        // Liste des missions
        float lineH = 28f;
        int count = 0;
        foreach (var m in obstacles) if (m) count++;
        float y = 62f;
        Box(new Rect(15f, y - 6f, 540f, count * lineH + 44f), new Color(0.1f, 0.12f, 0.2f, 0.75f));
        foreach (var m in obstacles)
        {
            if (!m) continue;
            bool done = m.IsDone;
            listStyle.normal.textColor = done ? new Color(0.4f, 0.95f, 0.55f) : Color.white;
            GUI.Label(new Rect(24f, y, 520f, lineH), (done ? "[X] " : "[  ] ") + m.Title + (m.Optional ? "  (bonus)" : ""), listStyle);
            y += lineH;
        }
        listStyle.normal.textColor = new Color(1f, 0.85f, 0.3f);
        string bag = Inventory.Describe();
        GUI.Label(new Rect(24f, y + 4f, 520f, lineH), "Sac : " + (string.IsNullOrEmpty(bag) ? "vide" : bag), listStyle);

        // Message
        if (Time.unscaledTime < messageUntil)
        {
            var r = new Rect(Screen.width / 2f - 400f, Screen.height - 120f, 800f, 52f);
            Box(r, new Color(0.1f, 0.12f, 0.2f, 0.85f));
            msgStyle.normal.textColor = Color.white;
            GUI.Label(r, message, msgStyle);
        }
    }
}

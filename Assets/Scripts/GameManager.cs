using UnityEngine;
using UnityEngine.SceneManagement;

// État global du jeu : vies, clés, checkpoint, pause, game over, victoire.
public class GameManager : MonoBehaviour
{
    public static GameManager I;
    public const int MaxLives = 3;
    public static int lives = MaxLives;
    public static int keys;
    public static Vector2 checkpoint;
    public static bool paused, gameOver, won;

    public string levelTitle = "Plan 1";
    [TextArea] public string hint = "";
    public Vector2 spawn;
    public float minX = -8f, maxX = 30f;

    void Awake()
    {
        I = this;
        keys = 0; gameOver = false; won = false; paused = false;
        Time.timeScale = 1f;
        checkpoint = spawn;
        if (lives <= 0) lives = MaxLives;
    }

    void OnDestroy() { if (I == this) I = null; }

    void Update()
    {
        if (Inp.PauseDown() && !gameOver && !won)
        {
            paused = !paused;
            Time.timeScale = paused ? 0f : 1f;
        }
    }

    public static void NewRun() { lives = MaxLives; keys = 0; }
    public void LoseLife() { lives--; if (lives <= 0) { lives = 0; gameOver = true; } }
    public static void Win() { won = true; Time.timeScale = 0f; }
    public static void Load(string scene) { Time.timeScale = 1f; SceneManager.LoadScene(scene); }
    public static void Reload() { Load(SceneManager.GetActiveScene().name); }
    public static void Menu() { NewRun(); Load("MainMenu"); }
}

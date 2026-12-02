using UnityEngine;
using UnityEngine.SceneManagement;

// À mettre sur la porte de sortie (avec un Box Collider 2D coché "Is Trigger").
public class LevelExit : MonoBehaviour
{
    [SerializeField] string nextScene = "";   // nom exact de la scène suivante (laisser vide pour l'instant)

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;
        if (string.IsNullOrEmpty(nextScene)) Debug.Log("Niveau terminé !");
        else SceneManager.LoadScene(nextScene);
    }
}
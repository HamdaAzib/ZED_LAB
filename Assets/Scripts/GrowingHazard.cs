using UnityEngine;

// A mettre sur l'enfant "Danger" d'une fuite de gaz (avec Box Collider 2D trigger + HazardZone + SpriteRenderer du nuage).
// Le nuage grossit tant que la fuite n'est pas réparée, puis disparaît quand elle l'est.
public class GrowingHazard : MonoBehaviour
{
    [SerializeField] Repairable linkedObstacle;
    [SerializeField] float growSeconds = 45f;                     // durée pour atteindre la taille max
    [SerializeField] Vector3 startScale = new Vector3(0.6f, 0.6f, 1f);
    [SerializeField] Vector3 maxScale = new Vector3(3f, 2.2f, 1f);

    float elapsed;

    void Start()
    {
        transform.localScale = startScale;
    }

    void Update()
    {
        if (linkedObstacle != null && linkedObstacle.IsFixed)
        {
            // Le nuage se dissipe rapidement
            transform.localScale = Vector3.MoveTowards(transform.localScale, Vector3.zero, Time.deltaTime * 4f);
            if (transform.localScale.sqrMagnitude < 0.001f) gameObject.SetActive(false);
            return;
        }

        elapsed += Time.deltaTime;
        transform.localScale = Vector3.Lerp(startScale, maxScale, Mathf.Clamp01(elapsed / growSeconds));
    }
}

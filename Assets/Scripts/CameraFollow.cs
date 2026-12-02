using UnityEngine;

// Caméra qui suit le joueur sans sortir de la salle.
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    public float minX = -1000f, maxX = 1000f;
    Camera cam; bool init;

    void Awake() { cam = GetComponent<Camera>(); }

    void LateUpdate()
    {
        var p = PlayerController.I;
        if (p == null) return;
        float halfW = cam.orthographicSize * cam.aspect;
        float lo = minX + halfW, hi = maxX - halfW;
        float tx = lo <= hi ? Mathf.Clamp(p.transform.position.x, lo, hi) : (minX + maxX) * 0.5f;
        float ty = Mathf.Clamp(p.transform.position.y + 1f, 2f, 8f);
        Vector3 target = new Vector3(tx, ty, -10f);
        if (!init) { transform.position = target; init = true; return; }
        transform.position = Vector3.Lerp(transform.position, target, 1f - Mathf.Exp(-8f * Time.deltaTime));
    }
}

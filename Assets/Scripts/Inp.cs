using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Lecture du clavier compatible avec l'ancien et le nouveau Input System d'Unity.
// Flèches, A/D (ou Q/D en AZERTY) pour bouger ; Espace, W, Z ou flèche haut pour sauter ; E ; Échap.
public static class Inp
{
#if ENABLE_INPUT_SYSTEM
    public static float Horizontal()
    {
        var k = Keyboard.current; if (k == null) return 0f;
        float x = 0f;
        if (k.leftArrowKey.isPressed || k.aKey.isPressed || k.qKey.isPressed) x -= 1f;
        if (k.rightArrowKey.isPressed || k.dKey.isPressed) x += 1f;
        return x;
    }
    public static bool JumpDown() { var k = Keyboard.current; return k != null && (k.spaceKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame || k.zKey.wasPressedThisFrame); }
    public static bool JumpUp() { var k = Keyboard.current; return k != null && (k.spaceKey.wasReleasedThisFrame || k.upArrowKey.wasReleasedThisFrame || k.wKey.wasReleasedThisFrame || k.zKey.wasReleasedThisFrame); }
    public static bool InteractDown() { var k = Keyboard.current; return k != null && k.eKey.wasPressedThisFrame; }
    public static bool PauseDown() { var k = Keyboard.current; return k != null && k.escapeKey.wasPressedThisFrame; }
#else
    public static float Horizontal()
    {
        float x = 0f;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.Q)) x -= 1f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) x += 1f;
        return x;
    }
    public static bool JumpDown() { return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Z); }
    public static bool JumpUp() { return Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.Z); }
    public static bool InteractDown() { return Input.GetKeyDown(KeyCode.E); }
    public static bool PauseDown() { return Input.GetKeyDown(KeyCode.Escape); }
#endif
}

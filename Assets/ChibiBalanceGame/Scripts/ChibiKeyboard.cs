using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Keyboard support with both Unity's old and new Input Systems.
public static class ChibiKeyboard
{
    public static bool Held(KeyCode code)
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return false;
        switch (code)
        {
            case KeyCode.A: return Keyboard.current.aKey.isPressed;
            case KeyCode.D: return Keyboard.current.dKey.isPressed;
            case KeyCode.W: return Keyboard.current.wKey.isPressed;
            case KeyCode.F: return Keyboard.current.fKey.isPressed;
            case KeyCode.G: return Keyboard.current.gKey.isPressed;
            case KeyCode.P: return Keyboard.current.pKey.isPressed;
            case KeyCode.LeftArrow: return Keyboard.current.leftArrowKey.isPressed;
            case KeyCode.RightArrow: return Keyboard.current.rightArrowKey.isPressed;
            case KeyCode.UpArrow: return Keyboard.current.upArrowKey.isPressed;
            case KeyCode.RightShift: return Keyboard.current.rightShiftKey.isPressed;
            case KeyCode.R: return Keyboard.current.rKey.isPressed;
            case KeyCode.Y: return Keyboard.current.yKey.isPressed;
            case KeyCode.N: return Keyboard.current.nKey.isPressed;
        }
        return false;
#else
        return Input.GetKey(code);
#endif
    }
    public static bool Pressed(KeyCode code)
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return false;
        switch (code)
        {
            case KeyCode.A: return Keyboard.current.aKey.wasPressedThisFrame;
            case KeyCode.D: return Keyboard.current.dKey.wasPressedThisFrame;
            case KeyCode.W: return Keyboard.current.wKey.wasPressedThisFrame;
            case KeyCode.F: return Keyboard.current.fKey.wasPressedThisFrame;
            case KeyCode.G: return Keyboard.current.gKey.wasPressedThisFrame;
            case KeyCode.P: return Keyboard.current.pKey.wasPressedThisFrame;
            case KeyCode.LeftArrow: return Keyboard.current.leftArrowKey.wasPressedThisFrame;
            case KeyCode.RightArrow: return Keyboard.current.rightArrowKey.wasPressedThisFrame;
            case KeyCode.UpArrow: return Keyboard.current.upArrowKey.wasPressedThisFrame;
            case KeyCode.RightShift: return Keyboard.current.rightShiftKey.wasPressedThisFrame;
            case KeyCode.R: return Keyboard.current.rKey.wasPressedThisFrame;
            case KeyCode.Y: return Keyboard.current.yKey.wasPressedThisFrame;
            case KeyCode.N: return Keyboard.current.nKey.wasPressedThisFrame;
        }
        return false;
#else
        return Input.GetKeyDown(code);
#endif
    }
}

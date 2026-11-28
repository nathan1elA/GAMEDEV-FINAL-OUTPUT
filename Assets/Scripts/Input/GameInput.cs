using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GravityShift
{
    public enum GameKey
    {
        Jump, ShiftLeft, ShiftRight, GravityDown, GravityUp, GravityLeft, GravityRight,
        ResetGravity, Interact, Pause, ToggleView
    }

    // wraps old Input Manager and the Input System package so it compiles with either
    public static class GameInput
    {
#if ENABLE_INPUT_SYSTEM
        static Key Map(GameKey k)
        {
            switch (k)
            {
                case GameKey.ShiftLeft: return Key.Q;
                case GameKey.ShiftRight: return Key.E;
                case GameKey.GravityDown: return Key.Digit1;
                case GameKey.GravityUp: return Key.Digit2;
                case GameKey.GravityLeft: return Key.Digit3;
                case GameKey.GravityRight: return Key.Digit4;
                case GameKey.ResetGravity: return Key.R;
                case GameKey.Interact: return Key.F;
                case GameKey.Pause: return Key.Escape;
                case GameKey.ToggleView: return Key.V;
                default: return Key.Space;
            }
        }

        public static bool Pressed(GameKey k)
        {
            var kb = Keyboard.current;
            return kb != null && kb[Map(k)].wasPressedThisFrame;
        }

        public static Vector2 Move
        {
            get
            {
                var kb = Keyboard.current;
                if (kb == null) return Vector2.zero;
                float x = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
                float y = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1f : 0f);
                return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
            }
        }

        public static Vector2 Look
        {
            get
            {
                var m = Mouse.current;
                return m == null ? Vector2.zero : m.delta.ReadValue() * 0.1f;
            }
        }
#else
        static KeyCode Map(GameKey k)
        {
            switch (k)
            {
                case GameKey.ShiftLeft: return KeyCode.Q;
                case GameKey.ShiftRight: return KeyCode.E;
                case GameKey.GravityDown: return KeyCode.Alpha1;
                case GameKey.GravityUp: return KeyCode.Alpha2;
                case GameKey.GravityLeft: return KeyCode.Alpha3;
                case GameKey.GravityRight: return KeyCode.Alpha4;
                case GameKey.ResetGravity: return KeyCode.R;
                case GameKey.Interact: return KeyCode.F;
                case GameKey.Pause: return KeyCode.Escape;
                case GameKey.ToggleView: return KeyCode.V;
                default: return KeyCode.Space;
            }
        }

        public static bool Pressed(GameKey k) { return Input.GetKeyDown(Map(k)); }

        public static Vector2 Move
        {
            get { return Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f); }
        }

        public static Vector2 Look
        {
            get { return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")); }
        }
#endif
    }
}

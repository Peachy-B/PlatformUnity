using UnityEngine;
using UnityEngine.InputSystem;

namespace Crest2D
{
    internal sealed class TruckInput : System.IDisposable
    {
        internal readonly InputAction gas = new InputAction("Accelerate", InputActionType.Value);
        internal readonly InputAction brake = new InputAction("BrakeReverse", InputActionType.Value);
        internal readonly InputAction pitch = new InputAction("Pitch", InputActionType.Value);
        internal readonly InputAction reset = new InputAction("Respawn", InputActionType.Button);
        internal readonly InputAction pause = new InputAction("Pause", InputActionType.Button);
        internal readonly InputAction select = new InputAction("Select", InputActionType.Button);
        readonly InputAction[] actions;

        internal TruckInput()
        {
            Bind(gas, "w", "upArrow", "rightTrigger");
            Bind(brake, "s", "downArrow", "leftTrigger");
            Bind(reset, "r", null, "buttonNorth");
            Bind(pause, "escape", null, "start");
            Bind(select, "enter", null, "buttonSouth");
            pitch.AddCompositeBinding("1DAxis").With("Negative","<Keyboard>/a")
                .With("Positive","<Keyboard>/d");
            pitch.AddCompositeBinding("1DAxis").With("Negative","<Keyboard>/leftArrow")
                .With("Positive","<Keyboard>/rightArrow");
            pitch.AddBinding("<Gamepad>/leftStick/x");
            actions = new[] { gas, brake, pitch, reset, pause, select };
        }

        static void Bind(InputAction action, string key, string second, string pad)
        {
            action.AddBinding("<Keyboard>/" + key);
            if (second != null) action.AddBinding("<Keyboard>/" + second);
            action.AddBinding("<Gamepad>/" + pad);
        }
        internal void Enable() { foreach (var a in actions) a.Enable(); }
        internal void Disable() { foreach (var a in actions) a.Disable(); }
        public void Dispose() { foreach (var a in actions) a.Dispose(); }
    }
}

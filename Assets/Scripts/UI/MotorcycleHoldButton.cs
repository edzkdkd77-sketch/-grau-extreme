using UnityEngine;
using UnityEngine.EventSystems;

public class MotorcycleHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum ControlAction { Accelerate, Reverse, Brake, Left, Right, Wheelie, GearUp, GearDown, Clutch }

    [SerializeField] private MotorcycleController motorcycle;
    [SerializeField] private ControlAction action;

    public void Configure(MotorcycleController target, ControlAction control)\n    {\n        motorcycle = target;\n        action = control;\n    }\n\n    public void OnPointerDown(PointerEventData eventData) => Apply(true);
    public void OnPointerUp(PointerEventData eventData) => Apply(false);
    public void OnPointerExit(PointerEventData eventData) => Apply(false);

    private void Apply(bool pressed)
    {
        if (motorcycle == null) return;

        switch (action)
        {
            case ControlAction.Accelerate:
                motorcycle.SetThrottle(pressed ? 1f : 0f);
                break;
            case ControlAction.Reverse:
                motorcycle.SetThrottle(pressed ? -1f : 0f);
                break;
            case ControlAction.Brake:
                motorcycle.SetBraking(pressed);
                break;
            case ControlAction.Left:
                motorcycle.SetSteering(pressed ? -1f : 0f);
                break;
            case ControlAction.Right:
                motorcycle.SetSteering(pressed ? 1f : 0f);
                break;
            case ControlAction.Wheelie:
                motorcycle.SetWheelie(pressed);
                break;
            case ControlAction.Clutch:
                motorcycle.SetClutch(pressed);
                break;
            case ControlAction.GearUp:
                if (pressed) motorcycle.ShiftUp();
                break;
            case ControlAction.GearDown:
                if (pressed) motorcycle.ShiftDown();
                break;
        }
    }
}

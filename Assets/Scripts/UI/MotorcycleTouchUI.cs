using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MotorcycleTouchUI : MonoBehaviour
{
    [SerializeField] private MotorcycleController motorcycle;

    public void Initialize(MotorcycleController target)
    {
        motorcycle = target;
        BuildInterface();
    }

    private void BuildInterface()
    {
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null) canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;

        if (GetComponent<GraphicRaycaster>() == null)
            gameObject.AddComponent<GraphicRaycaster>();

        CanvasScaler scaler = GetComponent<CanvasScaler>();
        if (scaler == null) scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventObject = new GameObject("EventSystem");
            eventObject.AddComponent<EventSystem>();
            eventObject.AddComponent<StandaloneInputModule>();
        }

        CreateControl("ESQUERDA", MotorcycleHoldButton.ControlAction.Left, new Vector2(0.09f, 0.16f), new Vector2(150f, 125f));
        CreateControl("DIREITA", MotorcycleHoldButton.ControlAction.Right, new Vector2(0.25f, 0.16f), new Vector2(150f, 125f));
        CreateControl("GRAU", MotorcycleHoldButton.ControlAction.Wheelie, new Vector2(0.47f, 0.16f), new Vector2(165f, 125f));
        CreateControl("EMBREAGEM", MotorcycleHoldButton.ControlAction.Clutch, new Vector2(0.66f, 0.16f), new Vector2(190f, 125f));
        CreateControl("FREIO", MotorcycleHoldButton.ControlAction.Brake, new Vector2(0.84f, 0.32f), new Vector2(155f, 115f));
        CreateControl("ACELERAR", MotorcycleHoldButton.ControlAction.Accelerate, new Vector2(0.89f, 0.15f), new Vector2(190f, 145f));
        CreateControl("MARCHA +", MotorcycleHoldButton.ControlAction.GearUp, new Vector2(0.91f, 0.72f), new Vector2(145f, 95f));
        CreateControl("MARCHA -", MotorcycleHoldButton.ControlAction.GearDown, new Vector2(0.76f, 0.72f), new Vector2(145f, 95f));
    }

    private void CreateControl(string label, MotorcycleHoldButton.ControlAction action,
        Vector2 anchor, Vector2 size)
    {
        GameObject buttonObject = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(MotorcycleHoldButton));
        buttonObject.transform.SetParent(transform, false);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;

        Image background = buttonObject.GetComponent<Image>();
        background.color = new Color(0.06f, 0.08f, 0.11f, 0.72f);
        background.raycastTarget = true;

        MotorcycleHoldButton hold = buttonObject.GetComponent<MotorcycleHoldButton>();
        hold.Configure(motorcycle, action);

        GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(buttonObject.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(5f, 5f);
        textRect.offsetMax = new Vector2(-5f, -5f);

        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = label.Length > 8 ? 20 : 25;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.raycastTarget = false;
    }
}
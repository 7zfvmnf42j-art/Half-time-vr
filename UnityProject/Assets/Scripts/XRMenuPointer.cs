using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR;
using UnityEngine.UI;
using Unity.XR.CoreUtils;

/// <summary>
/// Quest controller ray pointer for One Touch's world-space menu.
/// Uses the right controller pose and trigger, with headset-gaze fallback
/// when controller tracking is temporarily unavailable.
/// </summary>
public class XRMenuPointer : MonoBehaviour
{
    EventSystem eventSystem;
    GraphicRaycaster raycaster;
    Canvas targetCanvas;
    PointerEventData pointer;
    readonly List<RaycastResult> hits = new List<RaycastResult>();
    GameObject hovered;
    GameObject pressed;
    InputDevice rightHand;
    Transform trackingOrigin;
    bool wasPressed;

    void Start()
    {
        eventSystem = EventSystem.current;
        raycaster = FindObjectOfType<GraphicRaycaster>();
        targetCanvas = raycaster != null ? raycaster.GetComponent<Canvas>() : null;
        if (eventSystem != null) pointer = new PointerEventData(eventSystem);
        var origin = FindObjectOfType<XROrigin>();
        trackingOrigin = origin != null ? origin.transform : (Camera.main != null ? Camera.main.transform.parent : null);
        RefreshDevice();
    }

    void Update()
    {
        if (eventSystem == null) eventSystem = EventSystem.current;
        if (raycaster == null)
        {
            raycaster = FindObjectOfType<GraphicRaycaster>();
            targetCanvas = raycaster != null ? raycaster.GetComponent<Canvas>() : null;
        }
        if (pointer == null && eventSystem != null) pointer = new PointerEventData(eventSystem);
        if (eventSystem == null || raycaster == null || pointer == null) return;

        pointer.Reset();
        pointer.button = PointerEventData.InputButton.Left;
        pointer.position = GetPointerScreenPosition();

        hits.Clear();
        raycaster.Raycast(pointer, hits);
        GameObject target = hits.Count > 0 ? hits[0].gameObject : null;
        while (target != null && ExecuteEvents.GetEventHandler<IPointerClickHandler>(target) == null)
            target = target.transform.parent != null ? target.transform.parent.gameObject : null;

        if (target != hovered)
        {
            if (hovered != null) ExecuteEvents.Execute(hovered, pointer, ExecuteEvents.pointerExitHandler);
            hovered = target;
            if (hovered != null) ExecuteEvents.Execute(hovered, pointer, ExecuteEvents.pointerEnterHandler);
        }

        if (!rightHand.isValid) RefreshDevice();
        bool isPressed = false;
        if (rightHand.isValid)
        {
            if (!rightHand.TryGetFeatureValue(CommonUsages.triggerButton, out isPressed))
                rightHand.TryGetFeatureValue(CommonUsages.primaryButton, out isPressed);
        }

        if (isPressed && !wasPressed && hovered != null)
        {
            pressed = hovered;
            ExecuteEvents.Execute(pressed, pointer, ExecuteEvents.pointerDownHandler);
        }
        if (!isPressed && wasPressed && pressed != null)
        {
            ExecuteEvents.Execute(pressed, pointer, ExecuteEvents.pointerUpHandler);
            if (pressed == hovered) ExecuteEvents.Execute(pressed, pointer, ExecuteEvents.pointerClickHandler);
            pressed = null;
        }
        wasPressed = isPressed;
    }

    Vector2 GetPointerScreenPosition()
    {
        if (!rightHand.isValid) RefreshDevice();
        if (targetCanvas != null && rightHand.isValid &&
            rightHand.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 localPosition) &&
            rightHand.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion localRotation))
        {
            if (trackingOrigin == null && Camera.main != null) trackingOrigin = Camera.main.transform.parent;
            Vector3 worldPosition = trackingOrigin != null ? trackingOrigin.TransformPoint(localPosition) : localPosition;
            Quaternion worldRotation = trackingOrigin != null ? trackingOrigin.rotation * localRotation : localRotation;
            Ray controllerRay = new Ray(worldPosition, worldRotation * Vector3.forward);
            Plane canvasPlane = new Plane(targetCanvas.transform.forward, targetCanvas.transform.position);
            if (canvasPlane.Raycast(controllerRay, out float distance) && distance > 0f)
            {
                Vector3 hitPoint = controllerRay.GetPoint(distance);
                Camera eventCamera = targetCanvas.worldCamera != null ? targetCanvas.worldCamera : Camera.main;
                if (eventCamera != null)
                    return RectTransformUtility.WorldToScreenPoint(eventCamera, hitPoint);
            }
        }

        // Safe fallback for scenes where Quest controller pose is not ready.
        return new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
    }

    void RefreshDevice()
    {
        rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
    }
}
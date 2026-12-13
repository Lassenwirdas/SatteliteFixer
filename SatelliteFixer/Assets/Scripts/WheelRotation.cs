using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class WheelRotation : MonoBehaviour
{
    [Header("Wheel Settings")]
    [SerializeField] private XRGrabInteractable grabInteractable;
    [SerializeField] private Vector3 rotationAxis = Vector3.forward;
    [SerializeField] private Renderer wheelRenderer;

    private Transform handTransform;
    private Vector3 previousHandDirection;
    private Vector3 worldRotationAxis;

    private void Start()
    {
        enabled = false;
    }

    public void OnGrab(SelectEnterEventArgs args) {

        enabled = true;

        handTransform = args.interactorObject.GetAttachTransform(grabInteractable);

        worldRotationAxis = transform.TransformDirection(rotationAxis).normalized;

        UpdateHandDirection();

    }

    public void OnRelease(SelectExitEventArgs args)
    {
        handTransform = null;

        enabled = false;
    }

    private void Update()
    {
        if (handTransform == null)
            return;

        Vector3 currentDirection = GetHandDirection();

        if (currentDirection.sqrMagnitude < 0.001f)
            return;

        if (previousHandDirection.sqrMagnitude > 0.001f)
        {

            float angle = Vector3.SignedAngle(
                previousHandDirection,
                currentDirection,
                worldRotationAxis
            );

            transform.RotateAround( wheelRenderer.bounds.center,worldRotationAxis, angle);
        }

        previousHandDirection = currentDirection;
    }

   private Vector3 GetHandDirection() {
        Vector3 wheelCenter = wheelRenderer.bounds.center;
        Vector3 handOffset = handTransform.position - wheelCenter;

        return Vector3.ProjectOnPlane(handOffset, worldRotationAxis).normalized;
    }

    private void UpdateHandDirection()
    {
        previousHandDirection = GetHandDirection();
    }
}
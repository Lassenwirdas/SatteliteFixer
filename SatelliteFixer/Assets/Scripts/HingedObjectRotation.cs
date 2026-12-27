
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class HingedObjectRotation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private XRGrabInteractable grabInteractable;

    [Header("Rotation Settings")]
    [SerializeField] private Vector3 rotationAxis = Vector3.right;
    [SerializeField] private float rotationSensitivity = 0.5f;
    [SerializeField] private bool invertDirection = false;

    [Header("Rotation Limits")]
    [SerializeField] private float minOpeningAngle = 0f;
    [SerializeField] private float maxOpeningAngle = 110f;

    private Transform controllerTransform;
    private Quaternion closedRotation;
    private Vector3 worldRotationAxis;
    private Vector3 previousDirection;
    private float totalRotationAngle;

    private void Awake()
    {
        closedRotation = transform.rotation;

        worldRotationAxis =
            transform.TransformDirection(rotationAxis.normalized).normalized;

        enabled = false;
    }

    public void BeginRotation(SelectEnterEventArgs args)
    {
        controllerTransform =
            args.interactorObject.GetAttachTransform(grabInteractable);

        Vector3 direction =
            controllerTransform.position - transform.position;

        previousDirection =
            Vector3.ProjectOnPlane(direction, worldRotationAxis).normalized;

        enabled = true;
    }

    public void EndRotation(SelectExitEventArgs args)
    {
        enabled = false;

        controllerTransform = null;
    }

    private void Update()
    {
        if (controllerTransform == null)
            return;

        Vector3 direction =
            controllerTransform.position - transform.position;

        direction =
            Vector3.ProjectOnPlane(direction, worldRotationAxis).normalized;

        if (direction.sqrMagnitude > 0.001f &&
            previousDirection.sqrMagnitude > 0.001f)
        {
            float angleDifference =
                Vector3.SignedAngle(
                    previousDirection,
                    direction,
                    worldRotationAxis
                );

            if (invertDirection)
                angleDifference = -angleDifference;

            totalRotationAngle +=
                angleDifference * rotationSensitivity;

            totalRotationAngle = Mathf.Clamp(
                totalRotationAngle,
                minOpeningAngle,
                maxOpeningAngle
            );

            transform.rotation =
                Quaternion.AngleAxis(
                    totalRotationAngle,
                    worldRotationAxis
                ) * closedRotation;

            previousDirection = direction;
        }
    }
}


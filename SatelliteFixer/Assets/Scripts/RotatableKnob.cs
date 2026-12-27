
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class RotatableKnob : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private XRGrabInteractable grabInteractable;

    [Header("Rotation Settings")]
    [SerializeField] private Vector3 rotationAxis = Vector3.forward;
    [SerializeField] private float rotationSensitivity = 0.5f;
    [SerializeField] private bool invertDirection = false;

    [Header("Rotation Limits")]
    [SerializeField] private bool useRotationLimits = true;
    [SerializeField] private float minRotationAngle = -135f;
    [SerializeField] private float maxRotationAngle = 135f;

    private Transform controllerTransform;

    private Quaternion startRotation;
    private Vector3 worldRotationAxis;
    private Vector3 previousDirection;

    private float currentAngle;

    private void Awake()
    {
        startRotation = transform.rotation;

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

            currentAngle += angleDifference * rotationSensitivity;

            if (useRotationLimits)
            {
                currentAngle = Mathf.Clamp(
                    currentAngle,
                    minRotationAngle,
                    maxRotationAngle
                );
            }

            transform.rotation =
                Quaternion.AngleAxis(currentAngle, worldRotationAxis)
                * startRotation;

            previousDirection = direction;
        }
    }
}

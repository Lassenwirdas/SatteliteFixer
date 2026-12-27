
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SolarPanelRotation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private XRGrabInteractable grabInteractable;

    [Header("Rotation Settings")]
    [SerializeField] private Vector3 rotationAxis = Vector3.right;
    [SerializeField] private bool invertDirection = false;
    [SerializeField, Range(0.1f, 1f)] private float rotationSensitivity = 0.5f;

    [Header("Rotation Limits")]
    [SerializeField] private bool useRotationLimits = false;
    [SerializeField] private float minRotationAngle = -90f;
    [SerializeField] private float maxRotationAngle = 90f;

    private Transform controllerTransform;

    private Quaternion startRotation;
    private Vector3 worldRotationAxis;
    private Vector3 previousDirection;

    private float currentAngle;
    private float totalRotationAngle;

    public float TotalRotationAngle => totalRotationAngle;

    private void Awake()
    {
        enabled = false;
    }

    public void BeginRotation(SelectEnterEventArgs args)
    {
        controllerTransform =
            args.interactorObject.GetAttachTransform(grabInteractable);

        startRotation = transform.rotation;

        worldRotationAxis =
            transform.TransformDirection(rotationAxis.normalized).normalized;

        Vector3 direction =
            controllerTransform.position - transform.position;

        previousDirection =
            Vector3.ProjectOnPlane(direction, worldRotationAxis).normalized;

        currentAngle = 0f;

        enabled = true;
    }

    public void EndRotation()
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

            float previousAngle = currentAngle;
            currentAngle += angleDifference * rotationSensitivity;

            if (useRotationLimits)
            {
                currentAngle = Mathf.Clamp(
                    currentAngle,
                    minRotationAngle,
                    maxRotationAngle
                );
            }
            totalRotationAngle += currentAngle - previousAngle;
            transform.rotation =
                Quaternion.AngleAxis(currentAngle, worldRotationAxis)
                * startRotation;

            previousDirection = direction;
        }
    }
}

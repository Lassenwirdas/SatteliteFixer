using UnityEngine;
using UnityEngine.InputSystem;

public class Operator_Camera : MonoBehaviour
{
    private const float MouseDeltaScale = 0.1f;

    [Header("Sensitivity & Limits")]
    [SerializeField] private float sensitivity = 2.0f;
    [SerializeField] private float maxYawAngle = 45f;
    [SerializeField] private float maxPitchAngle = 45f;

    [Header("Cursor")]
    [SerializeField] private bool lockCursor = true;

    private Vector2 direction;
    private Quaternion initialRotation;

    private void Start()
    {
        initialRotation = transform.localRotation;

        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }


    private void Update()
    {
        if (Mouse.current == null)
            return;

        Vector2 delta = Mouse.current.delta.ReadValue() * (sensitivity * MouseDeltaScale);

        direction.x = Mathf.Clamp(direction.x + delta.x, -maxYawAngle, maxYawAngle);
        direction.y = Mathf.Clamp(direction.y + delta.y, -maxPitchAngle, maxPitchAngle);

        Quaternion offset = Quaternion.Euler(-direction.y, direction.x, 0f);
        transform.localRotation = initialRotation * offset;
    }
}
using SatelliteFixer.Core;
using SatelliteFixer.Network;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Lets the operator look around the desk with the mouse. The toggle key switches between looking around
/// (cursor locked) and using the UI (cursor free, camera still). The debrief always frees the cursor,
/// because the only way back to the lobby is a button.
/// </summary>
public class Operator_Camera : MonoBehaviour
{
    private const float MouseDeltaScale = 0.1f;

    [Header("Sensitivity & Limits")]
    [SerializeField] private float sensitivity = 2.0f;
    [SerializeField] private float maxYawAngle = 45f;
    [SerializeField] private float maxPitchAngle = 45f;

    [Header("Cursor")]
    [SerializeField, Tooltip("Lock the cursor while looking around. If off, the cursor is always free and the camera always follows the mouse.")]
    private bool lockCursor = true;
    [SerializeField, Tooltip("Switches between looking around and using the UI.")]
    private Key toggleKey = Key.Tab;

    private Vector2 direction;
    private Quaternion initialRotation;
    private bool cursorLocked;
    private GameStateSync sync;
    private ScenarioPhase lastPhase = ScenarioPhase.Lobby;

    private void Start()
    {
        initialRotation = transform.localRotation;

        if (lockCursor)
            SetCursorLocked(true);

        sync = GameStateSync.Active;
        if (sync == null)
            return;

        sync.StateReceived += OnStateReceived;
        if (sync.LatestState != null)
            OnStateReceived(sync.LatestState);
    }

    private void OnDestroy()
    {
        if (sync != null)
            sync.StateReceived -= OnStateReceived;

        // The lobby needs the cursor, too.
        if (cursorLocked)
            SetCursorLocked(false);
    }

    private void Update()
    {
        if (lockCursor && lastPhase != ScenarioPhase.Debrief
            && Keyboard.current != null && Keyboard.current[toggleKey].wasPressedThisFrame)
            SetCursorLocked(!cursorLocked);

        if (Mouse.current == null || (lockCursor && !cursorLocked))
            return;

        Vector2 delta = Mouse.current.delta.ReadValue() * (sensitivity * MouseDeltaScale);

        direction.x = Mathf.Clamp(direction.x + delta.x, -maxYawAngle, maxYawAngle);
        direction.y = Mathf.Clamp(direction.y + delta.y, -maxPitchAngle, maxPitchAngle);

        Quaternion offset = Quaternion.Euler(-direction.y, direction.x, 0f);
        transform.localRotation = initialRotation * offset;
    }

    private void OnStateReceived(GameState state)
    {
        lastPhase = state.phase;
        if (lastPhase == ScenarioPhase.Debrief && cursorLocked)
            SetCursorLocked(false);
    }

    private void SetCursorLocked(bool locked)
    {
        cursorLocked = locked;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}

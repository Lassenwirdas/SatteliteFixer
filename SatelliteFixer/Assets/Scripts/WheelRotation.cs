
using UnityEngine;
using TMPro;
public class WheelRotation : MonoBehaviour
{
    [SerializeField] private TMP_Text speedDisplay;
    [Header("Wheel Settings")]
    [SerializeField] private Renderer wheelRenderer;
    [SerializeField] private Vector3 rotationAxis = Vector3.forward;

    [Header("Speed Settings")]
    [SerializeField] private float[] speedPresets = { 30f, 60f, 90f };
    [SerializeField] private int currentSpeedIndex = 0;

    private Vector3 rotationCenter;
    private Vector3 worldRotationAxis;
    private float currentSpeed;

    private void Start()
    {
        rotationCenter = wheelRenderer.bounds.center;
        worldRotationAxis = transform.TransformDirection(rotationAxis).normalized;
        currentSpeed = speedPresets[currentSpeedIndex];
        UpdateSpeedDisplay();
    }

    private void Update()
    {
        transform.RotateAround(
            rotationCenter,
            worldRotationAxis,
            currentSpeed * Time.deltaTime
        );
    }

    private void UpdateSpeedDisplay()
    {
        speedDisplay.text = currentSpeed.ToString("0");
    }
    public void IncreaseSpeed()
    {
        currentSpeedIndex = Mathf.Min(
            currentSpeedIndex + 1,
            speedPresets.Length - 1
        );
        currentSpeed = speedPresets[currentSpeedIndex];
        UpdateSpeedDisplay();
    }

    public void DecreaseSpeed()
    {
        currentSpeedIndex = Mathf.Max(
            currentSpeedIndex - 1,
            0
        );
        currentSpeed = speedPresets[currentSpeedIndex];
        UpdateSpeedDisplay();
    }
}

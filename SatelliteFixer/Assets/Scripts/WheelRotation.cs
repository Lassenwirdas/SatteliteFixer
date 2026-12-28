
using System;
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

    /// <summary>Raised with the new speed level whenever it changes.</summary>
    public event Action<int> SpeedIndexChanged;

    /// <summary>Current speed level: index into the speed presets, 0 = slowest.</summary>
    public int SpeedIndex => currentSpeedIndex;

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
        SetSpeedIndex(currentSpeedIndex + 1);
    }

    public void DecreaseSpeed()
    {
        SetSpeedIndex(currentSpeedIndex - 1);
    }

    /// <summary>
    /// Switches to a speed level (index into the presets), clamped to the available levels.
    /// </summary>
    public void SetSpeedIndex(int index)
    {
        index = Mathf.Clamp(index, 0, speedPresets.Length - 1);
        if (index == currentSpeedIndex)
            return;

        currentSpeedIndex = index;
        currentSpeed = speedPresets[currentSpeedIndex];
        UpdateSpeedDisplay();
        SpeedIndexChanged?.Invoke(currentSpeedIndex);
    }
}

using SatelliteFixer.Core;
using UnityEngine;

namespace SatelliteFixer.Astronaut
{
    /// <summary>
    /// Connects a reaction wheel (turned by <c>WheelRotation</c>) to its <see cref="SatelliteComponent"/>:
    /// reports the wheel angle in steps while the player turns it, and turns the wheel to an applied value
    /// (e.g. after a reconnect). Put it next to <c>WheelRotation</c> with the same axis and renderer.
    /// </summary>
    public class WheelComponentAdapter : MonoBehaviour
    {
        [SerializeField, Tooltip("Part whose value is the wheel angle in steps.")]
        SatelliteComponent m_Component;

        [SerializeField, Tooltip("Local rotation axis, the same as in WheelRotation.")]
        Vector3 m_LocalAxis = Vector3.forward;

        [SerializeField, Tooltip("Renderer whose bounds centre is the pivot, the same as in WheelRotation.")]
        Renderer m_WheelRenderer;

        [SerializeField, Min(1f), Tooltip("Degrees per step. 15° gives 24 steps per turn; must match the sensor model.")]
        float m_DegreesPerStep = 15f;

        Quaternion m_StartRotation;
        Quaternion m_LastRotation;
        Vector3 m_WorldAxis;

        int StepsPerTurn => Mathf.Max(2, Mathf.RoundToInt(360f / m_DegreesPerStep));

        void Awake()
        {
            m_StartRotation = transform.rotation;
            m_LastRotation = m_StartRotation;
            m_WorldAxis = transform.TransformDirection(m_LocalAxis).normalized;
        }

        void OnEnable()
        {
            if (m_Component != null)
                m_Component.Applied += OnApplied;
        }

        void OnDisable()
        {
            if (m_Component != null)
                m_Component.Applied -= OnApplied;
        }

        void Update()
        {
            if (m_Component == null || transform.rotation == m_LastRotation)
                return;

            m_LastRotation = transform.rotation;
            m_Component.Report(CurrentStep());
        }

        int CurrentStep()
        {
            var delta = transform.rotation * Quaternion.Inverse(m_StartRotation);
            delta.ToAngleAxis(out var angle, out var axis);
            if (Vector3.Dot(axis, m_WorldAxis) < 0f)
                angle = -angle;

            var step = Mathf.RoundToInt(angle / m_DegreesPerStep);
            return ((step % StepsPerTurn) + StepsPerTurn) % StepsPerTurn;
        }

        void OnApplied(SatelliteComponent component)
        {
            var difference = component.Value - CurrentStep();
            difference = ((difference % StepsPerTurn) + StepsPerTurn) % StepsPerTurn;
            if (difference > StepsPerTurn / 2)
                difference -= StepsPerTurn;

            var pivot = m_WheelRenderer != null ? m_WheelRenderer.bounds.center : transform.position;
            transform.RotateAround(pivot, m_WorldAxis, difference * m_DegreesPerStep);
            m_LastRotation = transform.rotation;
        }
    }
}

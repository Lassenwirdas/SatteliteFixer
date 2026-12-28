using SatelliteFixer.Core;
using UnityEngine;

namespace SatelliteFixer.Astronaut
{
    /// <summary>
    /// Connects a reaction wheel (<c>WheelRotation</c>) to its <see cref="SatelliteComponent"/>:
    /// reports the speed level when the player changes it, and sets the wheel to an applied level
    /// (e.g. after a reconnect). The wheel starts at the component's initial value.
    /// </summary>
    public class WheelComponentAdapter : MonoBehaviour
    {
        [SerializeField, Tooltip("Part whose value is the speed level of the wheel.")]
        SatelliteComponent m_Component;

        [SerializeField, Tooltip("Wheel to read and set. Its speed presets define the levels, 0 = slowest.")]
        WheelRotation m_Wheel;

        void OnEnable()
        {
            if (m_Component == null || m_Wheel == null)
                return;

            m_Component.Applied += OnApplied;
            m_Wheel.SpeedIndexChanged += m_Component.Report;
        }

        void OnDisable()
        {
            if (m_Component == null || m_Wheel == null)
                return;

            m_Component.Applied -= OnApplied;
            m_Wheel.SpeedIndexChanged -= m_Component.Report;
        }

        void Start()
        {
            if (m_Component != null && m_Wheel != null)
                m_Wheel.SetSpeedIndex(m_Component.Value);
        }

        void OnApplied(SatelliteComponent component)
        {
            m_Wheel.SetSpeedIndex(component.Value);
        }
    }
}

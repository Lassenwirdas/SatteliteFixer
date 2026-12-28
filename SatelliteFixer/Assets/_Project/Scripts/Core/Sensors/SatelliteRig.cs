using System;
using System.Collections.Generic;
using UnityEngine;

namespace SatelliteFixer.Core
{
    /// <summary>
    /// Root of a satellite (or test bed): the ordered list of its interactive parts and its sensors.
    /// A part's index in this list is its address in the game state (ComponentChanged, ComponentSnapshot),
    /// so the list must be the same on Quest and PC: both read it from the same prefab.
    /// Fill it with the context menu "Collect Components and Sensors" after changing the satellite.
    /// </summary>
    public class SatelliteRig : MonoBehaviour
    {
        [SerializeField, Tooltip("All interactive parts, in hierarchy order. The index is the part's network address.")]
        List<SatelliteComponent> m_Components = new List<SatelliteComponent>();

        [SerializeField, Tooltip("All sensors of this satellite.")]
        List<SatelliteSensor> m_Sensors = new List<SatelliteSensor>();

        /// <summary>
        /// Raised when the player changed a part on this device: (index, value). The network layer forwards it
        /// to the host as ComponentChanged.
        /// </summary>
        public event Action<int, int> ComponentReported;

        public IReadOnlyList<SatelliteComponent> Components => m_Components;
        public IReadOnlyList<SatelliteSensor> Sensors => m_Sensors;

        void OnEnable()
        {
            foreach (var component in m_Components)
            {
                if (component != null)
                    component.Reported += OnComponentReported;
            }
        }

        void OnDisable()
        {
            foreach (var component in m_Components)
            {
                if (component != null)
                    component.Reported -= OnComponentReported;
            }
        }

        public int IndexOf(SatelliteComponent component)
        {
            return m_Components.IndexOf(component);
        }

        public SatelliteSensor FindSensor(string sensorId)
        {
            return m_Sensors.Find(sensor => sensor != null && sensor.Definition != null && sensor.Definition.Id == sensorId);
        }

        /// <summary>
        /// Current value of every part, by index (ComponentSnapshot).
        /// </summary>
        public int[] GetValues()
        {
            var values = new int[m_Components.Count];
            for (var i = 0; i < values.Length; i++)
                values[i] = m_Components[i] != null ? m_Components[i].Value : 0;
            return values;
        }

        /// <summary>
        /// Sets one part from outside, e.g. from the host after a reconnect.
        /// </summary>
        public void ApplyValue(int index, int value)
        {
            if (index >= 0 && index < m_Components.Count && m_Components[index] != null)
                m_Components[index].Apply(value);
        }

        /// <summary>
        /// Sets all parts from a snapshot; missing entries are left as they are.
        /// </summary>
        public void ApplyValues(IReadOnlyList<int> values)
        {
            for (var i = 0; i < values.Count && i < m_Components.Count; i++)
                ApplyValue(i, values[i]);
        }

        /// <summary>
        /// Rebuilds both lists from the hierarchy. Called by the editor context menu; the order is the hierarchy order.
        /// </summary>
        public void CollectFromHierarchy()
        {
            m_Components = new List<SatelliteComponent>(GetComponentsInChildren<SatelliteComponent>(true));
            m_Sensors = new List<SatelliteSensor>(GetComponentsInChildren<SatelliteSensor>(true));
        }

        void OnComponentReported(SatelliteComponent component)
        {
            ComponentReported?.Invoke(IndexOf(component), component.Value);
        }
    }
}

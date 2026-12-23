using System;
using System.Collections.Generic;
using SatelliteFixer.Core;
using UnityEngine;

namespace SatelliteFixer.Astronaut
{
    /// <summary>
    /// Test tool: applies disturbances to sensors as set in the inspector, live in play mode.
    /// Stands in for the faults until the host's fault logic sets them (via <see cref="SatelliteSensor.SetDisturbance"/>).
    /// </summary>
    public class SensorDisturbanceInjector : MonoBehaviour
    {
        [Serializable]
        public class Disturbance
        {
            [SerializeField, Tooltip("Sensor to disturb.")]
            SatelliteSensor m_Sensor;

            [SerializeField, Min(0), Tooltip("Channel index, e.g. 0 = X for the gyroscope.")]
            int m_Channel;

            [SerializeField, Tooltip("Offset on the channel, e.g. +3 °/s drift or +45 °C heat.")]
            float m_Value;

            public Disturbance(SatelliteSensor sensor, int channel, float value)
            {
                m_Sensor = sensor;
                m_Channel = channel;
                m_Value = value;
            }

            public SatelliteSensor Sensor => m_Sensor;
            public int Channel => m_Channel;
            public float Value => m_Value;
        }

        [SerializeField, Tooltip("Disturbances applied every frame. Change the values in play mode to test.")]
        List<Disturbance> m_Disturbances = new List<Disturbance>();

        void Update()
        {
            foreach (var disturbance in m_Disturbances)
            {
                if (disturbance.Sensor != null)
                    disturbance.Sensor.SetDisturbance(disturbance.Channel, disturbance.Value);
            }
        }
    }
}

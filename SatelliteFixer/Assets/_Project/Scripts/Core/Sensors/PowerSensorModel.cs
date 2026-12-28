using System.Collections.Generic;
using UnityEngine;

namespace SatelliteFixer.Core
{
    /// <summary>
    /// Power supply: bus voltage (channel 0) and battery charge (channel 1).
    /// Inputs are the cable ports of the battery; a port supplies its share of the voltage only when the plug
    /// whose number is the port's parameter sits in it. Faults lower the voltage or drain the charge.
    /// </summary>
    [CreateAssetMenu(menuName = "SatelliteFixer/Sensor Models/Power Supply", fileName = "PowerSensorModel")]
    public class PowerSensorModel : SensorModel
    {
        [SerializeField, Tooltip("Bus voltage (V) with all ports connected correctly.")]
        float m_NominalVoltage = 28f;

        [SerializeField, Tooltip("Battery charge (%) without faults.")]
        float m_NominalCharge = 100f;

        public override void Evaluate(IReadOnlyList<int> inputs, IReadOnlyList<int> parameters, IReadOnlyList<float> disturbance, float[] output)
        {
            var correct = 0;
            for (var i = 0; i < inputs.Count; i++)
            {
                if (i < parameters.Count && inputs[i] == parameters[i])
                    correct++;
            }

            var share = inputs.Count > 0 ? (float)correct / inputs.Count : 1f;
            if (output.Length > 0)
                output[0] = Mathf.Max(0f, m_NominalVoltage * share + Disturbance(disturbance, 0));
            if (output.Length > 1)
                output[1] = Mathf.Clamp(m_NominalCharge + Disturbance(disturbance, 1), 0f, 100f);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace SatelliteFixer.Core
{
    /// <summary>
    /// Thermal control: temperature (channel 0). A fault adds heat; switching the cooling on (input 0 = 1)
    /// removes most of it.
    /// </summary>
    [CreateAssetMenu(menuName = "SatelliteFixer/Sensor Models/Thermal", fileName = "ThermalSensorModel")]
    public class ThermalSensorModel : SensorModel
    {
        [SerializeField, Tooltip("Temperature (°C) without faults.")]
        float m_NominalTemperature = 20f;

        [SerializeField, Range(0f, 1f), Tooltip("Share of the fault heat that remains with the cooling switched on.")]
        float m_RemainingHeatWithCooling = 0.1f;

        public override void Evaluate(IReadOnlyList<int> inputs, IReadOnlyList<int> parameters, IReadOnlyList<float> disturbance, float[] output)
        {
            if (output.Length == 0)
                return;

            var coolingOn = inputs.Count > 0 && inputs[0] == 1;
            var heat = Disturbance(disturbance, 0);
            output[0] = m_NominalTemperature + (coolingOn ? heat * m_RemainingHeatWithCooling : heat);
        }
    }
}

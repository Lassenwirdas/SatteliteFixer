using System.Collections.Generic;
using UnityEngine;

namespace SatelliteFixer.Core
{
    /// <summary>
    /// Gyroscope of the attitude control: one rotation rate per axis (X, Y, Z).
    /// A fault makes the satellite drift; each reaction wheel counters the drift of its axis
    /// by a fixed rate per speed level above or below the neutral level. Input i is the wheel of channel i.
    /// </summary>
    [CreateAssetMenu(menuName = "SatelliteFixer/Sensor Models/Attitude (Gyroscope)", fileName = "AttitudeSensorModel")]
    public class AttitudeSensorModel : SensorModel
    {
        [SerializeField, Tooltip("Rotation rate (°/s) one speed level compensates. Drifts should be multiples of it, otherwise they can't be fully cancelled.")]
        float m_RatePerLevel = 3f;

        [SerializeField, Min(0), Tooltip("Speed level at which a wheel does not turn the satellite; the initial value of the wheel components.")]
        int m_NeutralLevel = 1;

        public override void Evaluate(IReadOnlyList<int> inputs, IReadOnlyList<int> parameters, IReadOnlyList<float> disturbance, float[] output)
        {
            for (var axis = 0; axis < output.Length; axis++)
            {
                var correction = axis < inputs.Count ? (inputs[axis] - m_NeutralLevel) * m_RatePerLevel : 0f;
                output[axis] = Disturbance(disturbance, axis) - correction;
            }
        }
    }
}

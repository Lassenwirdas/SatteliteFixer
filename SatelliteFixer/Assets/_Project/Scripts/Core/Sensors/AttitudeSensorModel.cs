using System.Collections.Generic;
using UnityEngine;

namespace SatelliteFixer.Core
{
    /// <summary>
    /// Gyroscope of the attitude control: one rotation rate per axis (X, Y, Z).
    /// A fault makes the satellite drift; each reaction wheel counters the drift of its axis
    /// by a fixed rate per wheel step. Input i is the wheel of channel i.
    /// </summary>
    [CreateAssetMenu(menuName = "SatelliteFixer/Sensor Models/Attitude (Gyroscope)", fileName = "AttitudeSensorModel")]
    public class AttitudeSensorModel : SensorModel
    {
        [SerializeField, Tooltip("Rotation rate (°/s) one wheel step compensates.")]
        float m_RatePerStep = 0.5f;

        [SerializeField, Min(2), Tooltip("Wheel steps per full turn; must match the wheels' adapters.")]
        int m_StepsPerTurn = 24;

        public override void Evaluate(IReadOnlyList<int> inputs, IReadOnlyList<int> parameters, IReadOnlyList<float> disturbance, float[] output)
        {
            for (var axis = 0; axis < output.Length; axis++)
            {
                var correction = axis < inputs.Count ? SignedSteps(inputs[axis]) * m_RatePerStep : 0f;
                output[axis] = Disturbance(disturbance, axis) - correction;
            }
        }

        /// <summary>
        /// Wheel step as a signed offset from the start position, e.g. 23 of 24 steps is -1.
        /// </summary>
        int SignedSteps(int step)
        {
            var wrapped = ((step % m_StepsPerTurn) + m_StepsPerTurn) % m_StepsPerTurn;
            return wrapped > m_StepsPerTurn / 2 ? wrapped - m_StepsPerTurn : wrapped;
        }
    }
}

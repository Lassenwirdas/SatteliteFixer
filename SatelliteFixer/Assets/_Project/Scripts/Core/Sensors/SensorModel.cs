using System.Collections.Generic;
using UnityEngine;

namespace SatelliteFixer.Core
{
    /// <summary>
    /// How a sensor computes its channel values from the values of its input parts and the active disturbances
    /// (faults). Pure function of integers and floats, so the Quest (displays) and the PC (telemetry, fault checks)
    /// compute exactly the same numbers without sending them over the network.
    /// </summary>
    public abstract class SensorModel : ScriptableObject
    {
        /// <summary>
        /// Computes one value per channel into <paramref name="output"/>.
        /// </summary>
        /// <param name="inputs">Current values of the sensor's input parts, in the order of its input list.</param>
        /// <param name="parameters">The fixed parameter of each input, e.g. the expected plug number of a cable port.</param>
        /// <param name="disturbance">Offset per channel caused by faults; 0 when nothing is broken.</param>
        /// <param name="output">One slot per channel of the sensor definition.</param>
        public abstract void Evaluate(IReadOnlyList<int> inputs, IReadOnlyList<int> parameters, IReadOnlyList<float> disturbance, float[] output);

        protected static float Disturbance(IReadOnlyList<float> disturbance, int channel)
        {
            return channel < disturbance.Count ? disturbance[channel] : 0f;
        }
    }
}

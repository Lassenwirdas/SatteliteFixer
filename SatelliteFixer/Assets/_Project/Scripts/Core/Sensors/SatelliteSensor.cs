using System;
using System.Collections.Generic;
using UnityEngine;

namespace SatelliteFixer.Core
{
    /// <summary>
    /// One input of a sensor: a part whose value the sensor model reads, plus a fixed parameter for that input
    /// (e.g. the plug number a cable port expects).
    /// </summary>
    [Serializable]
    public class SensorInput
    {
        [SerializeField, Tooltip("The part whose value is read.")]
        SatelliteComponent m_Component;

        [SerializeField, Tooltip("Fixed parameter for the sensor model, e.g. the expected plug number of a cable port.")]
        int m_Parameter;

        public SensorInput(SatelliteComponent component, int parameter)
        {
            m_Component = component;
            m_Parameter = parameter;
        }

        public SatelliteComponent Component => m_Component;
        public int Parameter => m_Parameter;
    }

    /// <summary>
    /// A sensor on a satellite (e.g. gyroscope, power supply, thermal control). Its state is computed by the
    /// <see cref="SensorModel"/> from its input parts and the disturbances that faults set, and it provides
    /// the display state of each channel. The computation also works on the prefab asset, so the PC host can
    /// evaluate sensors from synced part values without spawning the satellite (<see cref="Evaluate"/>).
    /// </summary>
    public class SatelliteSensor : MonoBehaviour
    {
        [SerializeField, Tooltip("What this sensor is: name, handbook text and its measured channels.")]
        SensorDefinition m_Definition;

        [SerializeField, Tooltip("How the channel values are computed from the inputs.")]
        SensorModel m_Model;

        [SerializeField, Tooltip("Parts the model reads, in the order the model expects them.")]
        List<SensorInput> m_Inputs = new List<SensorInput>();

        float[] m_Disturbance = Array.Empty<float>();
        SensorState m_State;
        bool m_Subscribed;

        /// <summary>
        /// Raised whenever an input or a disturbance changed and the state was recomputed.
        /// </summary>
        public event Action<SatelliteSensor> StateChanged;

        public SensorDefinition Definition => m_Definition;
        public SensorModel Model => m_Model;
        public IReadOnlyList<SensorInput> Inputs => m_Inputs;
        public IReadOnlyList<float> Disturbance => m_Disturbance;
        public int ChannelCount => m_Definition != null ? m_Definition.Channels.Count : 0;

        /// <summary>
        /// The current state, computed from the live part values.
        /// </summary>
        public SensorState State
        {
            get
            {
                if (m_State == null)
                    Recalculate();
                return m_State;
            }
        }

        void OnEnable()
        {
            if (m_Disturbance.Length != ChannelCount)
                m_Disturbance = new float[ChannelCount];

            Subscribe();
            Recalculate();
        }

        void OnDisable()
        {
            Unsubscribe();
        }

        /// <summary>
        /// Sets the fault offset of one channel, e.g. a drift of +3 °/s on the X axis.
        /// </summary>
        public void SetDisturbance(int channel, float value)
        {
            if (m_Disturbance.Length != ChannelCount)
                m_Disturbance = new float[ChannelCount];
            if (channel < 0 || channel >= m_Disturbance.Length || Mathf.Approximately(m_Disturbance[channel], value))
                return;

            m_Disturbance[channel] = value;
            Recalculate();
        }

        public void ClearDisturbances()
        {
            m_Disturbance = new float[ChannelCount];
            Recalculate();
        }

        /// <summary>
        /// What a display shows for a channel: label, value and unit, coloured by the channel's status.
        /// </summary>
        public SensorDisplayState GetDisplayState(int channel, bool withLabel = true, bool withUnit = true)
        {
            var state = State;
            if (m_Definition == null || channel < 0 || channel >= state.Values.Length)
                return new SensorDisplayState(string.Empty, SensorStatus.Nominal);

            var definition = m_Definition.Channels[channel];
            var text = definition.FormatValue(state.Values[channel]);
            if (withLabel && !string.IsNullOrEmpty(definition.Label))
                text = definition.Label + " " + text;
            if (withUnit && !string.IsNullOrEmpty(definition.Unit))
                text += " " + definition.Unit;
            return new SensorDisplayState(text, state.ChannelStatus[channel]);
        }

        /// <summary>
        /// Computes the state for the given part values and disturbances without touching this sensor's live state.
        /// Works on a prefab asset too, e.g. on the host with values from the game state.
        /// </summary>
        public SensorState Evaluate(Func<SatelliteComponent, int> valueOf, IReadOnlyList<float> disturbance)
        {
            var state = new SensorState(ChannelCount);
            if (m_Model == null || ChannelCount == 0)
                return state;

            var values = new int[m_Inputs.Count];
            var parameters = new int[m_Inputs.Count];
            for (var i = 0; i < m_Inputs.Count; i++)
            {
                var component = m_Inputs[i].Component;
                values[i] = component != null ? valueOf(component) : 0;
                parameters[i] = m_Inputs[i].Parameter;
            }

            m_Model.Evaluate(values, parameters, disturbance ?? Array.Empty<float>(), state.Values);

            var worst = SensorStatus.Nominal;
            for (var channel = 0; channel < state.Values.Length; channel++)
            {
                var status = m_Definition.Channels[channel].Classify(state.Values[channel]);
                state.ChannelStatus[channel] = status;
                if (status > worst)
                    worst = status;
            }

            state.Status = worst;
            return state;
        }

        void Recalculate()
        {
            m_State = Evaluate(component => component.Value, m_Disturbance);
            StateChanged?.Invoke(this);
        }

        void Subscribe()
        {
            if (m_Subscribed)
                return;

            foreach (var input in m_Inputs)
            {
                if (input.Component != null)
                    input.Component.ValueChanged += OnInputChanged;
            }

            m_Subscribed = true;
        }

        void Unsubscribe()
        {
            if (!m_Subscribed)
                return;

            foreach (var input in m_Inputs)
            {
                if (input.Component != null)
                    input.Component.ValueChanged -= OnInputChanged;
            }

            m_Subscribed = false;
        }

        void OnInputChanged(SatelliteComponent component)
        {
            Recalculate();
        }
    }
}

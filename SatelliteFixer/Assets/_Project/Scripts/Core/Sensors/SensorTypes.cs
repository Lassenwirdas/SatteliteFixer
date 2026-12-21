using System;
using System.Globalization;
using UnityEngine;

namespace SatelliteFixer.Core
{
    /// <summary>
    /// What kind of interactive part a <see cref="SatelliteComponent"/> is, and so what its integer value means.
    /// </summary>
    public enum ComponentKind
    {
        /// <summary>Value counts the presses.</summary>
        Button,

        /// <summary>Value is 0 (off) or 1 (on).</summary>
        Switch,

        /// <summary>Value is the wheel angle in steps, 0 to steps per turn - 1.</summary>
        Wheel,

        /// <summary>Value is the number of the plug in this socket, -1 if empty.</summary>
        CablePort,

        /// <summary>Value is 0 (removed) or 1 (inserted).</summary>
        Battery,
    }

    public enum SensorStatus
    {
        Nominal,
        Warning,
        Fault,
    }

    /// <summary>
    /// One measured value of a sensor, e.g. the X-axis deviation of a gyroscope.
    /// Part of the <see cref="SensorDefinition"/>, in the order the sensor model computes the values.
    /// </summary>
    [Serializable]
    public class SensorChannel
    {
        [SerializeField, Tooltip("Stable ID, e.g. rate-x. Used by faults and telemetry.")]
        string m_Id;

        [SerializeField, Tooltip("Short label shown on displays and in the operator UI, e.g. X.")]
        string m_Label;

        [SerializeField, Tooltip("Unit, e.g. °/s, V, %, °C.")]
        string m_Unit;

        [SerializeField, Tooltip("Value when everything is fine.")]
        float m_Nominal;

        [SerializeField, Min(0f), Tooltip("Deviation from nominal from which the channel shows a warning.")]
        float m_WarningDeviation = 1f;

        [SerializeField, Min(0f), Tooltip("Deviation from nominal from which the channel shows a fault.")]
        float m_FaultDeviation = 2f;

        [SerializeField, Range(0, 3), Tooltip("Decimal places on displays.")]
        int m_Decimals = 1;

        public SensorChannel()
        {
        }

        public SensorChannel(string id, string label, string unit, float nominal, float warningDeviation, float faultDeviation, int decimals)
        {
            m_Id = id;
            m_Label = label;
            m_Unit = unit;
            m_Nominal = nominal;
            m_WarningDeviation = warningDeviation;
            m_FaultDeviation = faultDeviation;
            m_Decimals = decimals;
        }

        public string Id => m_Id;
        public string Label => m_Label;
        public string Unit => m_Unit;
        public float Nominal => m_Nominal;
        public float WarningDeviation => m_WarningDeviation;
        public float FaultDeviation => m_FaultDeviation;
        public int Decimals => m_Decimals;

        public SensorStatus Classify(float value)
        {
            var deviation = Mathf.Abs(value - m_Nominal);
            if (deviation >= m_FaultDeviation)
                return SensorStatus.Fault;
            if (deviation >= m_WarningDeviation)
                return SensorStatus.Warning;
            return SensorStatus.Nominal;
        }

        /// <summary>
        /// The value as shown on a display, with the channel's decimals and an explicit sign if the nominal value is 0.
        /// </summary>
        public string FormatValue(float value)
        {
            var format = "0." + new string('0', m_Decimals);
            if (m_Decimals == 0)
                format = "0";
            return Mathf.Approximately(m_Nominal, 0f)
                ? value.ToString("+" + format + ";-" + format + ";" + format, k_DisplayCulture)
                : value.ToString(format, k_DisplayCulture);
        }

        // Same text on the operator PC and the Quest, whatever language the device is set to: German decimal comma,
        // built from the invariant culture so it does not depend on culture data being available on the device.
        static readonly NumberFormatInfo k_DisplayCulture = new NumberFormatInfo { NumberDecimalSeparator = ",", NegativeSign = "-", PositiveSign = "+" };
    }

    /// <summary>
    /// The computed state of a sensor: one value and status per channel, plus the worst status overall.
    /// </summary>
    public sealed class SensorState
    {
        public SensorState(int channelCount)
        {
            Values = new float[channelCount];
            ChannelStatus = new SensorStatus[channelCount];
        }

        public float[] Values { get; }
        public SensorStatus[] ChannelStatus { get; }
        public SensorStatus Status { get; internal set; }
    }

    /// <summary>
    /// What a display shows for one channel of a sensor: the text and the status that colours it.
    /// The same text is used on displays in VR and in the operator UI.
    /// </summary>
    public readonly struct SensorDisplayState
    {
        public SensorDisplayState(string text, SensorStatus status)
        {
            Text = text;
            Status = status;
        }

        public string Text { get; }
        public SensorStatus Status { get; }
    }
}

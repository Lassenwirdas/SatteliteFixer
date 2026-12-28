using System.Collections.Generic;
using System.Text;
using SatelliteFixer.Core;
using TMPro;
using UnityEngine;

namespace SatelliteFixer.Astronaut
{
    /// <summary>
    /// Shows the display state of one or more channels of a <see cref="SatelliteSensor"/> on a display model,
    /// one line per channel, coloured by the worst status of the shown channels.
    /// </summary>
    public class SensorDisplay : MonoBehaviour
    {
        [SerializeField, Tooltip("Sensor whose channels are shown.")]
        SatelliteSensor m_Sensor;

        [SerializeField, Tooltip("Channel indices to show, one line each.")]
        List<int> m_Channels = new List<int> { 0 };

        [SerializeField, Tooltip("Text on the display surface.")]
        TMP_Text m_Text;

        [SerializeField, Tooltip("Show the channel label (e.g. X) before the value.")]
        bool m_ShowLabel = true;

        [SerializeField, Tooltip("Show the unit after the value.")]
        bool m_ShowUnit = true;

        [SerializeField, Tooltip("Colour while all shown channels are nominal.")]
        Color m_NominalColor = new Color(0.35f, 1f, 0.45f);

        [SerializeField, Tooltip("Colour while a shown channel is in the warning range.")]
        Color m_WarningColor = new Color(1f, 0.75f, 0.2f);

        [SerializeField, Tooltip("Colour while a shown channel is faulty.")]
        Color m_FaultColor = new Color(1f, 0.3f, 0.25f);

        readonly StringBuilder m_Builder = new StringBuilder();

        void OnEnable()
        {
            if (m_Sensor == null)
                return;

            m_Sensor.StateChanged += Refresh;
            Refresh(m_Sensor);
        }

        void OnDisable()
        {
            if (m_Sensor != null)
                m_Sensor.StateChanged -= Refresh;
        }

        void Refresh(SatelliteSensor sensor)
        {
            if (m_Text == null)
                return;

            m_Builder.Clear();
            var worst = SensorStatus.Nominal;
            foreach (var channel in m_Channels)
            {
                var display = sensor.GetDisplayState(channel, m_ShowLabel, m_ShowUnit);
                if (m_Builder.Length > 0)
                    m_Builder.Append('\n');
                m_Builder.Append(display.Text);
                if (display.Status > worst)
                    worst = display.Status;
            }

            m_Text.text = m_Builder.ToString();
            m_Text.color = worst == SensorStatus.Fault ? m_FaultColor : worst == SensorStatus.Warning ? m_WarningColor : m_NominalColor;
        }
    }
}

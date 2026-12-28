using SatelliteFixer.Core;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace SatelliteFixer.Astronaut
{
    /// <summary>
    /// Connects a pressable button (<c>VRButtonPress</c>) to a <see cref="SatelliteComponent"/>.
    /// Wire <see cref="OnSelectEntered"/> or <see cref="Press"/> to the same interactable event that presses the button.
    /// </summary>
    public class ButtonComponentAdapter : MonoBehaviour
    {
        public enum PressMode
        {
            /// <summary>Each press adds 1 to the target (button counter, for key sequences).</summary>
            Count,

            /// <summary>Each press sets the target to a fixed value, e.g. cooling on = 1, off = 0.</summary>
            SetValue,
        }

        [SerializeField, Tooltip("Part the press changes.")]
        SatelliteComponent m_Target;

        [SerializeField, Tooltip("Count presses or set a fixed value.")]
        PressMode m_Mode = PressMode.Count;

        [SerializeField, Tooltip("Value to set in SetValue mode.")]
        int m_Value = 1;

        public void Press()
        {
            if (m_Target == null)
                return;

            m_Target.Report(m_Mode == PressMode.Count ? m_Target.Value + 1 : m_Value);
        }

        public void OnSelectEntered(SelectEnterEventArgs args)
        {
            Press();
        }
    }
}

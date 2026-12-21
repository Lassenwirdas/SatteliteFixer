using System;
using UnityEngine;

namespace SatelliteFixer.Core
{
    /// <summary>
    /// An interactive part of a satellite (button, switch, reaction wheel, cable port, battery) with one integer value.
    /// The value is what the game state syncs; positions and physics stay local.
    /// VR interaction scripts call <see cref="Report"/>; the network calls <see cref="Apply"/> after a reconnect,
    /// and adapters restore the part's look from <see cref="Applied"/>.
    /// </summary>
    public class SatelliteComponent : MonoBehaviour
    {
        [SerializeField, Tooltip("What kind of part this is. Defines what the value means.")]
        ComponentKind m_Kind;

        [SerializeField, Tooltip("Value at mission start, e.g. -1 for an empty cable port.")]
        int m_InitialValue;

        int m_Value;
        bool m_HasValue;

        /// <summary>
        /// Raised for every value change, whether it came from the player or from the network.
        /// </summary>
        public event Action<SatelliteComponent> ValueChanged;

        /// <summary>
        /// Raised when the player changed the value here. The network layer forwards these to the host.
        /// </summary>
        public event Action<SatelliteComponent> Reported;

        /// <summary>
        /// Raised when the value was set from outside (network, reconnect). Adapters update the visuals.
        /// </summary>
        public event Action<SatelliteComponent> Applied;

        public ComponentKind Kind => m_Kind;
        public int InitialValue => m_InitialValue;
        public int Value => m_HasValue ? m_Value : m_InitialValue;

        /// <summary>
        /// Called by the interaction on this device when the player changed the part.
        /// </summary>
        public void Report(int value)
        {
            if (!SetValue(value))
                return;

            Reported?.Invoke(this);
            ValueChanged?.Invoke(this);
        }

        /// <summary>
        /// Sets the value without it counting as a player action, e.g. from the host after a reconnect.
        /// </summary>
        public void Apply(int value)
        {
            if (!SetValue(value))
                return;

            Applied?.Invoke(this);
            ValueChanged?.Invoke(this);
        }

        /// <summary>
        /// Back to <see cref="InitialValue"/>, e.g. for a new mission.
        /// </summary>
        public void ResetValue()
        {
            Apply(m_InitialValue);
        }

        bool SetValue(int value)
        {
            if (value == Value)
                return false;

            m_Value = value;
            m_HasValue = true;
            return true;
        }
    }
}

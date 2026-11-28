using System.Net;
using System.Net.Sockets;
using SatelliteFixer.Network;
using TMPro;
using UnityEngine;

namespace SatelliteFixer.Astronaut
{
    /// <summary>
    /// Fallback in the VR lobby when discovery does not find the host (e.g. school Wi-Fi blocks broadcasts):
    /// the astronaut types the PC's IP shown in the PC lobby and connects.
    /// Wire the key buttons to <see cref="Append"/>, <see cref="Backspace"/> and <see cref="Connect"/>.
    /// </summary>
    public class IpKeypad : MonoBehaviour
    {
        const int k_MaxLength = 15;

        [SerializeField, Tooltip("Small button that opens the keypad before it opens by itself.")]
        GameObject m_OpenButton;

        [SerializeField, Tooltip("The keypad with display and keys.")]
        GameObject m_KeypadPanel;

        [SerializeField, Tooltip("Shows the typed address or a hint.")]
        TMP_Text m_Display;

        [SerializeField, Min(0f), Tooltip("Opens the keypad by itself after this many seconds without a connection.")]
        float m_AutoOpenAfterSeconds = 10f;

        string m_Input = string.Empty;
        bool m_Open;
        bool m_WasConnected;
        float m_DisconnectedSince;

        /// <summary>
        /// True while the keypad panel is shown.
        /// </summary>
        public bool IsOpen => m_Open && m_KeypadPanel.activeSelf;

        void Start()
        {
            m_DisconnectedSince = Time.unscaledTime;
            Refresh();
        }

        void Update()
        {
            var sync = GameStateSync.Active;
            var connected = sync != null && sync.IsPeerConnected;

            if (connected)
            {
                m_Open = false;
            }
            else
            {
                if (m_WasConnected)
                    m_DisconnectedSince = Time.unscaledTime;

                if (!m_Open && Time.unscaledTime - m_DisconnectedSince >= m_AutoOpenAfterSeconds)
                    m_Open = true;
            }

            m_WasConnected = connected;
            m_OpenButton.SetActive(!connected && !m_Open);
            m_KeypadPanel.SetActive(!connected && m_Open);
        }

        public void Open()
        {
            m_Open = true;
        }

        /// <summary>
        /// Adds a digit or a dot.
        /// </summary>
        public void Append(string character)
        {
            if (m_Input.Length >= k_MaxLength)
                return;

            m_Input += character;
            Refresh();
        }

        public void Backspace()
        {
            if (m_Input.Length > 0)
                m_Input = m_Input.Substring(0, m_Input.Length - 1);

            Refresh();
        }

        public void Connect()
        {
            if (!IsValidIPv4(m_Input))
            {
                m_Display.text = "Ungültige IP – z. B. 192.168.0.10";
                return;
            }

            var session = Session.Session.Instance;
            if (session == null)
            {
                Debug.LogWarning("IpKeypad: no session to connect with.", this);
                return;
            }

            session.ConnectTo(m_Input);
            m_Display.text = $"Verbinde mit {m_Input} …";
        }

        void Refresh()
        {
            m_Display.text = m_Input.Length > 0 ? m_Input : "IP von Mission Control eingeben";
        }

        static bool IsValidIPv4(string text)
        {
            return text.Split('.').Length == 4
                && IPAddress.TryParse(text, out var address)
                && address.AddressFamily == AddressFamily.InterNetwork;
        }
    }
}

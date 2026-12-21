using SatelliteFixer.Core;
using UnityEngine;

namespace SatelliteFixer.Astronaut
{
    /// <summary>
    /// Connects a cable socket (<c>CableSocket</c>) to its <see cref="SatelliteComponent"/>: the value is the
    /// number of the plug in the socket (its <c>plugID</c>), -1 when empty. An applied value plugs the matching
    /// plug in or pulls the current one out. Plugs are searched in the same <see cref="SatelliteRig"/>.
    /// </summary>
    public class CablePortAdapter : MonoBehaviour
    {
        public const int Empty = -1;

        [SerializeField, Tooltip("Part whose value is the plug number in this socket.")]
        SatelliteComponent m_Component;

        [SerializeField, Tooltip("The socket this adapter watches.")]
        CableSocket m_Socket;

        CablePlug[] m_Plugs = new CablePlug[0];

        void Start()
        {
            var root = GetComponentInParent<SatelliteRig>();
            m_Plugs = root != null ? root.GetComponentsInChildren<CablePlug>(true) : FindObjectsByType<CablePlug>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var plug in m_Plugs)
            {
                plug.Connected += OnPlugConnected;
                plug.Disconnected += OnPlugDisconnected;
            }

            if (m_Component != null)
                m_Component.Applied += OnApplied;
        }

        void OnDestroy()
        {
            foreach (var plug in m_Plugs)
            {
                if (plug == null)
                    continue;
                plug.Connected -= OnPlugConnected;
                plug.Disconnected -= OnPlugDisconnected;
            }

            if (m_Component != null)
                m_Component.Applied -= OnApplied;
        }

        public static int PlugNumber(CablePlug plug)
        {
            return plug != null && int.TryParse(plug.plugID, out var number) ? number : 0;
        }

        void OnPlugConnected(CablePlug plug, CableSocket socket)
        {
            if (socket == m_Socket && m_Component != null)
                m_Component.Report(PlugNumber(plug));
        }

        void OnPlugDisconnected(CablePlug plug, CableSocket socket)
        {
            if (socket == m_Socket && m_Component != null && m_Component.Value == PlugNumber(plug))
                m_Component.Report(Empty);
        }

        void OnApplied(SatelliteComponent component)
        {
            foreach (var plug in m_Plugs)
            {
                if (plug.ConnectedSocket == m_Socket && PlugNumber(plug) != component.Value)
                    plug.Disconnect();
            }

            if (component.Value == Empty)
                return;

            foreach (var plug in m_Plugs)
            {
                if (PlugNumber(plug) == component.Value && plug.ConnectedSocket != m_Socket)
                {
                    plug.ConnectTo(m_Socket);
                    return;
                }
            }
        }
    }
}

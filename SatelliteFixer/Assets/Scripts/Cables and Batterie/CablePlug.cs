using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(XRGrabInteractable))]
public class CablePlug : MonoBehaviour
{
    public string plugID = "1";
    public float snapDistance = 0.20f;

    private Rigidbody rb;
    private XRGrabInteractable grabInteractable;
    private CableSocket nearbySocket;

    private bool isConnected;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        grabInteractable.selectExited.AddListener(OnReleased);
        grabInteractable.selectEntered.AddListener(OnSelectEntered);
    }

    private void OnDisable()
    {
        grabInteractable.selectExited.RemoveListener(OnReleased);
        grabInteractable.selectEntered.RemoveListener(OnSelectEntered);
    }

    private void OnTriggerEnter(Collider other)
    {
        FindSocket(other);
    }

    private void OnTriggerStay(Collider other)
    {
        FindSocket(other);
    }

    private void OnTriggerExit(Collider other)
    {
        CableSocket socket = other.GetComponentInParent<CableSocket>();

        if (socket != null && socket == nearbySocket)
        {
            nearbySocket = null;
            Debug.Log("SnapZone verlassen.");
        }
    }

    private void FindSocket(Collider other)
    {
        if (isConnected)
            return;

        CableSocket socket = other.GetComponentInParent<CableSocket>();

        if (socket == null)
            return;

        nearbySocket = socket;
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        if (isConnected)
            return;

        if (nearbySocket == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            nearbySocket.snapPoint.position
        );

        if (distance > snapDistance)
            return;

        ConnectToSocket();
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (!isConnected)
            return;

        isConnected = false;
        nearbySocket = null;

        rb.isKinematic = false;
    }

    private void ConnectToSocket()
    {
        bool correctConnection =
            nearbySocket.socketID == plugID;

        transform.SetPositionAndRotation(
            nearbySocket.snapPoint.position,
            nearbySocket.snapPoint.rotation
        );

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        isConnected = true;


        //WICHTIG: Für Später zum testen, ob Kabel korrekt angeschlossen sind
        if (correctConnection)
        {
            Debug.Log("KORREKTER ANSCHLUSS!");
        }
        else
        {
            Debug.Log("FALSCHER ANSCHLUSS!");
        }
    }
}

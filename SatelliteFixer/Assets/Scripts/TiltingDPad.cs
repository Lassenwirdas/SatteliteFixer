
using System.Collections;
using UnityEngine;

public class TiltingDPad : MonoBehaviour
{
    [Header("Tilt Settings")]
    [SerializeField] private float tiltAngle = 15f;
    [SerializeField] private float animationSpeed = 10f;

    [Header("Pivot Orientations")]
    [SerializeField] private Vector3 upDownOrientation =
        new Vector3(-90f, -90f, 90f);

    [SerializeField] private Vector3 leftRightOrientation =
        new Vector3(-90f, 0f, 0f);

    private Quaternion neutralRotation;
    private Vector3 upDownAxis;
    private Vector3 leftRightAxis;
    private Coroutine tiltCoroutine;

    private void Awake()
    {
        neutralRotation = transform.localRotation;

        upDownAxis =
            Quaternion.Euler(upDownOrientation) * Vector3.right;

        leftRightAxis =
            Quaternion.Euler(
                0f,
                leftRightOrientation.y,
                leftRightOrientation.z
            ) * Vector3.right;
    }

    public void PressUp()
    {
        Tilt(leftRightAxis, tiltAngle);
    }

    public void PressDown()
    {
        Tilt(leftRightAxis, -tiltAngle);
    }

    public void PressLeft()
    {
        Tilt(upDownAxis, -tiltAngle);
    }

    public void PressRight()
    {
        Tilt(upDownAxis, tiltAngle);
    }

    public void ReturnToCenter()
    {
        StartTiltAnimation(neutralRotation);
    }

    private void Tilt(Vector3 axis, float angle)
    {
        Quaternion targetRotation =
            Quaternion.AngleAxis(angle, axis) * neutralRotation;

        StartTiltAnimation(targetRotation);
    }

    private void StartTiltAnimation(Quaternion targetRotation)
    {
        if (tiltCoroutine != null)
        {
            StopCoroutine(tiltCoroutine);
        }

        tiltCoroutine = StartCoroutine(AnimateTilt(targetRotation));
    }

    private IEnumerator AnimateTilt(Quaternion targetRotation)
    {
        while (Quaternion.Angle(
            transform.localRotation, targetRotation) > 0.1f)
        {
            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                targetRotation,
                Time.deltaTime * animationSpeed
            );

            yield return null;
        }

        transform.localRotation = targetRotation;
        tiltCoroutine = null;
    }
}

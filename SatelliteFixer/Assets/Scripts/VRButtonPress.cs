using UnityEngine;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit;

public class VRButtonPress : MonoBehaviour
{
    [Header("Button Movement")]
    [SerializeField] private Transform buttonAxis;
    [SerializeField] private Vector3 pressDirection = Vector3.down;
    [SerializeField] private float pressDistance = 0.015f;
    [SerializeField] private float movementDuration = 0.1f;

    private Vector3 initialPosition;
    private Vector3 pressedPosition;

    private Coroutine movementCoroutine;

    private void Start()
    {
        initialPosition = buttonAxis.localPosition;
        pressedPosition = initialPosition + pressDirection.normalized * pressDistance;
    }

    public void Press()
    {
        MoveButton(pressedPosition);
    }

    public void Release()
    {
        MoveButton(initialPosition);
    }

    private void MoveButton(Vector3 targetPosition)
    {
        if (movementCoroutine != null)
        {
            StopCoroutine(movementCoroutine);
        }

        movementCoroutine = StartCoroutine(
            AnimateButton(targetPosition)
        );
    }

    private IEnumerator AnimateButton(Vector3 targetPosition)
    {
        Vector3 startPosition = buttonAxis.localPosition;
        float elapsedTime = 0f;

        while (elapsedTime < movementDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = elapsedTime / movementDuration;

            buttonAxis.localPosition = Vector3.Lerp(
                startPosition,
                targetPosition,
                progress
            );

            yield return null;
        }

        buttonAxis.localPosition = targetPosition;
        movementCoroutine = null;
    }
}

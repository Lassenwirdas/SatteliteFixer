using UnityEngine;

public class RotatableKnowController : MonoBehaviour
{
    [SerializeField] private RotatableKnob amplitudeKnob;
    [SerializeField] private RotatableKnob periodLengthKnob;
    public float amplitude;
    public float periodLength;

    void Start(){}


    // given sine function y = a * sin((2 * PI / b) * (x - c)) + d with
    // a = amplitude
    // b = periodLength
    void Update()
    {
        float t1 = (amplitudeKnob.currentAngle - amplitudeKnob.minRotationAngle) / (amplitudeKnob.maxRotationAngle - amplitudeKnob.minRotationAngle);
        float t2 = (periodLengthKnob.currentAngle - periodLengthKnob.minRotationAngle) / (periodLengthKnob.maxRotationAngle - periodLengthKnob.minRotationAngle);

        amplitude = Mathf.Round((0.1f + t1 * 4.9f) * 10f) / 10f;
        periodLength = Mathf.Round((0.5f + t2 * 7.5f) * 10f) / 10f;
        Debug.Log("amplitude:" + amplitude);
        Debug.Log("periodLength:" + periodLength);
    }
}

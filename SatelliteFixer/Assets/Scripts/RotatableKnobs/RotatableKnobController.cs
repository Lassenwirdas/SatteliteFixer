using UnityEngine;

public class RotatableKnowController : MonoBehaviour
{
    [SerializeField] private RotatableKnob amplitudeKnob;
    [SerializeField] private RotatableKnob periodLengthKnob;
    [SerializeField] private Oscilloscope Oscilloscope;
    public float amplitude;
    public float periodLength;

    void Start(){}


    // given sine function y = a * sin((2 * PI / b) * (x - c)) + d with
    // a = amplitude
    // b = periodLength
    void Update()
    {
        float t1 = Mathf.InverseLerp(
            amplitudeKnob.minRotationAngle,
            amplitudeKnob.maxRotationAngle,
            amplitudeKnob.currentAngle
        );

        float t2 = Mathf.InverseLerp(
            periodLengthKnob.minRotationAngle,
            periodLengthKnob.maxRotationAngle,
            periodLengthKnob.currentAngle
        );

        amplitude = Mathf.Lerp(0.1f, 0.7f, t1);
        periodLength = Mathf.Lerp(0.5f, 3f, t2);

        Oscilloscope.amplitude = amplitude;
        Oscilloscope.frequency = periodLength;
    }
}

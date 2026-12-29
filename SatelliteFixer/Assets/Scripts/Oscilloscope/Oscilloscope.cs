
using UnityEngine;

public class Oscilloscope : MonoBehaviour
{
    public LineRenderer line;

    [Header("Signal")]
    public float amplitude = 0.6f;
    public float frequency = 2f;
    public float speed = 2f;

    [Header("Display")]
    public int resolution = 200;
    public float width = 2.48f;

    private float timeOffset = 0f;

    void Start()
    {
        line.useWorldSpace = false;
    }

    void Update()
    {
        timeOffset += Time.deltaTime * speed;

        // Mehr Punkte bei höherer Frequenz
        int points = Mathf.Max(
            resolution,
            Mathf.CeilToInt(resolution * frequency / 2f)
        );

        line.positionCount = points;

        for (int i = 0; i < points; i++)
        {
            float t = (float)i / (points - 1);

            float x = t * width;

            float y = amplitude * Mathf.Sin(
                x * frequency * 2f * Mathf.PI - timeOffset
            );

            line.SetPosition(i, new Vector3(x, y, 0));
        }
    }

    public void SetFrequency(float value)
    {
        frequency = value;
    }

    public void SetAmplitude(float value)
    {
        amplitude = value;
    }
}

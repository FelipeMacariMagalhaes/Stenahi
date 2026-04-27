using UnityEngine;
public class CandleFlicker : MonoBehaviour
{
    public Light candleLight;
    public float minIntensity = 0.8f;
    public float maxIntensity = 1.5f;

    void Update()
    {
        candleLight.intensity = Random.Range(minIntensity, maxIntensity);
    }
}

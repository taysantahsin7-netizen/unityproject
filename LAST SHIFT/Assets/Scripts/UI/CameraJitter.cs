using UnityEngine;

public class CameraJitter : MonoBehaviour
{
    Vector3 startPos;

    [Header("Jitter Ayarlarý")]
    public float jitterAmount = 0.015f; // Çok küçük olsun
    public float jitterSpeed = 1.5f;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float x = Mathf.PerlinNoise(Time.time * jitterSpeed, 0f) - 0.5f;
        float y = Mathf.PerlinNoise(0f, Time.time * jitterSpeed) - 0.5f;

        Vector3 offset = new Vector3(x, y, 0) * jitterAmount;
        transform.localPosition = startPos + offset;
    }
}

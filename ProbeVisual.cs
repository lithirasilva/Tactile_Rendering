using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ProbeVisual : MonoBehaviour
{
    public HapticProxy hapticProxy;
    public float colorScale = 1000f; // how fast color changes with force
    Renderer rend;
    Color baseColor;

    void Start()
    {
        rend = GetComponent<Renderer>();
        baseColor = rend.material.color;
    }

    void Update()
    {
        if (hapticProxy == null) return;
        float t = Mathf.Clamp01(hapticProxy.ForceMagnitude / colorScale);
        rend.material.color = Color.Lerp(baseColor, Color.red, t);
        float s = 1f + 0.12f * t;
        transform.localScale = Vector3.one * s;
    }
}

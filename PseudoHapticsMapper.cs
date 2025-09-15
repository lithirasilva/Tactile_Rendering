using UnityEngine;

// Moves the visible 'Probe' toward the raw mouse target but slows it down
// when the virtual force grows (the C/D ratio trick).
public class PseudoHapticsMapper : MonoBehaviour
{
    public ProbeInput probeInput;         // reference to the script that computes raw target
    public Transform probeTransform;      // the visible probe (this.transform is fine)
    public HapticProxy hapticProxy;       // used to read the computed force
    public float baseMoveSpeed = 40f;     // responsiveness
    public float alpha = 0.02f;           // how strongly force slows the pointer (tune this)

    void Start()
    {
        if (probeInput == null) probeInput = FindObjectOfType<ProbeInput>();
        if (probeTransform == null) probeTransform = this.transform;
    }

    void Update()
    {
        if (probeInput == null) return;

        Vector3 raw = probeInput.RawTarget;
        float f = hapticProxy != null ? hapticProxy.ForceMagnitude : 0f;

        // control/display scale: higher force => slower probe
        float speedScale = 1f / (1f + alpha * f);

        // smooth approach
        float t = 1f - Mathf.Exp(-baseMoveSpeed * Time.deltaTime * speedScale);

        probeTransform.position = Vector3.Lerp(probeTransform.position, raw, t);
    }
}

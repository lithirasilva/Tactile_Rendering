using TMPro;
using UnityEngine;

public class HUDUpdater : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI hudText;
    public HapticProxy hapticProxy;

    void Update()
    {
        if (hudText != null && hapticProxy != null)
        {
            string matName = hapticProxy.CurrentSurfaceName;   // you’ll add this in HapticProxy
            float stiffness = hapticProxy.CurrentStiffness;
            float damping = hapticProxy.CurrentDamping;
            float friction = hapticProxy.CurrentFriction;

            float fps = 1f / Time.deltaTime;

            hudText.text =
                $"Material: {matName}\n" +
                $"Force: {hapticProxy.ForceMagnitude:F2}\n" +
                $"Stiffness: {stiffness}\n" +
                $"Damping: {damping}\n" +
                $"Friction: {friction}\n" +
                $"FPS: {fps:F1}";
        }
    }
}

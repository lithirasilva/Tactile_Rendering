using UnityEngine;

public class MaterialSwitcher : MonoBehaviour
{
    [Header("Haptic Proxy Reference")]
    public HapticProxy hapticProxy;

    [Header("Material Presets")]
    public MaterialPreset woodPreset;
    public MaterialPreset metalPreset;
    public MaterialPreset rubberPreset;

    void Update()
    {
        if (hapticProxy == null) return;

        // Switch materials with keys 1, 2, 3
        if (Input.GetKeyDown(KeyCode.Alpha1) && woodPreset != null)
        {
            hapticProxy.SetMaterialPreset(woodPreset);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) && metalPreset != null)
        {
            hapticProxy.SetMaterialPreset(metalPreset);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) && rubberPreset != null)
        {
            hapticProxy.SetMaterialPreset(rubberPreset);
        }
    }
}

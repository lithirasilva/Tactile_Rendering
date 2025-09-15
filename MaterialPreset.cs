using UnityEngine;

[CreateAssetMenu(fileName = "MaterialPreset", menuName = "Haptics/MaterialPreset")]
public class MaterialPreset : ScriptableObject
{
    public float stiffness = 2000f; // k
    public float damping = 1f;      // b
    public float friction = 0.6f;   // mu
    public Color previewColor = Color.gray;
    public AudioClip slideClip;
}

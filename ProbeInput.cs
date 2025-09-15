using UnityEngine;

// Reads mouse and produces a world-space target point.
public class ProbeInput : MonoBehaviour
{
    public Camera mainCamera;
    public LayerMask snapLayerMask; // surfaces to raycast onto (Haptics)
    public float rayDistance = 100f;

    [HideInInspector] public Vector3 RawTarget;

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
    }

    void Update()
    {
        UpdateRawTarget();
    }

    void UpdateRawTarget()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, snapLayerMask))
        {
            RawTarget = hit.point;
        }
        else
        {
            // fallback: compute intersection with y=0 plane
            if (Mathf.Abs(ray.direction.y) > 0.001f)
            {
                float t = -ray.origin.y / ray.direction.y;
                RawTarget = ray.GetPoint(t);
            }
            else
            {
                RawTarget = ray.origin + ray.direction * 5f;
            }
        }
    }
}

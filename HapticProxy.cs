// // using UnityEngine;

// // // Simple proxy-based solver that computes a virtual force vector
// // // between the user probe and a constrained proxy position.

// // public class HapticProxy : MonoBehaviour
// // {
// //     public Transform probeTransform;        // the visible probe (user)
// //     public Transform proxyTransform;        // the simulated proxy (this.transform usually)
// //     public LayerMask hapticLayerMask;       // surfaces layer (Haptics)
// //     public MaterialPreset materialPreset;   // optional presets
    
// //     [Header("Dynamics")]
// //     public float stiffness = 2000f;
// //     public float damping = 1.0f;
// //     public float friction = 0.6f;
// //     public float mass = 1.0f;
// //     public float searchRadius = 0.2f;
// //     public float maxForce = 20000f;
// //     public float maxVelocity = 10f;

// //     [HideInInspector] public Vector3 Force;
// //     [HideInInspector] public float ForceMagnitude;

// //     // 🔹 New HUD fields
// //     [HideInInspector] public string CurrentSurfaceName = "Default";
// //     [HideInInspector] public float CurrentStiffness;
// //     [HideInInspector] public float CurrentDamping;
// //     [HideInInspector] public float CurrentFriction;

// //     Vector3 proxyVelocity;

// //     void Start()
// //     {
// //         if (proxyTransform == null) proxyTransform = this.transform;
// //         ApplyPreset();
// //     }

// //     void ApplyPreset()
// //     {
// //         if (materialPreset != null)
// //         {
// //             stiffness = materialPreset.stiffness;
// //             damping = materialPreset.damping;
// //             friction = materialPreset.friction;

// //             // 🔹 Update HUD values too
// //             CurrentSurfaceName = materialPreset.name;
// //             CurrentStiffness = stiffness;
// //             CurrentDamping = damping;
// //             CurrentFriction = friction;
// //         }
// //         else
// //         {
// //             // If no preset assigned
// //             CurrentSurfaceName = "Custom";
// //             CurrentStiffness = stiffness;
// //             CurrentDamping = damping;
// //             CurrentFriction = friction;
// //         }
// //     }
// //     public void SetMaterialPreset(MaterialPreset newPreset)
// // {
// //     if (newPreset != null)
// //     {
// //         materialPreset = newPreset;
// //         ApplyPreset(); // immediately apply new values
// //         Debug.Log("Material switched to: " + newPreset.name);
// //     }
// // }

// //     void FixedUpdate()
// //     {
// //         if (probeTransform == null) return;

// //         ApplyPreset();

// //         Vector3 desired = probeTransform.position;
// //         Vector3 d = desired - proxyTransform.position;         

// //         Vector3 spring = stiffness * d;                       
// //         Vector3 damp = -damping * proxyVelocity;
// //         Vector3 total = spring + damp;

// //         // find nearest surface within searchRadius
// //         Collider[] hits = Physics.OverlapSphere(proxyTransform.position, searchRadius, hapticLayerMask);
// //         if (hits.Length > 0)
// //         {
// //             Collider nearest = null;
// //             float bestDist = float.MaxValue;
// //             Vector3 nearestPoint = Vector3.zero;
// //             foreach (var col in hits)
// //             {
// //                 Vector3 p = col.ClosestPoint(proxyTransform.position);
// //                 float dist = Vector3.Distance(p, proxyTransform.position);
// //                 if (dist < bestDist)
// //                 {
// //                     bestDist = dist;
// //                     nearest = col;
// //                     nearestPoint = p;
// //                 }
// //             }

// //             if (nearest != null)
// //             {
// //                 // approximate a normal
// //                 Vector3 normal = (proxyTransform.position - nearestPoint).normalized;
// //                 float normalComp = Vector3.Dot(total, normal);

// //                 if (normalComp > 0f)
// //                 {
// //                     Vector3 tangentialVel = proxyVelocity - Vector3.Project(proxyVelocity, normal);
// //                     Vector3 frictionForce = -friction * normalComp * tangentialVel;
// //                     total += frictionForce;
// //                 }
// //             }
// //         }

// //         // clamp large forces
// //         if (total.magnitude > maxForce) total = total.normalized * maxForce;

// //         // integrate proxy dynamics
// //         Vector3 accel = total / mass;
// //         proxyVelocity += accel * Time.fixedDeltaTime;
// //         proxyVelocity = Vector3.ClampMagnitude(proxyVelocity, maxVelocity);
// //         proxyTransform.position += proxyVelocity * Time.fixedDeltaTime;

// //         Force = total;
// //         ForceMagnitude = Force.magnitude;

// //         Debug.DrawRay(proxyTransform.position, Force.normalized * Mathf.Min(ForceMagnitude * 0.001f, 2f), Color.red, 0.02f);
// //     }
// // }
// using UnityEngine;

// // Simple proxy-based solver that computes a virtual force vector
// // between the user probe and a constrained proxy position.

// public class HapticProxy : MonoBehaviour
// {
//     public Transform probeTransform;        // the visible probe (user)
//     public Transform proxyTransform;        // the simulated proxy (this.transform usually)
//     public LayerMask hapticLayerMask;       // surfaces layer (Haptics)
//     public MaterialPreset materialPreset;   // optional presets

//     [Header("Dynamics")]
//     public float stiffness = 2000f;
//     public float damping = 1.0f;
//     public float friction = 0.6f;
//     public float mass = 1.0f;
//     public float searchRadius = 0.2f;
//     public float maxForce = 20000f;
//     public float maxVelocity = 10f;

//     [Header("Transition Settings")]
//     public float transitionSpeed = 5f; // speed for smooth material changes

//     [HideInInspector] public Vector3 Force;
//     [HideInInspector] public float ForceMagnitude;

//     // HUD fields
//     [HideInInspector] public string CurrentSurfaceName = "Default";
//     [HideInInspector] public float CurrentStiffness;
//     [HideInInspector] public float CurrentDamping;
//     [HideInInspector] public float CurrentFriction;

//     Vector3 proxyVelocity;

//     void Start()
//     {
//         if (proxyTransform == null) proxyTransform = this.transform;
//         ApplyPreset();
//     }

//     void ApplyPreset()
//     {
//         if (materialPreset != null)
//         {
//             CurrentSurfaceName = materialPreset.name;
//             CurrentStiffness = materialPreset.stiffness;
//             CurrentDamping = materialPreset.damping;
//             CurrentFriction = materialPreset.friction;
//         }
//         else
//         {
//             CurrentSurfaceName = "Custom";
//             CurrentStiffness = stiffness;
//             CurrentDamping = damping;
//             CurrentFriction = friction;
//         }
//     }

//     // ----------------------------
//     // Runtime material switching
//     // ----------------------------
//     public void SetMaterialPreset(MaterialPreset newPreset)
//     {
//         if (newPreset != null)
//         {
//             materialPreset = newPreset;
//             ApplyPreset(); // immediately update HUD values
//             Debug.Log("Material switched to: " + newPreset.name);
//         }
//     }

//     void FixedUpdate()
//     {
//         if (probeTransform == null) return;

//         // Smoothly transition physics parameters
//         stiffness = Mathf.Lerp(stiffness, CurrentStiffness, transitionSpeed * Time.fixedDeltaTime);
//         damping = Mathf.Lerp(damping, CurrentDamping, transitionSpeed * Time.fixedDeltaTime);
//         friction = Mathf.Lerp(friction, CurrentFriction, transitionSpeed * Time.fixedDeltaTime);

//         // Compute desired force
//         Vector3 desired = probeTransform.position;
//         Vector3 d = desired - proxyTransform.position;

//         Vector3 spring = stiffness * d;
//         Vector3 damp = -damping * proxyVelocity;
//         Vector3 total = spring + damp;

//         // Detect nearest surface within searchRadius
//         Collider[] hits = Physics.OverlapSphere(proxyTransform.position, searchRadius, hapticLayerMask);
//         if (hits.Length > 0)
//         {
//             Collider nearest = null;
//             float bestDist = float.MaxValue;
//             Vector3 nearestPoint = Vector3.zero;

//             foreach (var col in hits)
//             {
//                 Vector3 p = col.ClosestPoint(proxyTransform.position);
//                 float dist = Vector3.Distance(p, proxyTransform.position);
//                 if (dist < bestDist)
//                 {
//                     bestDist = dist;
//                     nearest = col;
//                     nearestPoint = p;
//                 }
//             }

//             if (nearest != null)
//             {
//                 Vector3 normal = (proxyTransform.position - nearestPoint).normalized;
//                 float normalComp = Vector3.Dot(total, normal);

//                 if (normalComp > 0f)
//                 {
//                     Vector3 tangentialVel = proxyVelocity - Vector3.Project(proxyVelocity, normal);
//                     Vector3 frictionForce = -friction * normalComp * tangentialVel;
//                     total += frictionForce;
//                 }
//             }
//         }

//         // Clamp large forces
//         if (total.magnitude > maxForce) total = total.normalized * maxForce;

//         // Integrate proxy dynamics
//         Vector3 accel = total / mass;
//         proxyVelocity += accel * Time.fixedDeltaTime;
//         proxyVelocity = Vector3.ClampMagnitude(proxyVelocity, maxVelocity);
//         proxyTransform.position += proxyVelocity * Time.fixedDeltaTime;

//         // Save force info for HUD/Logger
//         Force = total;
//         ForceMagnitude = Force.magnitude;

//         Debug.DrawRay(proxyTransform.position, Force.normalized * Mathf.Min(ForceMagnitude * 0.001f, 2f), Color.red, 0.02f);
//     }
// }


using UnityEngine;

// HapticProxy: proxy-based solver with runtime material switching,
// smooth transitions, and manual force control via mouse buttons.

public class HapticProxy : MonoBehaviour
{
    public Transform probeTransform;        // the visible probe (user)
    public Transform proxyTransform;        // the simulated proxy (this.transform usually)
    public LayerMask hapticLayerMask;       // surfaces layer (Haptics)
    public MaterialPreset materialPreset;   // optional presets

    [Header("Dynamics")]
    public float stiffness = 2000f;
    public float damping = 1.0f;
    public float friction = 0.6f;
    public float mass = 1.0f;
    public float searchRadius = 0.2f;
    public float maxForce = 5000f;          // limit max force for stability
    public float maxVelocity = 2f;          // limit max velocity

    [Header("Transition Settings")]
    public float transitionSpeed = 5f;      // speed for smooth material changes

    [HideInInspector] public Vector3 Force;
    [HideInInspector] public float ForceMagnitude;

    [HideInInspector] public string CurrentSurfaceName = "Default";
    [HideInInspector] public float CurrentStiffness;
    [HideInInspector] public float CurrentDamping;
    [HideInInspector] public float CurrentFriction;

    Vector3 proxyVelocity;

    void Start()
    {
        if (proxyTransform == null) proxyTransform = this.transform;
        ApplyPreset();
    }

    // Apply current material preset to update HUD values
    void ApplyPreset()
    {
        if (materialPreset != null)
        {
            CurrentSurfaceName = materialPreset.name;
            CurrentStiffness = materialPreset.stiffness;
            CurrentDamping = materialPreset.damping;
            CurrentFriction = materialPreset.friction;
        }
        else
        {
            CurrentSurfaceName = "Custom";
            CurrentStiffness = stiffness;
            CurrentDamping = damping;
            CurrentFriction = friction;
        }
    }

    // Runtime material switching
    public void SetMaterialPreset(MaterialPreset newPreset)
    {
        if (newPreset != null)
        {
            materialPreset = newPreset;
            ApplyPreset();
            Debug.Log("Material switched to: " + newPreset.name);
        }
    }

    void FixedUpdate()
    {
        if (probeTransform == null) return;

        // Smoothly transition physics parameters
        stiffness = Mathf.Lerp(stiffness, CurrentStiffness, transitionSpeed * Time.fixedDeltaTime);
        damping = Mathf.Lerp(damping, CurrentDamping, transitionSpeed * Time.fixedDeltaTime);
        friction = Mathf.Lerp(friction, CurrentFriction, transitionSpeed * Time.fixedDeltaTime);

        // Compute desired spring-damper force
        Vector3 desired = probeTransform.position;
        Vector3 d = desired - proxyTransform.position;

        Vector3 spring = stiffness * d;
        Vector3 damp = -damping * proxyVelocity;
        Vector3 total = spring + damp;

        // Detect nearest surface
        Collider[] hits = Physics.OverlapSphere(proxyTransform.position, searchRadius, hapticLayerMask);

        if (hits.Length > 0)
        {
            // Find nearest point on collider
            Collider nearest = null;
            float bestDist = float.MaxValue;
            Vector3 nearestPoint = Vector3.zero;

            foreach (var col in hits)
            {
                Vector3 p = col.ClosestPoint(proxyTransform.position);
                float dist = Vector3.Distance(p, proxyTransform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    nearest = col;
                    nearestPoint = p;
                }
            }

            if (nearest != null)
            {
                Vector3 penetrationDir = (proxyTransform.position - nearestPoint).normalized;

                // ----- Manual Force Control -----
                proxyVelocity = Vector3.zero;

                float manualForce = 0f;
                if (Input.GetMouseButton(0)) manualForce += 1000f; // left click
                if (Input.GetMouseButton(1)) manualForce -= 1000f; // right click

                Vector3 appliedVelocity = (manualForce / mass) * penetrationDir * Time.fixedDeltaTime;
                proxyTransform.position += appliedVelocity;

                proxyVelocity = Vector3.ClampMagnitude(proxyVelocity, maxVelocity);
            }
        }
        else
        {
            // No contact: regular spring-damper motion
            Vector3 accel = total / mass;
            proxyVelocity += accel * Time.fixedDeltaTime;
            proxyVelocity = Vector3.ClampMagnitude(proxyVelocity, maxVelocity);
            proxyTransform.position += proxyVelocity * Time.fixedDeltaTime;
        }

        // Clamp total force magnitude
        if (total.magnitude > maxForce) total = total.normalized * maxForce;

        // Save force info for HUD/Logger
        Force = total;
        ForceMagnitude = Force.magnitude;

        Debug.DrawRay(proxyTransform.position, Force.normalized * Mathf.Min(ForceMagnitude * 0.001f, 2f), Color.red, 0.02f);
    }
}

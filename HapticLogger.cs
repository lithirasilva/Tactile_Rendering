using UnityEngine;
using System.IO;
using System;

public class HapticLogger : MonoBehaviour
{
    public HapticProxy proxy;
    private StreamWriter writer;
    private string logFileName;

    void Start()
    {
        if (proxy == null)
        {
            Debug.LogError("HapticLogger: No HapticProxy assigned!");
            return;
        }

        // Generate a unique filename: MaterialName_yyyyMMdd_HHmmss.csv
        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        logFileName = proxy.CurrentSurfaceName + "_" + timestamp + ".csv";

        string path = Path.Combine(Application.dataPath, logFileName);
        writer = new StreamWriter(path);

        // Write CSV header
        writer.WriteLine("Frame,Material,PenetrationDepth,ForceMagnitude,Stiffness,Damping,Friction,FPS");

        Debug.Log("HapticLogger: Writing log to " + path);
    }

    void FixedUpdate()
    {
        if (proxy == null || writer == null) return;

        float penetration = Vector3.Distance(proxy.probeTransform.position, proxy.proxyTransform.position);
        float fps = 1.0f / Time.deltaTime;

        writer.WriteLine(
            Time.frameCount + "," +
            proxy.CurrentSurfaceName + "," +
            penetration.ToString("F4") + "," +
            proxy.ForceMagnitude.ToString("F2") + "," +
            proxy.CurrentStiffness + "," +
            proxy.CurrentDamping + "," +
            proxy.CurrentFriction + "," +
            fps.ToString("F1")
        );
    }

    void OnDestroy()
    {
        if (writer != null)
        {
            writer.Close();
            Debug.Log("HapticLogger: Log saved as " + logFileName);
        }
    }
}

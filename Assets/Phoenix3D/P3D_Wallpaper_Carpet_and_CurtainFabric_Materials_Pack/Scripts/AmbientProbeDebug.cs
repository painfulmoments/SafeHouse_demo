
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

public class AmbientProbeDebug : MonoBehaviour
{
    private void Start()
    {
        SphericalHarmonicsL2 probe = RenderSettings.ambientProbe;

        float r = probe[0, 0];
        float g = probe[1, 0];
        float b = probe[2, 0];

        Debug.Log(
            "[AmbientProbeDebug] Scene = " +
            SceneManager.GetActiveScene().name +
            ", AmbientMode = " + RenderSettings.ambientMode +
            ", Probe RGB = (" + r + ", " + g + ", " + b + ")"
        );
    }
}

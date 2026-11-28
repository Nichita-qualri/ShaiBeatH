using UnityEngine;

// Fixes the frame-rate settings so that Baseline and Final are measured under identical conditions.
// Add this file BEFORE creating the 'baseline' tag and keep it in every later build.
public static class PerfSettings
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Apply()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }
}

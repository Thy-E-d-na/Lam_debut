using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent, RequireComponent(typeof(BoxCollider))]
public class UnderwaterFog : MonoBehaviour
{
    [System.Serializable]
    public struct FogSettings
    {
        public Color color;
        [Min(0)] public float density;
    }

    public FogSettings underwaterFogSettings = new FogSettings
    {
        color = new Color(78f / 255f, 117f / 255f, 152f / 255f),
        density = 0.02f
    };

    BoxCollider water;
    Camera underwaterCamera;
    bool originalEnabled;
    Color originalColor;
    FogMode originalMode;
    float originalDensity;

    void OnEnable()
    {
        water = GetComponent<BoxCollider>();
        RenderPipelineManager.beginCameraRendering += BeforeCamera;
        RenderPipelineManager.endCameraRendering += AfterCamera;
    }

    void BeforeCamera(ScriptableRenderContext context, Camera camera)
    {
        if (camera.cameraType != CameraType.Game || underwaterCamera != null) return;
        Vector3 point = water.transform.InverseTransformPoint(camera.transform.position);
        if (!water.enabled || !new Bounds(water.center, water.size).Contains(point)) return;

        // Save the current scene fog, including changes made by weather systems.
        underwaterCamera = camera;
        originalEnabled = RenderSettings.fog;
        originalColor = RenderSettings.fogColor;
        originalMode = RenderSettings.fogMode;
        originalDensity = RenderSettings.fogDensity;
        RenderSettings.fog = true;
        RenderSettings.fogColor = underwaterFogSettings.color;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = underwaterFogSettings.density;
    }

    void AfterCamera(ScriptableRenderContext context, Camera camera)
    {
        if (camera == underwaterCamera) RestoreFog();
    }

    void RestoreFog()
    {
        if (underwaterCamera == null) return;
        RenderSettings.fog = originalEnabled;
        RenderSettings.fogColor = originalColor;
        RenderSettings.fogMode = originalMode;
        RenderSettings.fogDensity = originalDensity;
        underwaterCamera = null;
        // Linear fog distances are never changed, so they need no restoration.
    }

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= BeforeCamera;
        RenderPipelineManager.endCameraRendering -= AfterCamera;
        RestoreFog();
    }
}

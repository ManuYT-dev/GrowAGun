using UnityEngine;

public class SightBehavior : MonoBehaviour
{
    public Camera scopeCamera;

    [Header("References")]
    public MeshRenderer glassRenderer;

    private RenderTexture dynamicScopeTexture;

    private void Awake()
    {
        if (this.scopeCamera != null)
        {
            this.scopeCamera.enabled = false;
        }

        this.SetupDynamicTexture();
    }

    private void SetupDynamicTexture()
    {
        if (this.scopeCamera == null || this.glassRenderer == null) return;

        this.dynamicScopeTexture = new RenderTexture(512, 512, 24, RenderTextureFormat.Default);
        this.dynamicScopeTexture.Create();

        this.scopeCamera.targetTexture = this.dynamicScopeTexture;

        this.glassRenderer.material.SetTexture("_BaseMap", this.dynamicScopeTexture);
    }

    public void ToggleScope(bool isAiming)
    {
        if (this.scopeCamera != null)
        {
            this.scopeCamera.enabled = isAiming;
        }
    }

    private void OnDestroy()
    {
        if (this.dynamicScopeTexture != null)
        {
            this.dynamicScopeTexture.Release();
            Destroy(this.dynamicScopeTexture);
        }
    }
}
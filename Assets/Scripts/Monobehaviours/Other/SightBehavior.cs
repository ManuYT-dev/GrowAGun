using UnityEngine;

public class SightBehavior : MonoBehaviour
{
    [Header("References")]
    public MeshRenderer glassRenderer;
    public Camera scopeCamera;

    [Header("Materials")]
    public Material inactiveMaterial;
    public Material activeMaterial;

    private RenderTexture dynamicScopeTexture;
    private Material runtimeActiveMaterial;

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

        this.runtimeActiveMaterial = new Material(this.activeMaterial);
        this.runtimeActiveMaterial.SetTexture("_BaseMap", this.dynamicScopeTexture);

        this.glassRenderer.material = this.inactiveMaterial;
    }

    public void ToggleScope(bool isAiming)
    {
        if (this.scopeCamera != null)
        {
            this.scopeCamera.enabled = isAiming;
        }

        if (this.glassRenderer != null)
        {
            this.glassRenderer.material = isAiming ? this.runtimeActiveMaterial : this.inactiveMaterial;
        }
    }

    private void OnDestroy()
    {
        if (this.dynamicScopeTexture != null)
        {
            this.dynamicScopeTexture.Release();
            Destroy(this.dynamicScopeTexture);
        }

        if (this.runtimeActiveMaterial != null)
        {
            Destroy(this.runtimeActiveMaterial);
        }
    }
}
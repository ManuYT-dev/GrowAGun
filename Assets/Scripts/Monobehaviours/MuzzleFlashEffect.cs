using UnityEngine;
using System.Collections;

// Gemini Start: 
// Prompt: give me the full class for the script where it creates the muzzle and deletes after flashduration and also has the fancy fading
public class MuzzleFlashEffect : BaseBehaviour
{
    [Header("Components")]
    public Light muzzleLight;

    [Header("Settings")]
    public float flashDuration = 0.05f;
    public AnimationCurve intensityCurve = AnimationCurve.Linear(0, 1, 1, 0);

    private float baseIntensity;

    void Awake()
    {
        Debug.Log("[i] Muzzleflash created");
        if (this.muzzleLight == null)
            this.muzzleLight = GetComponent<Light>();
        this.baseIntensity = this.muzzleLight.intensity;
        StartCoroutine(FadeFlash());
    }

    private IEnumerator FadeFlash()
    {
        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;
            float normalizedTime = elapsed / flashDuration;

            this.muzzleLight.intensity = this.baseIntensity * this.intensityCurve.Evaluate(normalizedTime);
            yield return null;
        }
        Destroy(this.gameObject);
        Debug.Log("Muzzle flash finished");
    }
}
// gemini end
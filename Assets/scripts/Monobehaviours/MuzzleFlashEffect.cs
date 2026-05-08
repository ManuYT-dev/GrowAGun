using UnityEngine;
using System.Collections;

// Gemini Start: 
// Prompt: give me the full class for the script where it creates the muzzle and deletes after flashduration and also has the fancy fading
public class MuzzleFlashEffect : MonoBehaviour
{
    [Header("Components")]
    public Light muzzleLight;

    [Header("Settings")]
    public float flashDuration = 0.05f;
    public AnimationCurve intensityCurve = AnimationCurve.Linear(0, 1, 1, 0);

    private float baseIntensity;

    void Awake()
    {
        if (muzzleLight == null)
            muzzleLight = GetComponent<Light>();
        baseIntensity = muzzleLight.intensity;
        StartCoroutine(FadeFlash());
    }

    private IEnumerator FadeFlash()
    {
        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;
            float normalizedTime = elapsed / flashDuration;

            muzzleLight.intensity = baseIntensity * intensityCurve.Evaluate(normalizedTime);
            yield return null;
        }
        Destroy(this.gameObject);
    }
}
// gemini end
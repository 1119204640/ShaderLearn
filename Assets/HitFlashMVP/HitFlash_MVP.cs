using UnityEngine;

[RequireComponent(typeof(Renderer))]
public sealed class HitFlash_MVP : MonoBehaviour
{
    private const float FlashDuration = 0.25f;
    private static readonly int FlashIntensityId = Shader.PropertyToID("_FlashIntensity");

    private Material material;
    private float flashTimeRemaining;

    private void Awake()
    {
        material = GetComponent<Renderer>().material;
        if (material != null)
            material.SetFloat(FlashIntensityId, 0f);
    }

    private void Update()
    {
        if (material == null)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            flashTimeRemaining = FlashDuration;
            material.SetFloat(FlashIntensityId, 1f);
            return;
        }

        if (flashTimeRemaining <= 0f)
            return;

        flashTimeRemaining = Mathf.Max(0f, flashTimeRemaining - Time.deltaTime);
        float intensity = Mathf.SmoothStep(0f, 1f, flashTimeRemaining / FlashDuration);
        material.SetFloat(FlashIntensityId, intensity);
    }

    private void OnDestroy()
    {
        Destroy(material);
    }
}

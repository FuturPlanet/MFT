using System.Collections;
using UnityEngine;

public class ShaderController : MonoBehaviour
{
    private Material material;
    private static readonly int HueShiftProperty = Shader.PropertyToID("_HueShift");

    [SerializeField] private float damageShiftAmount = 0.5f; // Green (0.33) + 0.5 ≈ Red (0.83)
    [SerializeField] private float shiftDuration = 0.3f;

    void Start()
    {
        Renderer renderer = GetComponent<Renderer>();
        // Create instance to avoid affecting other objects
        material = renderer.material;
    }
    public void TakeDamage()
    {
        StartCoroutine(FlashDamage());
    }
    private IEnumerator FlashDamage()
    {
        float elapsed = 0f;

        while (elapsed < shiftDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / shiftDuration;

            // Smooth transition there and back
            float shift = Mathf.Sin(t * Mathf.PI) * damageShiftAmount;
            material.SetFloat(HueShiftProperty, shift);

            yield return null;
        }

        material.SetFloat(HueShiftProperty, 0f);
    }
    void OnDestroy()
    {
        // Clean up material instance
        if (material != null)
            Destroy(material);
    }
}
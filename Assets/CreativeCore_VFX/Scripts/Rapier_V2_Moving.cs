using TMPro;
using UnityEngine;
using UnityEngine.VFX;

public class Rapier_V2_Moving : MonoBehaviour
{
    public float floatAmplitude = 0.2f;
    public float floatFrequency = 1f;

    public Light elementLight;
    public float minIntensity = 2f;
    public float maxIntensity = 10f;
    public float pulseFrequency = 2f;

    public Renderer swordRenderer;
    [ColorUsage(true, true)]       
    public Color glowColor = Color.yellow; 
    public float minGlow = 0.5f;  
    public float maxGlow = 3f; 

    private Vector3 startPos;
    private Material swordMaterial;


    public bool isEffectActive = false;
    public TMP_Text buttonText;
    public string textWhenOff = "WaterPower(on)";
    public string textWhenOn = "WaterPower(off)";

    public GameObject waterAuraVFX;
    public VisualEffect waterSplashesVFX;

    void Start()
    {
        startPos = transform.localPosition;

        if (swordRenderer != null)
        {
            swordMaterial = swordRenderer.material;

            swordMaterial.EnableKeyword("_EMISSION");
        }

        ForceTurnOff();
    }

    void Update()
    {
        if (!isEffectActive) return;

        float newY = startPos.y + Mathf.Sin(Time.time * floatFrequency * Mathf.PI) * floatAmplitude;
        transform.localPosition = new Vector3(startPos.x, newY, startPos.z);

        float pulse = (Mathf.Sin(Time.time * pulseFrequency * Mathf.PI) + 1f) / 2f;

        if (elementLight != null)
        {
            elementLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, pulse);
        }

        if (swordMaterial != null)
        {
            float currentGlowIntensity = Mathf.Lerp(minGlow, maxGlow, pulse);
            Color finalColor = glowColor * currentGlowIntensity;
            swordMaterial.SetColor("_EmissionColor", finalColor);
        }
    }

    public void OnButtonToggle()
    {
        if (isEffectActive)
        {
            ForceTurnOff();
        }
        else
        {
            TurnOnEffects();
        }
    }

    private void TurnOnEffects()
    {
        isEffectActive = true;
        if (buttonText != null) buttonText.text = textWhenOn;

        if (waterAuraVFX != null) waterAuraVFX.SetActive(true);

        if (waterSplashesVFX != null)
        {
            waterSplashesVFX.gameObject.SetActive(true);
            waterSplashesVFX.Reinit();
            waterSplashesVFX.Play();
        }

        if (elementLight != null) elementLight.gameObject.SetActive(true);
    }

    private void ForceTurnOff()
    {
        isEffectActive = false;
        if (buttonText != null) buttonText.text = textWhenOff;
        
        if (waterAuraVFX != null) waterAuraVFX.SetActive(false);
        if (elementLight != null) elementLight.gameObject.SetActive(false);

        if (waterSplashesVFX != null)
        {
            waterSplashesVFX.Reinit(); 
            waterSplashesVFX.Stop();  
            waterSplashesVFX.gameObject.SetActive(false);
        }

        transform.localPosition = startPos;
        if (swordMaterial != null) swordMaterial.SetColor("_EmissionColor", Color.black);
    }
}

using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.VFX;

public class BroadSword_Moving : MonoBehaviour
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
    public string textWhenOff = "SunPower(on)";
    public string textWhenOn = "SunPower(off)";

    public VisualEffect VFX_BroadSword;
    public float WaitTimeBeforeMainEffect = 1f;  
    public GameObject SunAura_VFX;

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
            elementLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, pulse);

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
            StartCoroutine(TurnOnSequence());
        }
    }

    IEnumerator TurnOnSequence()
    {
        if (buttonText != null) buttonText.text = textWhenOn;

        if (VFX_BroadSword != null)
        {
            VFX_BroadSword.gameObject.SetActive(true); 
            VFX_BroadSword.Reinit();                   
            VFX_BroadSword.Play();
        }

        yield return new WaitForSeconds(WaitTimeBeforeMainEffect);

        isEffectActive = true;
        if (SunAura_VFX != null) SunAura_VFX.SetActive(true);
        if (elementLight != null) elementLight.gameObject.SetActive(true);
    }

    private void ForceTurnOff()
    {
        isEffectActive = false;

        if (buttonText != null) buttonText.text = textWhenOff;

        if (SunAura_VFX != null) SunAura_VFX.SetActive(false);
        if (elementLight != null) elementLight.gameObject.SetActive(false);

        if (VFX_BroadSword != null)
        {
            VFX_BroadSword.Stop();
            VFX_BroadSword.gameObject.SetActive(false);
        }

        transform.localPosition = startPos;
        if (swordMaterial != null) swordMaterial.SetColor("_EmissionColor", Color.black);
    }
}
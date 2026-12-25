using UnityEngine;

public class CarCustomization : MonoBehaviour
{
    public Renderer carBodyRenderer;
    public Light underglowNeon;
    public GameObject[] spoilers;
    public ArcadeCarController carController;

    private readonly Color[] paintPalette = {
        Color.red, Color.blue, Color.black, Color.white,
        new Color(1f, 0.5f, 0f), // Oranye
        new Color(0.1f, 0.9f, 0.3f) // Hijau Neon
    };

    private readonly Color[] neonPalette = {
        Color.cyan, Color.magenta, Color.green, Color.yellow, Color.red
    };

    void Start()
    {
        ApplySavedCustomization();
    }

    public void SetPaint(int index)
    {
        index = Mathf.Clamp(index, 0, paintPalette.Length - 1);
        if (carBodyRenderer != null)
            carBodyRenderer.material.color = paintPalette[index];
        PlayerPrefs.SetInt("MSR_Paint", index);
    }

    public void SetNeon(int index)
    {
        index = Mathf.Clamp(index, 0, neonPalette.Length - 1);
        if (underglowNeon != null)
            underglowNeon.color = neonPalette[index];
        PlayerPrefs.SetInt("MSR_Neon", index);
    }

    public void SetSpoiler(int index)
    {
        for (int i = 0; i < spoilers.Length; i++)
            spoilers[i].SetActive(i == index);
        PlayerPrefs.SetInt("MSR_Spoiler", index);
    }

    public void UpgradeEngine(int level)
    {
        if (carController == null) return;
        carController.maxSpeed = 220f + (level * 20f);
        carController.acceleration = 26f + (level * 3.5f);
        PlayerPrefs.SetInt("MSR_EngineLvl", level);
    }

    public void ApplySavedCustomization()
    {
        SetPaint(PlayerPrefs.GetInt("MSR_Paint", 0));
        SetNeon(PlayerPrefs.GetInt("MSR_Neon", 0));
        SetSpoiler(PlayerPrefs.GetInt("MSR_Spoiler", 0));
        UpgradeEngine(PlayerPrefs.GetInt("MSR_EngineLvl", 1));
    }
}

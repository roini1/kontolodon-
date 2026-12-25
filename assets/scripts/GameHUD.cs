using UnityEngine;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    public ArcadeCarController car;
    public RaceManager raceManager;
    public Text speedText;
    public Text lapText;
    public Text timerText;
    public Slider nitroBar;

    void Update()
    {
        if (car != null)
        {
            if (speedText != null)
                speedText.text = $"{Mathf.RoundToInt(car.CurrentSpeedKmh)} KM/H";
            if (nitroBar != null)
                nitroBar.value = car.currentNitro / car.maxNitro;
        }

        if (raceManager != null)
        {
            if (lapText != null)
                lapText.text = $"LAP {Mathf.Min(raceManager.CurrentLap, raceManager.totalLaps)}/{raceManager.totalLaps}";
            if (timerText != null)
                timerText.text = $"{raceManager.RaceTime:F2}s";
        }
    }
}

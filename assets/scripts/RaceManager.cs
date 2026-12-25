using UnityEngine;

public class RaceManager : MonoBehaviour
{
    public string trackName = "Suramadu Midnight Circuit";
    public int totalLaps = 3;
    public Transform[] checkpoints;

    public int CurrentLap { get; private set; } = 1;
    public int NextCheckpoint { get; private set; } = 0;
    public float RaceTime { get; private set; } = 0f;
    public bool IsRacing { get; private set; } = true;
    public int PlayerCash { get; private set; }

    void Start()
    {
        PlayerCash = PlayerPrefs.GetInt("MSR_Cash", 5000);
    }

    void Update()
    {
        if (IsRacing) RaceTime += Time.deltaTime;
    }

    public void PassCheckpoint(int index)
    {
        if (!IsRacing || index != NextCheckpoint) return;

        NextCheckpoint++;
        if (NextCheckpoint >= checkpoints.Length)
        {
            NextCheckpoint = 0;
            CurrentLap++;

            if (CurrentLap > totalLaps)
            {
                FinishRace();
            }
        }
    }

    private void FinishRace()
    {
        IsRacing = false;
        int reward = 2500;
        PlayerCash += reward;
        PlayerPrefs.SetInt("MSR_Cash", PlayerCash);
        PlayerPrefs.Save();
        Debug.Log($"FINISH di {trackName}! Waktu: {RaceTime:F2}s | Hadiah: Rp{reward}");
    }
}

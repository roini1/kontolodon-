using UnityEngine;

public class MaduraTrackWaypoints : MonoBehaviour
{
    public enum MaduraZone
    {
        JembatanSuramadu,
        KotaBangkalan,
        PantaiCamplongSampang,
        KotaPamekasan,
        SumenepNightSprint
    }

    public MaduraZone currentZone = MaduraZone.JembatanSuramadu;
    public Transform[] aiWaypoints;

    void OnDrawGizmos()
    {
        if (aiWaypoints == null || aiWaypoints.Length < 2) return;
        Gizmos.color = Color.cyan;
        for (int i = 0; i < aiWaypoints.Length; i++)
        {
            Vector3 next = aiWaypoints[(i + 1) % aiWaypoints.Length].position;
            Gizmos.DrawLine(aiWaypoints[i].position, next);
        }
    }
}

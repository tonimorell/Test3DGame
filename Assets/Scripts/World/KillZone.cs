using UnityEngine;

public class KillZone : MonoBehaviour
{
    public const string PlayerTag = "Player";
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(PlayerTag))
        {
            return;
        }
        else
        {
        Debug.Log("Player killed!");
        UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}

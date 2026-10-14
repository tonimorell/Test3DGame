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

        GameManager.Instance.GameOver();
    }
}

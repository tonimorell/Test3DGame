using UnityEngine;

public class Coin : MonoBehaviour
{
    private bool collected = false;
    private CoinSpawner spawner;

    public void SetSpawner(CoinSpawner spawner)
    {
        this.spawner = spawner;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;
            GameManager.Instance.AddScore(1);
            spawner?.NotifyCoinCollected();
            Destroy(gameObject);
        }
    }
}

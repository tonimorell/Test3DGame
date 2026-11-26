using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float destroyDelay = 2f;

    private EnemySpawner spawner;
    private bool isDestroying;

    public void SetSpawner(EnemySpawner spawner)
    {
        this.spawner = spawner;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            GameManager.Instance.LoseLife();
            // GameManager.Instance.GameOver();
            // return;
        }

        if (isDestroying)
        {
            return;
        }

        if (collision.collider.CompareTag("Respawn") || collision.collider.name == "Ground")
        {
            StartCoroutine(DestroyAfterDelay());
        }
    }

    private IEnumerator DestroyAfterDelay()
    {
        isDestroying = true;
        yield return new WaitForSeconds(destroyDelay);

        if (spawner != null)
        {
            spawner.Respawn();
        }
        Destroy(gameObject);
    }
}

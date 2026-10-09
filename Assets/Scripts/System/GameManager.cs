using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int score = 0;

    private void Awake()
    {
        // Setup Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

//   void Start()
//   {
//     GameObject enemy = GameObject.FindWithTag("Enemy");
//           Debug.Log(enemy);
//             // Setup Singleton
//         if (enemy != null && enemy != this)
//         {
//             Destroy(gameObject);
//             return;
//         }
//             // Instantiate the prefab with default rotation
//             Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);
//   }

  public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Score: " + score);
    }
}
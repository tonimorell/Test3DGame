using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private float range = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // GameObject.CreatePrimitive(coinPrefab);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private float elapsedTime = 0f;

    void Update()
    {
        elapsedTime += Time.deltaTime;
        if (elapsedTime >= 2f)
        {
            Debug.Log("Han passat 2 segons!");
            elapsedTime = 0f;
        }
    }
}

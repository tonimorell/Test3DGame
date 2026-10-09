using UnityEngine;

public class InputExample : MonoBehaviour
{

  public bool canMove = true;

    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            Debug.Log("Estàs avançant");
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Salt! (un sol cop)");
        }

        if (Input.GetKeyUp(KeyCode.E))
        {
            Debug.Log("Has deixat anar E");
        }
        if (Input.GetButtonDown("Jump"))
        {
            Jump();
        }

        // if (!canMove) return;
        // float h = Input.GetAxis("Horizontal");
        // // ... mou ...
    }

    private void Jump()
    {
        Debug.Log("Salt! (usant Jump)");
    }
}
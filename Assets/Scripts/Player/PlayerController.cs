using UnityEngine;

public class PlayerController : MonoBehaviour
{
     private float speed = 5f;
    [SerializeField] private KeyCode jumpKey = KeyCode.Space;
    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(jumpKey))
        {
            Debug.Log("Jump!");
            rb.AddForce(Vector3.up * 5f, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 dir = new Vector3(h, 0f, v);
        rb.linearVelocity = new Vector3(
            dir.x * speed * -1,
            rb.linearVelocity.y,   // manté la gravetat
            dir.z * speed * -1
        );
    }
}
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class MarbleController : MonoBehaviour
{
    [SerializeField] private float moveForce = 15f;
    private Rigidbody rb;
    private Transform originalParent;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 fwd = Camera.main.transform.forward;  
        fwd.y = 0;
        Vector3 right = Camera.main.transform.right;  
        right.y = 0;
        Vector3 moveDir = (fwd * v + right * h).normalized;

        rb.AddForce(moveDir * moveForce, ForceMode.Force);
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.collider.CompareTag("MovingPlatform"))
        {
            originalParent = transform.parent;
            transform.SetParent(col.collider.transform, true);
        }
    }

    void OnCollisionExit(Collision col)
    {
        if (col.collider.CompareTag("MovingPlatform"))
        {
            transform.SetParent(originalParent, true);
        }
    }
}

using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CheckpointController : MonoBehaviour
{
    [Tooltip("Max seconds allowed off the ground before respawn")]
    public float maxFallTime = 5f;

    private Vector3 lastCheckpointPos;
    private float   fallTimer = 0f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        lastCheckpointPos = transform.position;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
            TeleportToCheckpoint();

        bool isGrounded = Physics.Raycast(
        transform.position,
        Vector3.down,
        1.1f, 
        Physics.DefaultRaycastLayers,
        QueryTriggerInteraction.Ignore
);


        if (isGrounded)
        {
            fallTimer = 0f;
        }
        else
        {
            fallTimer += Time.deltaTime;
            if (fallTimer >= maxFallTime)
                TeleportToCheckpoint();
        }
    }

    void OnTriggerEnter(Collider other)
{
    Debug.Log($"OnTriggerEnter fired on Marble, other={other.name} (tag={other.tag})");
    if (other.CompareTag("Checkpoint"))
    {
        Debug.Log("   → checkpoint tag matched!");
        lastCheckpointPos = other.transform.position;
    }
}



    private void TeleportToCheckpoint()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = lastCheckpointPos;
        fallTimer = 0f;
    }
}

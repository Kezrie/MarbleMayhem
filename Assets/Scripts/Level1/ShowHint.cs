using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ShowHint : MonoBehaviour
{
    [TextArea]
    [Tooltip("The message to show in the popup")]
    public string message = "Use WASD or Arrow Keys to move";

    private bool triggered = false;

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;
        triggered = true;

        UIManager.Instance.ShowAndPause(message);

        Destroy(gameObject, 0.1f);
    }
}

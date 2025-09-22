using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ShowHintCamera : MonoBehaviour
{
    [TextArea]
    [Tooltip("The message to show in the popup")]
    public string message = "You can use the right mouse button to drag and adjust your camera! Try it!";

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

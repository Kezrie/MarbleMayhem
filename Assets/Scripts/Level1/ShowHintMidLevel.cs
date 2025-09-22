using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ShowHintMidLevel : MonoBehaviour
{
    [TextArea] public string message = "Now try steering on slopes!";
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

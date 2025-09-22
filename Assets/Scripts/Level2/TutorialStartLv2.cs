using UnityEngine;

public class TutorialOnStart : MonoBehaviour
{
    [TextArea]
    [Tooltip("What the tutorial popup should say on level start")]
    public string message = "Use WASD or arrow keys to move your marble.";

    void Start()
    {
        UIManager.Instance.ShowAndPause(message);
    }
}

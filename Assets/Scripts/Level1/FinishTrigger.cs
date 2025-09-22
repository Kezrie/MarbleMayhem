using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player"))
    {
        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null)
            gm.FinishLevel();
    }
}

}

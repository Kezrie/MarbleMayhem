using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void OnCampaign()
    {
        Debug.Log("Campaign button pressed");
        SceneManager.LoadScene("LevelSelect", LoadSceneMode.Single);
    }

    public void OnQuit() => Application.Quit();

    public void OnSettings()
    {
    
        Debug.Log("Setting button presssed");
    }

}

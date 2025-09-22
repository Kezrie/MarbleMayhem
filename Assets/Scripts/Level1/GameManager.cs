using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Restart & Countdown")]
    [SerializeField] private KeyCode restartKey = KeyCode.R;

    [Tooltip("Set how many seconds players have to finish the level")]
    [SerializeField] private float timeLimit = 60f;

    [Tooltip("TextMeshPro UI element for showing remaining time")]
    [SerializeField] private TMP_Text timerText;

    [Header("Scoring")]
    [Tooltip("Points awarded if you finish instantly (timeRemaining == timeLimit)")]
    [SerializeField] private int maxScore = 1000000;


    private float timeRemaining;
    private bool timerRunning = false;

    void Start()
    {
        timeRemaining = timeLimit;
        timerRunning = true;
        UpdateTimerUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(restartKey))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        if (timerRunning)
        {
            timeRemaining -= Time.deltaTime;
            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                timerRunning = false;
                OnTimeExpired();
            }
            UpdateTimerUI();
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
            timerText.text = $"{timeRemaining:0.00}s";
    }

    private void OnTimeExpired()
    {
        
        StartCoroutine(RestartAfterDelay(1f));
    }

    private IEnumerator RestartAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void FinishLevel()
{
    timerRunning = false;

    ScoreUI.Instance.ShowTimeBasedStars(timeRemaining, timeLimit);
}




    private IEnumerator LoadNextLevel()
    {
        yield return new WaitForSecondsRealtime(0.5f);

        string currentScene = SceneManager.GetActiveScene().name;        
        int currentNum = int.Parse(currentScene.Replace("Level", "")); 
        string nextScene = "Level" + (currentNum + 1);                  

        PlayerPrefs.SetInt($"{nextScene}Unlocked", 1);
        PlayerPrefs.Save();

        SceneManager.LoadScene(nextScene);
    }


public void OnNextLevelButton()
{
    
    string currentScene = SceneManager.GetActiveScene().name;
    int currentNum = int.Parse(currentScene.Replace("Level", ""));
    string nextScene = "Level" + (currentNum + 1);

    
    PlayerPrefs.SetInt($"{nextScene}Unlocked", 1);
    PlayerPrefs.Save();

    SceneManager.LoadScene(nextScene);
}

public void OnRetryButton()
{
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}

public void OnMainMenuButton()
{
    SceneManager.LoadScene("MainMenu");
}

}



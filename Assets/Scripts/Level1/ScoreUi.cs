using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ScoreUI : MonoBehaviour
{
    public static ScoreUI Instance { get; private set; }

    [Header("References")]
    [SerializeField] GameObject scorePanel;
    [SerializeField] TMP_Text   scoreText;    
    [SerializeField] Image[]    stars;        
    [SerializeField] Sprite     starFilled;
    [SerializeField] Sprite     starEmpty;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        scorePanel.SetActive(false);
    }

    public void ShowTimeBasedStars(float timeRemaining, float timeLimit)
    {
        scorePanel.SetActive(true);

        scoreText.text = $"Time Left: {timeRemaining:0.00}s";

        float frac = Mathf.Clamp01(timeRemaining / timeLimit);

      
        int starCount;
        if (timeRemaining <= 0f)
        {
            starCount = 0;
        }
        else if (frac > 2f / 3f)
        {
            starCount = 3;
        }
        else if (frac > 1f / 3f)
        {
            starCount = 2;
        }
        else
        {
            starCount = 1;
        }

        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].sprite = (i < starCount) ? starFilled : starEmpty;
        }
    }
}

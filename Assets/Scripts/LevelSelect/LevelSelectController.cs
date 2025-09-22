using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelectController : MonoBehaviour
{
    [Tooltip("Drag your level buttons here in order: Level1, Level2, …")]
    public Button[] levelButtons;

    void Start()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelIndex = i + 1;
            bool unlocked = PlayerPrefs.GetInt($"Level{levelIndex}Unlocked",
                                              levelIndex == 1 ? 1 : 0) == 1;
            levelButtons[i].interactable = unlocked;

            int idx = levelIndex;
            levelButtons[i].onClick.AddListener(() =>
                SceneManager.LoadScene($"Level{idx}")
            );
        }
    }
}

using System.Collections;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Popup UI")]
    [SerializeField] private TMP_Text popupText;
    [SerializeField] private CanvasGroup panelGroup;
    [SerializeField] private float fadeDuration = 0.5f;

    private Coroutine currentRoutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        panelGroup.alpha   = 0f;
        var col            = popupText.color;
        col.a              = 0f;
        popupText.color    = col;
    }


    public void ShowAndPause(string message)
    {
        if (currentRoutine != null) StopCoroutine(currentRoutine);
        currentRoutine = StartCoroutine(ShowPauseRoutine(message));
    }

    private IEnumerator ShowPauseRoutine(string message)
    {
        popupText.text = message;

        yield return StartCoroutine(FadeUnscaled(0f, 1f));

        Time.timeScale = 0f;

        yield return StartCoroutine(WaitForInput());

        Time.timeScale = 1f;

        yield return StartCoroutine(FadeUnscaled(1f, 0f));
    }

 
    private IEnumerator FadeUnscaled(float from, float to)
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float a = Mathf.Lerp(from, to, t / fadeDuration);

            panelGroup.alpha = a;
            var c = popupText.color;
            c.a = a;
            popupText.color = c;

            yield return null;
        }

        panelGroup.alpha = to;
        var finalCol = popupText.color;
        finalCol.a = to;
        popupText.color = finalCol;
    }

    
    private IEnumerator WaitForInput()
    {
        Vector3 lastMouse = Input.mousePosition;
        while (true)
        {
            if (Input.anyKeyDown || Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
                yield break;

            if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f ||
                Mathf.Abs(Input.GetAxisRaw("Vertical"))   > 0.1f)
                yield break;

            if ((Input.mousePosition - lastMouse).sqrMagnitude > 4f)
                yield break;

            lastMouse = Input.mousePosition;
            yield return null;
        }
    }
}

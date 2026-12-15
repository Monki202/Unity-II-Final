
using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class LevelTimer : MonoBehaviour
{
    // settings for the level timer
    public float levelDuration = 600f;
    public TMP_Text timerText;
    public UnityEvent onTimerEnd;

    private float timeRemaining;
    private bool timerRunning;

    // allows other scripts to access the timer
    public float TimeRemaining => timeRemaining;

    // tracks how far along the timer is
    public float Progress => Mathf.Clamp01(
        1f - timeRemaining / Mathf.Max(levelDuration, 0.01f));

    private void Start()
    {
        timeRemaining = Mathf.Max(0.01f, levelDuration);
        timerRunning = true;
        UpdateTimerDisplay();
    }

    private void Update()
    {
        if (!timerRunning)
            return;

        // counts down the remaining time
        timeRemaining -= Time.deltaTime;
        timeRemaining = Mathf.Max(timeRemaining, 0f);

        UpdateTimerDisplay();

        // stops the timer when time runs out
        if (timeRemaining <= 0f)
        {
            timerRunning = false;
            Debug.Log("Time has run out!");
            onTimerEnd?.Invoke();
        }
    }

    // updates the timer on the player's screen
    private void UpdateTimerDisplay()
    {
        int totalSeconds = Mathf.CeilToInt(timeRemaining);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        if (timerText != null)
        {
            timerText.text = $"{minutes:00}:{seconds:00}";
        }
    }
}

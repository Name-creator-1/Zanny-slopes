using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TimerManager : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text slopeNumber;

    private float elapsedTime;
    private bool timerRunning = true;

    public GameObject skier;
    private PlayerControls playerControls;

    void Start()
    {
        playerControls = skier.GetComponent<PlayerControls>();
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        string slope = "SLOPE " + sceneIndex.ToString();
        slopeNumber.text = slope;
    }

    void Update()
    {
        if (!playerControls.hasStarted)
        {
            return;
        }

        if (timerRunning)
        {
            elapsedTime += Time.deltaTime;

            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);
            int milliseconds = Mathf.FloorToInt((elapsedTime * 1000f) % 1000f);

            string formattedTime = string.Format(" TIME {0:00}:{1:00}:{2:000}", minutes, seconds, milliseconds);
            timerText.text = formattedTime;
        }
    }

    public void StopTimer()
    {
        timerRunning = false;
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    public TimerManager timerHud;
    public GameObject skier;
    public GameObject finish;
    private PlayerControls playerControls;
    public AudioClip finishSound;
    private AudioSource audioSource;

    void Start()
    {
        finish.SetActive(false);
        audioSource = GetComponent<AudioSource>();
        playerControls = skier.GetComponent<PlayerControls>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == skier)
        {
            // Stop player movement on collision
            playerControls.inputEnabled = false;

            // Call StopTimer() function from timerScript
            timerHud.StopTimer();
            audioSource.PlayOneShot(finishSound);

            // Invoke a method with a delay
            finish.SetActive(true);
            Invoke("LoadNextScene", 5f); // Change 5f to your desired delay
        }
    }
    private void LoadNextScene()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene >= SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(0);
        }
        else
        {
            SceneManager.LoadScene(nextScene);
        }
    }
}
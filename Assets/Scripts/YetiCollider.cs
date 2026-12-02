using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class YetiCollider : MonoBehaviour
{
    // Variables and Classes
    public Animator animator;
    public float speed = 8f;

    public GameObject gameOverPanel;

    public GameObject skier;
    public Transform skierCamera;
    public Transform cameraTrack;
    private PlayerControls playerControls;

    public AudioClip roar;
    private AudioSource audioSource;

    public float aggressiveDistance = 6f;
    public float yetiStopDistance = -894;
    private Vector2 direction;

    // Behaviors
    public bool followPlayer = false;
    public bool moveDownRight = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverPanel.SetActive(false);
        playerControls = skier.GetComponent<PlayerControls>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!playerControls.hasStarted)
        {
            return;
        }

        if (skier.transform.position.y < yetiStopDistance)
        {
            speed = 0;
        }

        if (skier.transform.position.y < this.transform.position.y + aggressiveDistance)
        {
            // Yeti movement triggered
            if (followPlayer)
            {
                direction = skier.transform.position - this.transform.position;
            }
            else if (moveDownRight)
            {
                direction = new Vector2(1, -1);
            }
            else
            {
                direction = new Vector2(1, 0);
            }

            // Normalize direction for consistent speed
            direction.Normalize();

            // Move yeti using new direction
            transform.Translate(direction * speed * Time.deltaTime);

            // Animate walking yeti
            animator.SetFloat("Speed", speed);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == skier)
        {
            // Detach camera from skier
            skierCamera.parent = null;
            cameraTrack.parent = null;

            // Rotate skier 90 degrees
            skier.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            // Reposition skier above the yeti
            skier.transform.position = new Vector2(this.transform.position.x, this.transform.position.y + 1);

            // Stop skier movement on collision
            playerControls.inputEnabled = false;

            // Sound effect of roar is played if not playing already
            if (audioSource.isPlaying == false)
            {
                audioSource.PlayOneShot(roar);
            }

            speed = 0;

            // Invoke a method with a delay
            gameOverPanel.SetActive(true);
            Invoke("RestartScene", 2f); // Change 5f to your desired delay
        }
    }

    void RestartScene()
    {
        // Restart the game based on current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
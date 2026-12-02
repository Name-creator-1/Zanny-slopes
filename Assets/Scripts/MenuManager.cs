using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("Slope 1");
    }

    public void QuitGame()
    {
        Debug.Log("Exited Game");
    }
}
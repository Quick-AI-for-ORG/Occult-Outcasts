using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseControllerStore : MonoBehaviour

{
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private PlayerMovement PlayerMovement;


    private bool IsPaused = false;

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        PlayerMovement.enabled = true;
        IsPaused = false;
        
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        PlayerMovement.enabled = false;
        IsPaused = true;

    }

    public void ExitGame()
    {
        Application.Quit();
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour

{
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private PlayerMovement PlayerMovement;
    [SerializeField] private SneezeLogic SneezeLogic;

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
        SneezeLogic.enabled = true;
        IsPaused = false;
        
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        PlayerMovement.enabled = false;
        SneezeLogic.enabled = false;
        IsPaused = true;

    }

    public void ExitGame()
    {
        Application.Quit();
    }
}

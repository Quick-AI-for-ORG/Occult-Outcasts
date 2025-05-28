using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadSceneByName(string SceneName)
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneName);
    }    

    public void LoadSceneByIndex(int SceneIndex)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneIndex);

    }
}

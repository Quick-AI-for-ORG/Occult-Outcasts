using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadSceneByName(string SceneName)
    {
        SceneManager.LoadScene(SceneName);
    }    

    public void LoadSceneByIndex(int SceneIndex)
    {
        SceneManager.LoadScene(SceneIndex);
    }
}

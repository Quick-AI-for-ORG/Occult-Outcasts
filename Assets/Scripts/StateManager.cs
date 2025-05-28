using UnityEngine;
using UnityEngine.SceneManagement;
public class StateManager : MonoBehaviour
{
    private Camera MainCamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 ViewPosition = MainCamera.WorldToViewportPoint(transform.position);
        bool IsOffScreen = ViewPosition.x < 0 || ViewPosition.x > 1;

        if (IsOffScreen)
        {
            var moveScript = GetComponent<PlayerMovement>();
            if (moveScript != null)
            {
                moveScript.enabled = false;
            }
            Lose();
        }

        if(Input.GetKeyDown(KeyCode.R))
        {
            Lose();
        }
    }

    private static void Lose()
    {
        Scene CurrentScene = SceneManager.GetActiveScene();
        Time.timeScale = 1f;
        SceneManager.LoadScene(CurrentScene.name);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Barrier"))
        {
            Lose();
        }
        
    }
}



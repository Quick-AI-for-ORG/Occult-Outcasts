using UnityEngine;

public class LevelEnd : MonoBehaviour
{

    [SerializeField] private GameObject EndMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            EndMenu.SetActive(true);
            Time.timeScale = 0f;
            

        }
    }
}

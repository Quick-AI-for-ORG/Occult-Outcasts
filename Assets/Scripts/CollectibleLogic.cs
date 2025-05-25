using UnityEngine;

public class CollectibleLogic : MonoBehaviour
{
    [SerializeField] private PassengerManager PassengerManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if()
        }
    }
}

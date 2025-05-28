using UnityEngine;
using UnityEngine.UI;

public class PassengerManager : MonoBehaviour
{
    [SerializeField] public int Passengers = 3;
    private int MaxPassengers = 5;
    [SerializeField]private Image[] PassengersImages;
    [SerializeField] private StateManager StateManager;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdatePassengers();
    }

    

    public void AddPassengers(int Amount)
    {
        if(Passengers + Amount < MaxPassengers)
        {
            Passengers += Amount;
            UpdatePassengers();
        }
    }

    public void LosePassenger(int Amount)
    {
        Passengers -= Amount;
        UpdatePassengers();
    }
    private void UpdatePassengers()
    {
        
        float temp = 0;
        for(int i = 0; i < PassengersImages.Length; i++)
        {
            PassengersImages[i].gameObject.SetActive(i < Passengers);
            temp++;
        }
        if(Passengers == 0)
        {
            StateManager.Lose();
        }
    }

     
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.CompareTag("Passenger"))
        {
            AddPassengers(1);
            
        }
    }
}

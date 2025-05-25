using UnityEngine;
using UnityEngine.UI;

public class PassengerManager : MonoBehaviour
{
    [SerializeField] private int Passengers = 3;
    private int MaxPassengers = 5;
    [SerializeField]private Image[] PassengersImages; 
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdatePassengers();
    }

    // Update is called once per frame
    void Update()
    {
        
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
    }

     
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("HI");
        if (collision.gameObject.CompareTag("Passenger"))
        {
            AddPassengers(1);
            Debug.Log(Passengers);
        }
    }
}

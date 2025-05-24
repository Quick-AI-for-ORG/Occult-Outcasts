using UnityEngine;
using UnityEngine.UI;

public class PassengerManager : MonoBehaviour
{
    [SerializeField] private float Passengers = 3f;
    [SerializeField]private Image[] PassengersImages; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddPassengers(float Amount)
    {
        Passengers += Amount;
        UpdatePassengers();
    }

    public void LosePassenger(float Amount)
    {
        Passengers -= Amount;
        UpdatePassengers();
    }
    private void UpdatePassengers()
    {
        float temp = 0;
        for(int i = PassengersImages.Length - 1; i>= 0; i--)
        {
            PassengersImages[i].gameObject.SetActive(temp < Passengers);
            temp++;
        }
    }
}

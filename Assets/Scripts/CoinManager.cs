using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class CoinManager : MonoBehaviour
{
    private int Coins = 0;

    [SerializeField] TMP_Text CoinsText;
    [SerializeField] PassengerManager passengerManager;
    [SerializeField] int PassengerCoinMult = 5;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // put here the load for the coins
        Coins = 0;
        CoinsText.text = Coins.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Coin collision");
        if (collision.gameObject.CompareTag("Coin"))
        {
            Debug.Log("inside Coin collision");
            Coins++;
            // Save coins
            CoinsText.text = Coins.ToString();
            



        }
        if (collision.gameObject.CompareTag("EndZone"))
        {
            Coins += PlayerPrefs.GetInt("Coins", 0);
            PlayerPrefs.SetInt("Coins", Coins + passengerManager.Passengers * PassengerCoinMult);
        }

        
    }
}

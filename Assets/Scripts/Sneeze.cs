using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class Sneeze : MonoBehaviour
{

    [SerializeField] float TimerDuration = 10f;
    private float Timer;
    [SerializeField] float SneezeJump = 10f;
    Rigidbody2D rb;
    Animator animator;
    [SerializeField] private Image SneezBar;
    [SerializeField] private PassengerManager PassengerManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        Timer = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(Timer);
        if(Timer < TimerDuration )
        {
            Timer += Time.deltaTime;
            SneezBar.fillAmount = Timer / TimerDuration;
        }
        else
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, SneezeJump);
            animator.SetBool("IsJumping", true);
            Timer = 0;
            PassengerManager.LosePassenger(1f);

        }
        if (Input.GetButtonDown("Jump")){
            Timer = 0;
        }
    }
}

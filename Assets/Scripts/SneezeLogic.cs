using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class SneezeLogic : MonoBehaviour
{

    [SerializeField] float TimerDuration = 10f;
    private float Timer;
    [SerializeField] float SneezeJump = 10f;
    Rigidbody2D rb;
    Animator animator;
    [SerializeField] private Image SneezBar;
    [SerializeField] private PassengerManager PassengerManager;
    private AudioSource audio;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        Timer = 0f;
        audio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Timer < TimerDuration )
        {
            Timer += Time.deltaTime;
            SneezBar.fillAmount = Timer / TimerDuration;
        }
        else
        {
            Sneeze();

        }
        if (Input.GetButtonDown("Jump")){
            Timer = 0;
        }
    }

    private void Sneeze()
    {
        audio.Play();
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, SneezeJump);
        animator.SetBool("IsJumping", true);
        Timer = 0;
        PassengerManager.LosePassenger(1);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Furry"))
        {
            Sneeze();
        }
    }
}

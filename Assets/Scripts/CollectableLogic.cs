using UnityEngine;
using UnityEngine.Audio;

public class CollectableLogic : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private AudioSource Audio;
    private SpriteRenderer spriteRenderer;
    private Collider2D coinCollider;

    private void Start()
    {
        Audio = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        coinCollider = GetComponent<Collider2D>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Audio.Play();
            spriteRenderer.enabled = false; 
            coinCollider.enabled = false;
            Destroy(gameObject, 5);
        }
    }

   
}

using System;
using UnityEngine;

public class Bor3y : MonoBehaviour
{
    [SerializeField] private float speed;
    private float Move;

    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
    }

    // Update is called once per frame
    void Update()
    {
        Move = Input.GetAxis("Horizontal");
        
    }
}

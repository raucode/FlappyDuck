using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawnmuros : MonoBehaviour
{

    public GameObject muro;
    public float moveSpeed = 5f; // Velocidad de movimiento del personaje
    private Rigidbody2D rb; // Referencia al Rigidbody2D del personaje
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.velocity = new Vector2(-moveSpeed, rb.velocity.y); // Actualizar la velocidad solo en el eje X
    }

}

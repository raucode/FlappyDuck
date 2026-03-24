using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
public class jump : MonoBehaviour
{
    public machinestatus machinestatus;
    public GameObject uiElementGameOver;
    public GameObject uiPaused;
    public GameObject sprite;
    public Collider2D coll;
    private Rigidbody2D rb;
    public float speed= 1.5f;
    public Transform spawnPoint;
    public GameObject player;
    private float _rotationSpeed = 10f;

    // Start is called before the first frame update
    void Start()
    {
        coll = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate(){
                // Calcula la nueva rotación basada en la velocidad vertical
        float newRotationZ = rb.velocity.y * _rotationSpeed;
        
        // Limita la rotación entre -30 y 30 grados
        newRotationZ = Mathf.Clamp(newRotationZ, -10f, 10f);

        // Aplica la rotación al transform del objeto
        sprite.transform.rotation = Quaternion.Euler(0, 0, newRotationZ);
    }
    void Update()
    {
                //Check if the isTrigger option on the Collider2D is set to true or false


        if(Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)){
        rb.velocity = Vector2.up * speed;
    }
   }
       void OnTouchBegin()
    {
         rb.velocity = Vector2.up * speed;
    }
   void OnCollisionEnter2D(Collision2D other){
            if (other.collider.CompareTag("Muro"))
        {
            machinestatus.TogglePause();
            uiElementGameOver.SetActive(true);
            uiPaused.SetActive(false);
            machinestatus.SaveScore();
        }

    }
        private void OnTriggerEnter2D(Collider2D other)
    {
        // Verifica si el objeto que tocó al enemigo es una bala
        if (other.CompareTag("triggerscore"))
        {
            machinestatus.Count();
        }
}

}


using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ZoneCleaner : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Verifica si el objeto que tocó al enemigo es una bala
        if (other.CompareTag("1"))
        {
            // Opcional: Destruye la bala
            Destroy(other.gameObject);
        }
}
}

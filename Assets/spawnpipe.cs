using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class spawnpipe : MonoBehaviour
{
    public GameObject pipes;
    public float limiteMin = -100f; // Límite inferior del teletransporte en el eje Y
    public float limiteMax = 100f;  // Límite superior del teletransporte en el eje Y
    private float ultimoY;
    public Transform objeto;
    public float tiempoRestante = 0.5f;
    public float defaulTime = 0.5f;

    // Update is called once per frame
    void Update()
    {
            
        if (tiempoRestante > 0)
        {
            tiempoRestante -= Time.deltaTime;
        }
        else
        {
            // Cuando el tiempo se acaba, haz algo
            Teletransportar();
            Instantiate(pipes, objeto.position, objeto.rotation);
            tiempoRestante = defaulTime;
        }
    }
        void Teletransportar()
    {
        // Genera una nueva posición aleatoria en el rango especificado
        float nuevoY;
        do{
            nuevoY = Random.Range(limiteMin, limiteMax);
        }
        while (Mathf.Abs(nuevoY - ultimoY) < (limiteMax - limiteMin) * 0.3f);
               // Cambia la posición del objeto al nuevo valor Y, manteniendo X y Z constantes
        transform.position = new Vector3(transform.position.x, nuevoY, transform.position.z);

        // Actualiza el último valor de Y
        ultimoY = nuevoY;
    }
}

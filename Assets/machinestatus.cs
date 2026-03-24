using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEditor;

public class machinestatus : MonoBehaviour
{
    //-------------------------------------------------------------
    //                      Variables       //      Descript
    //-------------------------------------------------------------
    public skinManager skinManager;
    public jump jump;
    public GameObject player;               //      Jugador
    public Transform playerSpawn;           //   Spawn de jugador
    public Transform playerSkinPoint;       //   punto donde el player prueba sus skins
    public GameObject uiElement;            //       UI home
    public GameObject uiMenu;               //       UI menu
    public GameObject uiSkinSelect;         //    UI skin Select
    public GameObject uiBgSelect;             //       UI Backgroun Select
    public GameObject uiElementGameOver;    //     UI game over
    public GameObject uiScore;              //       UI score
    public GameObject uiPausedui;           //       UI pausa
    public GameObject uiIngame;             //       UI ingame
    public GameObject btPause;              //    Boton de pausa
    public TextMeshProUGUI highScoreText;   //    TEXT higscore
    public TextMeshProUGUI scoreText;       //     TEXT score
    private bool isPaused = false;          // Comprobador de pausa
    public int score = 0;                   //  Guardar el puntaje
    public string scoreKey = "estoesunapruebasilohackeassosgei";  //key para guardar el highscore
    public string skinKey = "skinkeylolll";  //key para guardar el highscore
    public string bgKey = "bgkeylollll";  //key para guardar el highscore


    //------------------------------------------------------------
    //                    Start
    //------------------------------------------------------------
    void Start(){
        TogglePause();
        int highScore = LoadScore();
        uiElementGameOver.SetActive(false);
        uiPausedui.SetActive(false);
        uiMenu.SetActive(false);
        uiIngame.SetActive(false);
        uiSkinSelect.SetActive(false);
        uiBgSelect.SetActive(false);
        score = 0;
        highScoreText.text = "High score" + "  "+ highScore;

    }

    //--------------------------------------------------------
    //               METODO DE PAUSED
    //--------------------------------------------------------
    public void TogglePause()
    {
        isPaused = !isPaused;

        // Pausar o reanudar la física
        Time.timeScale = isPaused ? 0 : 1;

        // Obtener todos los componentes en los hijos del objeto vacío
        foreach (Transform child in transform)
        {
            // Obtener todos los scripts en cada hijo y deshabilitarlos o habilitarlos
            MonoBehaviour[] scripts = child.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour script in scripts)
            {
                script.enabled = !isPaused;
            }

            // Si tus objetos usan Rigidbody o Rigidbody2D, puedes desactivar la física
            Rigidbody rb = child.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = isPaused;
            }

            Rigidbody2D rb2d = child.GetComponent<Rigidbody2D>();
            if (rb2d != null)
            {
                rb2d.simulated = !isPaused;
            }
        }
    }

    //---------------------------------------------------------
    //                 Resetear el juego al menu
    //---------------------------------------------------------
    public void Reset(){
        uiElementGameOver.SetActive(false);
        uiElement.SetActive(true);
        uiMenu.SetActive(false);
        uiIngame.SetActive(false);
        uiMenu .SetActive(false);
        player.transform.position = playerSpawn.position;
        EliminatedPipes("1");
        score = 0;
        scoreText.text = "0" ;
        UpdateScoreText();
        int highScore = LoadScore();
        highScoreText.text = "High score" + "  " +highScore;
    }



    //--------------------------------------------------------
    //               Setear el UI ingame
    //--------------------------------------------------------
    public void HideUIElement()
    {
        if (uiElement != null)
        {
            uiElement.SetActive(false);
            uiIngame.SetActive(true);
            btPause.SetActive(true);
            score = 0;
            scoreText.text = "0" ;
            UpdateScoreText();
        }
    }



    //---------------------------------------------------------
    //                  Entrar al UI del menu
    //---------------------------------------------------------
    public void Menu(){
        uiElement.SetActive(false);   //Desactivar el home
        uiMenu.SetActive(true);       //Activar el menu
        uiSkinSelect.SetActive(false); //Desactiva el skin select
        uiBgSelect.SetActive(false); //Desactiva el bg select
        player.transform.position = playerSpawn.position;
        
    }
    //---------------------------------------------------------
    //                  Entrar al UI de skin
    //---------------------------------------------------------
    public void Skin(){
        uiMenu.SetActive(false); //Desactivar el menu
        uiSkinSelect.SetActive(true);     //Activar el skin selector
        player.transform.position  = playerSkinPoint.position;
    }

    //---------------------------------------------------------
    //                  Entrar al UI de bg
    //---------------------------------------------------------
    public void Bg(){
        uiMenu.SetActive(false); //Desactivar el menu
        uiBgSelect.SetActive(true);     //Activar el skin selector
        player.transform.position  = playerSkinPoint.position;
    }



    //--------------------------------------------------------
    //               cambiar el UI de ingame a pause
    //--------------------------------------------------------
    public void Pausa(){
        btPause.SetActive(false);
        uiPausedui.SetActive(true);
    }


    //--------------------------------------------------------
    //               cambiar el UI de pause a ingame
    //--------------------------------------------------------    
    public void Despausa(){
        uiPausedui.SetActive(false);
        btPause.SetActive(true);
    }



    //--------------------------------------------------------
    //               Metodo para eliminar las tuberias
    //--------------------------------------------------------
    void EliminatedPipes(string tag){
                // Encuentra todos los objetos con la etiqueta especificada
        GameObject[] objectsWithTag = GameObject.FindGameObjectsWithTag(tag);

        // Recorre todos los objetos encontrados y destrúyelos
        foreach (GameObject obj in objectsWithTag)
        {
            Destroy(obj);
        }
    }


    //--------------------------------------------------------
    //               Debug get or quit a pause
    //--------------------------------------------------------
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))  //Comprueba si aprietas scape
        {
            TogglePause();  //Si lo aprietas pausa o despausa
        }
    }


    //--------------------------------------------------------
    //               Actualizar el score de la party
    //--------------------------------------------------------
        void UpdateScoreText()
    {
        scoreText.text = "" + score; // Actualiza el texto del marcador
    }


    //--------------------------------------------------------
    //               contar +1 al score
    //--------------------------------------------------------
        public void Count()
    {
        score ++; // Aumenta la puntuación
        UpdateScoreText(); // Actualiza el texto del UI
    }

    //--------------------------------------------------------
    //               Guardar el high score
    //--------------------------------------------------------
        public void SaveScore()
    {
        int highScore = PlayerPrefs.GetInt(scoreKey, 0); // Obtiene el score más alto guardado o 0 si no existe
        if (score > highScore)
        {
            PlayerPrefs.SetInt(scoreKey, score); // Guarda el nuevo score más alto
            PlayerPrefs.Save(); // Asegura que los datos se guarden en disco
            Debug.Log("Nuevo High Score Guardado: " + score);
        }
    }


    //--------------------------------------------------------
    //               Cargar el high score
    //--------------------------------------------------------
        public int LoadScore()
    {
        return PlayerPrefs.GetInt(scoreKey, 0); // Devuelve el score más alto guardado o 0 si no existe
    }

    //--------------------------------------------------------
    //               Cargar preferencias
    //--------------------------------------------------------
        public int LoadPreference(string key)
    {
        return PlayerPrefs.GetInt(key, 1); // Devuelve la skin escojido(si no existe devuelve el default)

    }
    
}
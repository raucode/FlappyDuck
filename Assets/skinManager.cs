using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class skinManager : MonoBehaviour
{
    public Animator animator; // Asigna el Animator del player en el Inspector
    public Button skinbutton;
    public Button bgbutton;
    public SpriteRenderer bg;
    public Sprite ducksprite;
    public Sprite duckabosssprite;
    public Sprite perrysprite;
    public Sprite lovesprite;
    public Sprite bg1;
    public Sprite bg2;
    public Sprite bg1sprite;
    public Sprite bg2sprite;
    public RuntimeAnimatorController duck;
    public RuntimeAnimatorController duckaboss;
    public RuntimeAnimatorController perry;
    public RuntimeAnimatorController love; // El nuevo Animator Controller para la nueva skin
    public string skinKey = "skinkeylolll";  //key para guardar el highscore
    public string bgKey = "bgkeylollll";  //key para guardar el highscore
    

    public void ChangeAnimatorController(int i)
    {
        
        switch (i)
        {
            case 1:
            {
            animator.runtimeAnimatorController = duck;  
            PlayerPrefs.SetInt(skinKey, 1);
            PlayerPrefs.Save();
            skinbutton.image.sprite = ducksprite;      
            break;
            }
            case 2:
            {
            animator.runtimeAnimatorController = duckaboss;   
            PlayerPrefs.SetInt(skinKey, 2);
            PlayerPrefs.Save();
            skinbutton.image.sprite = duckabosssprite;      
            break;
            }
            case 3:
            {
            animator.runtimeAnimatorController = perry;        
            PlayerPrefs.SetInt(skinKey, 3);
            PlayerPrefs.Save();
            skinbutton.image.sprite = perrysprite; 
            break;
            }
            case 4:
            {
            animator.runtimeAnimatorController = love;        
            PlayerPrefs.SetInt(skinKey, 4);
            PlayerPrefs.Save();
            skinbutton.image.sprite = lovesprite; 
            break;
            }
        }
         // Cambia el controlador de animaciones
    }
    
    //Cambia els prite dependiendo lo q selecciones
        public void ChangeBackgroundSprite(int i)
    {
        
        switch (i)
        {
            case 1:
            { 
            PlayerPrefs.SetInt(bgKey, 1);
            PlayerPrefs.Save();
            bg.sprite = bg1;    
            bgbutton.image.sprite = bg1sprite;   
            break;
            }
            case 2:
            {
            PlayerPrefs.SetInt(bgKey, 2); 
            PlayerPrefs.Save();
            bg.sprite =bg2;
            bgbutton.image.sprite = bg2sprite;
            break;
            }
        }
    }
    public void Duck(){
        ChangeAnimatorController(1);
    }
    public void DuckABoss(){
        ChangeAnimatorController(2);
    }
    public void Perry(){
        ChangeAnimatorController(3);
    }
    public void Love(){
        ChangeAnimatorController(4);
    }
    public void Bg1(){
        ChangeBackgroundSprite(1);
    }
    public void Bg2(){
        ChangeBackgroundSprite(2);
    }
}



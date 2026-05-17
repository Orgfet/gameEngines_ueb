using UnityEngine;
using UnityEngine.SceneManagement;

/**
 *  Verwaltet die Buttons vom GameOver Screen
 *
 *  @Author: FT & EZ
 */
public class ButtonManagement : MonoBehaviour
{
    [SerializeField] private string _menuScene;
    
    /**
     * Neustart vom momentanen Level und dessen Key & Coins 
     */
    public void RestartScene()
    { 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);    
    }
    
    /**
     * Führt zur MainMenu wieder
     */
    public void returnToMenu()
    { 
        SceneManager.LoadScene(_menuScene);
    }
}

using System;
using UnityEngine;

/**
 * Verwaltet das GameOver-Ereignis und benachrichtigt alle
 * @Author EZ
 */
public class EndScreen : MonoBehaviour
{
    public static EndScreen _Instance;
    public static event Action _OnGameOver;
    
    /**
    * Initialisiert die Singleton-Instanz dieses EndScreen-Controllers.
    */
    private void Awake()
    {
        if (_Instance != null && _Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _Instance = this;
    }
    
    /**
    * Löst das GameOver-Event aus.
    */
    private static void TriggerGameOver()
    {
        _OnGameOver?.Invoke();
    }
    
    /**
    * Simuliert ein GameOver direkt beim Start.
    */
    private void Start()
    {
        TriggerGameOver();
    }
}

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
/**
 * Countdown-Timer für Zonen.
 * Anzeige-Steuerung und Event bei Ablauf.
 * @Author: EZ
 */
public class UI_ZoneTimer : MonoBehaviour
{
    [SerializeField] private Text _timerText;
    private float _currentTime;
    public static event Action _OnTimeEnd;
    public static UI_ZoneTimer _instance;
    
    private bool _timerRunning;
    private Coroutine _timerCo;

    /**
     * Initialisiert Singleton und blendet die Timeranzeige aus.
     */
    private void Start()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        
        _timerText.enabled = false;
    }

    /**
     * Startet den Countdown, zeigt die Anzeige und verhindert Mehrfachstart 
     */
    public void StartTimer()
    {
        if (_timerRunning) return;
        _timerRunning = true;
        _timerText.enabled = true;
        _timerCo = StartCoroutine(TimerLoop());
    }
    
    /**
    * Deaktiviert/stoppt den Timer
    */
    public void StopTimer()
    {
        if (!_timerRunning) return;
        _timerRunning = false;
        if (_timerCo != null) StopCoroutine(_timerCo);
        _timerCo = null;
    }
    
    /**
     * Setzt Restzeit auf 0, aktualisiert die Anzeige und blendet sie aus
     */
    private void ResetTimer()
    {
        _currentTime = 0f;
        UpdateTimerText();
        _timerText.enabled = false;
    }

    /**
     * Komfort: Stoppt den Timer und setzt ihn komplett zurück.
     */
    public void StopAndReset()
    {
        StopTimer();
        ResetTimer();
    }
    
    /**
     * Coroutine: Zählt _currentTime pro Frame herunter. bricht bei externem Stop ab, sonst triggert GameOver. 
     */
    private IEnumerator TimerLoop()
    {
        while (_timerRunning && _currentTime > 0f)
        {
            _currentTime -= Time.deltaTime;

            if (_currentTime < 0f)
                _currentTime = 0f; 

            UpdateTimerText();
            yield return null;
        }
        
        // Wenn extern gestoppt wurde, kein GameOver
        if (!_timerRunning) yield break;

        _timerRunning = false;
        GameOver();
    }
    
    /**
    * Berechnet die Zeit pro frame in Minute/Sekunde und gibt als 00(min): 00(sek) aus
    */
    private void UpdateTimerText()
    {
        int minutes = Mathf.FloorToInt(_currentTime / 60f);
        int seconds = Mathf.FloorToInt(_currentTime % 60f);
        _timerText.text = $"{minutes:00}:{seconds:00}";
    }
    
    /**
     * Liefert die aktuelle Restzeit in Sekunden.
     */
    public float GetCurrentTime()
    {
        return _currentTime;
    }
    
    /**
     * Setzt die Restzeit von außen
     */
    public void InitialiateCurrentTime(float currentTime)
    {
        _currentTime = currentTime;
    }
    
    /**
    * Wird aufgerufen, wenn das Spiel verloren wurde.
    * Zeigt das GameOver-UI an und setzt den entsprechenden Text.
    */
    private void GameOver()
    {
        _OnTimeEnd?.Invoke();
    }
    

}

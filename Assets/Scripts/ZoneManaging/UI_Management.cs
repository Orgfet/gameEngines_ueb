using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
/** 
 * Zentrale UI-Steuerung für Timer, Punkte und Zonen-Daten.
 * @Author: EZ
 */ 
public class UI_Management : MonoBehaviour
{
    [SerializeField] private GameObject[] _areas = new GameObject[3];

    [SerializeField] private Text _timerText;
    [SerializeField] private Text _scoreText;
    [SerializeField] private float _currentTime = 0;
    [SerializeField] private int _maxPoints = 100000;
    [SerializeField] private int _packageBasePoints = 1000;
    [SerializeField] private int _penaltyPerSecond = 5;

    private float _timeAmount;

    public static UI_Management _instance;
    private int _score;
    private int _penalty;

    private bool _timerRunning;
    private Coroutine _timerCo;

    public enum AreaName
    {
        Area_Endrit,
        Area_Martin,
        Area_Felix
    }
    /** 
     * Initialisiert Singleton, blendet Timer aus und setzt Score-Anzeige.
     */
    private void Start()
    {
        if (_instance == null)
        {
            _instance = this;
        }

        _timerRunning = false;
        _timerText.enabled = false;
        _scoreText.text = "0";
    }
    
    /**
     * Startet den Runden-Timer, zeigt die Zeit an und verhindert Mehrfachstart.
     */
    public void StartTimer()
    {
        if (_timerRunning) return;
        _scoreText.text = _score.ToString();
        _timerRunning = true;
        _timerText.enabled = true;

        _timerCo = StartCoroutine(TimerLoop());
    }

    /**
    * Deaktiviert/stoppt den Timer
    */
    private void StopTimer()
    {
        if (!_timerRunning) return;
        _timerRunning = false;
        if (_timerCo != null) StopCoroutine(_timerCo);
        _timerCo = null;
    }
    
    /**
     * Setzt die verstrichene Zeit auf 0, aktualisiert die Anzeige und blendet den Timer aus.
     */
    public void ResetTimer()
    {
        _currentTime = 0;
        UpdateTimerText();
        _timerText.enabled = false;
        _timerRunning = false;
    }

    /**
     * Komfort: Setzt Punkte zurück und ruft StopTimer + ResetTimer auf.
     */
    public void StopAndReset()
    {
        _score = 0;
        _scoreText.text = "0";
        StopTimer();
        ResetTimer();
    }
    
    /**
     * Coroutine: Erhöht _currentTime pro Frame und aktualisiert die Textanzeige.
     */
    private IEnumerator TimerLoop()
    {
        while (_timerRunning)
        {
            _currentTime += Time.deltaTime;
            UpdateTimerText();
            yield return null; // nächster Frame
        }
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
     * Berechnet Paketpunkte (Basis − Zeitstrafe), addiert bis zum Limit _maxPoints und zeigt an.
     */
    public void CalculateScore()
    {
        int seconds = Mathf.FloorToInt(_currentTime);
        int packageScore = Mathf.Max(_packageBasePoints - seconds * _penaltyPerSecond, 0);

        _score = Mathf.Min(_score + packageScore, _maxPoints);

        _scoreText.text = _score.ToString();
    }
    
    /**
     * Aktuellen Score/Zeit in die Daten der Zone 'area' und setzt UI zurück. 
     */
    public void SwitchAreaData(AreaName area)
    {
        int idx = (int)area;
        _areas[idx].GetComponent<UI_AreaData>()._score = _score;
        _areas[idx].GetComponent<UI_AreaData>()._areaCurrentUsedTime = UI_ZoneTimer._instance.GetCurrentTime();
        //StopAndReset();
    }
    
    /**
     * Lädt Score/Zeit aus den Daten der Zone 'area' und aktualisiert Timer- und Score-Anzeige.
     */
    public void SwitchToData(AreaName area)
    {
        int idx = (int)area;
        _score = _areas[idx].GetComponent<UI_AreaData>()._score;
        UI_ZoneTimer._instance.InitialiateCurrentTime(_areas[idx].GetComponent<UI_AreaData>()._areaCurrentUsedTime);
        _scoreText.text = _score.ToString();
    }
    
}

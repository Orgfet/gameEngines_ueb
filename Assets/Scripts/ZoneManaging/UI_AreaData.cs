using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
/**
 * Zonen-Daten (Score, Restzeit) und GameOver-Reaktion inkl. Highscore-Speicherung.
 * @Author: EZ
 */
public class UI_AreaData : MonoBehaviour
{
    [HideInInspector] public int _score = 0;
     public float _areaCurrentUsedTime = 240f;
     public UI_Management.AreaName zone;

     /**
      * Beim Aktivieren: Abonniert EndScreen._OnGameOver.
      */
     private void OnEnable()
     {
         EndScreen._OnGameOver += TimeOut;
     }
     
    /**
     *  Beim Deaktivieren: Entfernt Abo von EndScreen._OnGameOver.
     */
     private void OnDisable()
     {
         EndScreen._OnGameOver -= TimeOut;
     }
    
    /**
     * GameOver-Handler: Restzeit > 0 → Komponente deaktivieren sonst Highscore für 'zone' speichern.
     */
     private void TimeOut()
     {
         if (_areaCurrentUsedTime > 0f) { enabled = false; }
         else
         {
             // Highscore speichern
             int idx = (int)zone;
            Debug.Log("Zone:" + idx);
            HighscoreManager.Instance.AddHighscore(idx, _score);   
         }
     }
}

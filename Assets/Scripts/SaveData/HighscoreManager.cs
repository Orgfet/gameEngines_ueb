using UnityEngine;
using System.Linq;
using System.Collections.Generic;


/**
 * Nutzt Savesystem um Highscore zu Added und zu laden
 *  Authoer: FT
 */
public class HighscoreManager : MonoBehaviour
{
    public static HighscoreManager Instance;

    // Referenz auf das SaveSystem
    private SaveSystem saveSystem;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            
            // SaveSystem initialisieren und Daten laden
            saveSystem = new SaveSystem();
            saveSystem.Load();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Fügt einen neuen Highscore für eine Zone hinzu.
    /// Überschreibt nur, wenn der neue Score besser ist.
    /// </summary>
    /// <param name="zoneIndex">Index der Zone (0 = Zone1, 1 = Zone2, 2 = Zone3)</param>
    /// <param name="score">Der erreichte Score</param>
    public void AddHighscore(int zoneIndex, int score)
    {
        // Sicherstellen, dass der Index gültig ist
        if (zoneIndex < 0 || zoneIndex >= saveSystem.saveData.highscores.Length) return;

        // Nur speichern, wenn Score besser ist
        if (score > saveSystem.saveData.highscores[zoneIndex])
        {
            saveSystem.saveData.highscores[zoneIndex] = score;
            saveSystem.Save();
        }
    }

    /// <summary>
    /// Gibt den gespeicherten Highscore für eine Zone zurück.
    /// </summary>
    /// <param name="zoneIndex">Index der Zone</param>
    /// <returns>Highscore der Zone (oder 0, falls ungültiger Index)</returns>
    public int GetHighscore(int zoneIndex)
    {
        if (zoneIndex < 0 || zoneIndex >= saveSystem.saveData.highscores.Length) return 0;
        return saveSystem.saveData.highscores[zoneIndex];
    }
}

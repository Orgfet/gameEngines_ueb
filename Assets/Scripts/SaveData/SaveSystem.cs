using UnityEngine;
using System.IO;

/**
 * Handelt das speichern und laden
 * Author: FT
 */
public class SaveSystem 
{
    // Speicherpfad für die Save-Datei, liegt im persistentDataPath von Unity (plattformübergreifend gültig).
    // "save.json" wird im Ordner erstellt.
    private static string savePath = Path.Combine(Application.persistentDataPath, "save.json");
    
    // Hier werden alle zu speichernden Daten gehalten.
    public SaveData saveData = new SaveData();
    
    /// <summary>
    /// Speichert die aktuellen Daten ins Dateisystem als JSON.
    /// </summary>
    public void Save()
    {
        // Daten aus saveData in einen JSON-String umwandeln
        string json = JsonUtility.ToJson(saveData, true);
        
        // JSON in die Datei schreiben (überschreibt vorhandene Datei).
        File.WriteAllText(savePath, json);
        Debug.Log("Gespeichert: " + savePath);
    }

    /// <summary>
    /// Lädt die Daten aus der Save-Datei, falls vorhanden.
    /// </summary>
    public void Load()
    {
        if (File.Exists(savePath))
        {
            // Datei lesen
            string json = File.ReadAllText(savePath);
            
            // JSON zurück in ein SaveData-Objekt umwandeln
            saveData = JsonUtility.FromJson<SaveData>(json);
            Debug.Log("Geladen: " + savePath);
        }
        else
        {
            // Falls keine Datei vorhanden ist, wird ein neues SaveData-Objekt erstellt.
            saveData = new SaveData(); // neue Daten falls keine Savefile
            Debug.Log("Keine Savefile gefunden, neue erstellt.");
        }
    }
}
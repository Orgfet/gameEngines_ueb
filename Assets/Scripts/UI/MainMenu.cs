
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/**
 * Verwaltung des Hauptmenüs
 * 
 * @author Martin Nguyen
 */
public class MainMenu : MonoBehaviour 
{
    [SerializeField] private RawImage levelImg;
    [SerializeField] private Texture level1;
    [SerializeField] private Texture level2;
    [SerializeField] private Texture level3;

    [SerializeField] private GameObject dropDown;
    [SerializeField] private TMP_Text highscore;
    private TMP_Dropdown drop;

    const int MAX_LEVEL = 2;
    private static int levelIdx = 0;

    public void Start()
    {
        List<string> list = QualitySettings.names.ToList();
        foreach (string name in list)
        {
            Debug.Log(name);
        }
        drop = dropDown.GetComponent<TMP_Dropdown>();
        drop.ClearOptions();
        drop.AddOptions(list);
        DetermineLevel(levelIdx);
    }

    /// <summary>
    /// Entscheidet anhand des übergebenen Parameters das Gebiet, 
    /// das im Hauptmenü angezeigt werden soll
    /// </summary>
    /// <param name="idx"> Index des Gebiets </param>
    private void DetermineLevel(int idx)
    {
        highscore.alignment = TextAlignmentOptions.Top;
        switch (idx)
        {
            case 0:
                highscore.text = "Zone E: " + HighscoreManager.Instance.GetHighscore(0);
                levelImg.texture = level1;
                break;
            case 1:
                highscore.SetText("Zone M: " + HighscoreManager.Instance.GetHighscore(1));
                levelImg.texture = level3;
                break;
            case 2:
                highscore.SetText("Zone F: " + HighscoreManager.Instance.GetHighscore(2));
                levelImg.texture = level2;
                break;
        }
    }

    /// <summary>
    /// Erhöht den Index um eins und wechselt das dargestellte Gebiet
    /// </summary>
    public void OnRightClicked()
    {
        levelIdx++;
        levelIdx = levelIdx > MAX_LEVEL ? 0: levelIdx;
        Debug.Log(levelIdx);
        DetermineLevel(levelIdx);
    }

    /// <summary>
    /// Verringert den Index um eins und wechselt das dargestellte Gebiet
    /// </summary>
    public void OnLeftClicked()
    {
        levelIdx--;
        levelIdx = levelIdx < 0 ? MAX_LEVEL : levelIdx;
        Debug.Log(levelIdx);
        DetermineLevel(levelIdx);
    }

    /// <summary>
    /// Wechselt die Szene in die Spielwelt
    /// </summary>
    public void OnPlayClicked()
    {
        SceneManager.LoadScene("OpenWorld");

    }

    /// <summary>
    /// Schließt das Programm
    /// </summary>
    public void OnQuit()
    {
        Application.Quit();
        Debug.Log("Programm beendet");
    }

    /// <summary>
    /// Setzt die Grafikqualitäts-Einstellungen
    /// </summary>
    public void OnQualitySettingsClicked()
    {
        QualitySettings.SetQualityLevel(drop.value,true);
    }

    /// <summary>
    /// Setzt das aktuelle Gebiet
    /// </summary>
    public static void SetLevelIdx(int idx)
    {
        levelIdx = idx;
    }

    /// <summary>
    /// Liefert den aktuellen Index zurück
    /// </summary>
    public static int GetLevelIdx()
    {
        return levelIdx;
    }
}

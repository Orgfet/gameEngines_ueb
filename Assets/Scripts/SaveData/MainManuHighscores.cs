using UnityEngine;
using TMPro;

/**
 * Highscores im MM anzeigen
 * Author FT
 */
public class MainMenuHighscores : MonoBehaviour
{
    public TextMeshProUGUI zone1Text;
    public TextMeshProUGUI zone2Text;
    public TextMeshProUGUI zone3Text;

    private void Start()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        // Laden der Scores
        if (HighscoreManager.Instance != null)
        {
            zone1Text.text = "Zone E: " + HighscoreManager.Instance.GetHighscore(0);
            zone2Text.text = "Zone M: " + HighscoreManager.Instance.GetHighscore(1);
            zone3Text.text = "Zone F: " + HighscoreManager.Instance.GetHighscore(2);
        }
        else
        {
            //Platzhalter wenn nix vorhanden ist.
            zone1Text.text = "Zone E: -";
            zone2Text.text = "Zone M: -";
            zone3Text.text = "Zone F: -";
        }
    }
}
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GearShiftAdvisor : MonoBehaviour
{
    [Header("Car Reference")] [SerializeField]
    private CarController car;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI shiftAdviceText;

    [Header("Ganggrenzen (km/h)")]
    private int[] gearMaxSpeeds = { 0, 30, 60, 80, 100, 300 }; // Für Gang 1 bis 6
    private int tolerance = 10;

    void Update()
    {
        if (car == null)
        {
            speedText.text = "--- km/h";
            shiftAdviceText.text = "Motor aus";
            return;
        }
        
        // Geschwindigkeit anzeigen && casting
        int currenSpeedinKmH = (int)car.CurrentSpeedKmH;
        int kmh = currenSpeedinKmH;
        speedText.text = kmh + " km/h";

        int gear = car.CurrentGear;
        if (gear <= 0 || gear > gearMaxSpeeds.Length) {
            shiftAdviceText.text = "Leerlauf";
            return;
        }

        int maxForGear = gearMaxSpeeds[gear - 1];

        // Anzeige-Logik
        if (kmh > maxForGear + tolerance)
        {
            shiftAdviceText.text = "HOCHSCHALTEN";
        }
        else if (gear > 1 && kmh < gearMaxSpeeds[gear - 2] - tolerance)
        {
            shiftAdviceText.text = "RUNTERSCHALTEN";
        }
        else
        {
            shiftAdviceText.text = "";
        }
    }
}

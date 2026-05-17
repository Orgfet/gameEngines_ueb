using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/**
 * Verwaltet Paketziele und deren Sichtbarkeit.
 * Aktiviert nacheinander Ziele und kontrolliert, ob ein neuer Auftrag erlaubt ist.
 * @Author: EZ
 */
public class PackagesManagement : MonoBehaviour
{
    [SerializeField] private List<GameObject> _packagesStart;
    [SerializeField] private List<GameObject> _packagesDestination;
    private int _packagesAmount;
    private bool _isDestination;
    private int _currentAmount;
    private bool _questActive;
    private int _randomIndex;

    private string currentZone = "";
    private string activeQuestZone = "";

    // Start is called before the first frame update
    private void Start()
    {
        _packagesAmount = 0;
        _currentAmount = 0;

        PackagesVisual(false, _packagesDestination);
    }

    /**
     * Aufruf durch DeliveryZone, wenn Spieler in neue Zone fährt.
     * @param newZone: Name der Zone.
     */
    public void EnterZone(string newZone)
    {
        Debug.Log("Spieler ist jetzt in Zone: " + newZone);
        currentZone = newZone;
        
        // Falls Quest aktiv und Zone ≠ Quest-Zone → Quest failt
        if (_questActive && currentZone != activeQuestZone)
        {
            Debug.LogWarning($" Quest fehlgeschlagen: Gebiet verlassen! ({activeQuestZone} ➜ {currentZone})");
            _questActive = false;
            activeQuestZone = "";
        }
    }
    
    /**
     *  Aufruf durch DeliveryZone, wenn Spieler in momentane Zone verlässt.
     *  Quest wird abgebrochen und in der Welt wieder aktiv gemacht.
     */
    public void ExitZone()
    {

        if (_randomIndex < _packagesDestination.Count && _packagesDestination[_randomIndex] != null)
        {
            _packagesDestination[_randomIndex].SetActive(false);
            _questActive = false; // Optional: Zustand aktualisieren
            PackagesVisual(true, _packagesStart);
            
            _packagesAmount = 0;
            Debug.Log($"Quest '{_randomIndex}' wurde durch Verlassen der Zone abgebrochen.");
        }
    }
    
    /**
     * Aktiviert das nächste Paket-Ziel, wenn möglich.
     */
    public void AddPackage()
    {
        if (_packagesDestination.Count == 0) return;
        // Zufallsindex zwischen 0 (inkl.) und Count (exkl.)
        _randomIndex = UnityEngine.Random.Range(0, _packagesDestination.Count);
        
        if (_packagesDestination[_randomIndex] != null) _packagesDestination[_randomIndex].SetActive(true);

        _questActive = true;
        _currentAmount = _packagesAmount;
        _packagesAmount++;
    }
    
    /**
     * Gibt frei, dass wieder ein neuer Quest getriggert werden darf.
     * Löscht das Paket endgültig von der Liste
     */
    public void QuestCompleted()
    {
        _packagesDestination.RemoveAt(_randomIndex);
        
        // Entfernt abgegebene Packet
        foreach (var obj in _packagesStart.ToList())
        {
            if (!obj.activeSelf)
            {
                 _packagesStart.Remove(obj);
                Destroy(obj);
            }
        }
        _questActive = false;
        UI_Management._instance.CalculateScore();
    }
    
    /**
     * Gibt an, ob aktuell ein neuer Quest erlaubt ist.
     */
    public bool IsNewQuestAllowed()
    {
        return _questActive;
    }
    
    /**
     * Anhand vom Mood bestimmt den Zustand welcher alle Gameobjekte aktiv/Deaktiviert sein sollen.
     * @param mood: Bestimmung, ob alle übergebene GameObjects aktiv sein sollen
     * @param _packagesDestOrStart: die gesamten Gameobjekte.
     */
    private void PackagesVisual(bool mood, List<GameObject> _packagesDestOrStart)
    {
        foreach (var obj in _packagesDestOrStart)
        { 
            obj.SetActive(mood);
        }
    }
}

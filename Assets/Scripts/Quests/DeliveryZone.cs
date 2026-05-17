using System;
using UnityEngine;

/**
 * Verwaltet das Veralten mit dem Spieler und den Bereichen.
 * @Author: EZ
 */
public class DeliveryZone : MonoBehaviour
{
    public UI_Management.AreaName zone;
    private bool _active = false; 
    [SerializeField] private PackagesManagement _packagesManagement;
    [SerializeField] private GameObject _TimeOverUIPrefab;
    /**
     * Abonniert 
     */
    private void OnEnable()
    {
        UI_ZoneTimer._OnTimeEnd += Conclusion;
    }
    
    /**
    * De Abonniert
    */
    private void OnDisable()
    {
        UI_ZoneTimer._OnTimeEnd -= Conclusion;
    }
    
    /**
    * Aktualisiert die UI auf die Bereichsdaten der aktuellen Zone und zeigt
    * das „Zeit abgelaufen“-UI an.
    */
    private void Conclusion()
    {
        if (_active)
        {
            UI_Management._instance.SwitchAreaData(zone);
            Instantiate(_TimeOverUIPrefab);
        }

    }
    
    /**
     * Auslöser in PackageManagement sollte der Spieler den Bereich betreten.
     * Data Switch zu letzten gespeicherten stand im AreaData
     */    
    private void OnTriggerEnter(Collider other)
    {
        if (_active) return;
        if (other.CompareTag("Player"))
        {
            _active = true;
            _packagesManagement.EnterZone(zone.ToString());
            UI_Management._instance.SwitchToData(zone);
            UI_ZoneTimer._instance.StartTimer();

        }
    }
    
    /**
     * Auslöser in PackageManagement sollte der Spieler den Bereich Verlassen.
     * Data Switch zu aktuellen stand im AreaData speichern
     */
    private void OnTriggerExit(Collider other)
    {
        if (!_active) return;
        if (other.CompareTag("Player"))
        {
            _active = false;
            _packagesManagement.ExitZone();
            UI_Management._instance.SwitchAreaData(zone);
            UI_Management._instance.StopAndReset();
            UI_ZoneTimer._instance.StopAndReset();
        }
        
    }
}

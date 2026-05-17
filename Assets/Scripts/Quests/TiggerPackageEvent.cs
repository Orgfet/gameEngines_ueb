using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/**
 * Startet die Transport Quest.
 * @Author: EZ
 */
public class TiggerPackageEvent : MonoBehaviour
{
    
    public UnityEvent _onTriggerQuest;
    private bool _currentQuest;
    
    /**
     * Startet die Transport Quest solang keine separate aktiv ist.
     * Startet den Quest Zeit aufwand zaehler
     */
    private void OnTriggerEnter(Collider other)
    {
        if (GetComponentInParent<PackagesManagement>().IsNewQuestAllowed()) return;

        _onTriggerQuest?.Invoke();
        UI_Management._instance.StartTimer();
        if (other.CompareTag("Player")) gameObject.SetActive(false);
    }
}

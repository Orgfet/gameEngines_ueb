using UnityEngine;
using UnityEngine.Events;

/**
 * Löst beim Betreten des Triggers durch den Spieler ein Quest-Event aus.
 * @Author: EZ
 */
public class TranferPackage : MonoBehaviour
{
    public UnityEvent _onTriggerExitQuest;
    
    /**
     * Schließt die Transport Quest ab.
     * Resettet den quest Timer
     * Destroy ZielObjekt
     */
    private void OnTriggerEnter(Collider other)
    {
        // Nächstes Paket nun nutzbar
        _onTriggerExitQuest?.Invoke();
        UI_Management._instance.ResetTimer();
        if (other.CompareTag("Player")) Destroy(gameObject);
    }
}

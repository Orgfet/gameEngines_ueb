using UnityEngine;

/**
 * Trigger-Zone am Fahrzeug: ermittelt, ob der Spieler im Collider steht via _instance.
 * @Author: EZ
 */
public class CarTrigger : MonoBehaviour
{
    public bool playerIsInside = false;

    public static CarTrigger _instance;
    
    /**
     * Initialisiert die _instance beim Laden.
     */
    private void Awake()
    {
        if (_instance == null) _instance = this;
    }
    
    /**
     * Wenn der Spieler im Trigger bleibt: setzt playerIsInside auf true.
     * @param other: Collider, wenn der Player betritt auf true setzen.
     */
    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsInside = true;
        }
    }
    
    /**
     *  Wenn der Spieler den Trigger verlässt: setzt playerIsInside auf false.
     *  @param other: Collider, wenn der Player verlässt auf false setzen.
     */
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsInside = false;
        }
    }
    
    /**
     * Liefert zurück, ob der Spieler aktuell im Fahrzeug-Trigger ist.
     */
    public bool IsPlayerInside()
    {
        return playerIsInside;
    }
    
    
}

using UnityEngine;
using UnityEngine.Purchasing;
/**
 * Verwaltung von Teleport in Spielwelt
 * 
 * @author Martin Nguyen
 */
public class Teleportion : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject point1;
    [SerializeField] private GameObject point2;
    [SerializeField] private GameObject point3;
    [SerializeField] private GameObject mid;

    /// <summary>
    /// Setzt den Spieler anhand des ausgewählten Gebiets kurz vor dem jeweiligen Gebiet
    /// </summary>
    private Transform GetSpawn(int idx)
    {
        Transform pos;
        switch (idx)
        {
            case 0:
                pos = point1.transform;
                break;
            case 1:
                pos = point2.transform;
                break;
            case 2:
                pos = point3.transform;
                break;
            default:
                pos = mid.transform;
                break;
        }

        return pos;
    }
    private void Start()
    {
        player.transform.position = GetSpawn(MainMenu.GetLevelIdx()).position;
    }
}

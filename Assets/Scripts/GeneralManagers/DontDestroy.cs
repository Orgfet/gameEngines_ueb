using UnityEngine;
/**
 * Verwaltung von Objekten in DontDestroyOnLoad
 * 
 * @author Martin Nguyen
 */
public class DontDetroy : MonoBehaviour
{

    private static GameObject[] gameObjects = new GameObject[1];
    [SerializeField] int idx;
    void Awake()
    {
        //Objekt speichern
        if (gameObjects[idx] == null)
        {
            gameObjects[idx] = gameObject;
            DontDestroyOnLoad(gameObject);
        //Objekt löschen, falls bereits vorhanden
        } else if (gameObjects[idx] != gameObject)
        {
            Destroy(gameObject);
        }
    }
}

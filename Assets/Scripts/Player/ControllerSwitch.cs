using UnityEngine;
using UnityEngine.InputSystem;

/**
 * Schaltet die Kontrolle zwischen Spieler und Auto.
 * Verwaltet die Aktivierung relevanter Komponenten für Steuerung und Input.
 * @Author: EZ & FT
 */
public class ControllerSwitch : MonoBehaviour
{
    [SerializeField] private GameObject _playerObject;
    [SerializeField] private GameObject _carObject;

    private PlayerInput _carInput;
    private enum ControlMode { Player, Car }
    private ControlMode _currentMode = ControlMode.Player;
    
    private CarController _carController;
    public static ControllerSwitch _controllerSwitch;
    [SerializeField] private GameObject playerCamera;
    [SerializeField] private GameObject carCamera;
    
    /**
     * Globale Referenz auf dieses Objekt.
     */
    private void Awake()
    {
        if (_controllerSwitch == null) _controllerSwitch = this;
        
        _carInput = _carObject.GetComponentInChildren<PlayerInput>();
        _carController = _carObject.GetComponentInChildren<CarController>();
    }
    
    /**
     * Abonniert EndScreen._OnGameOver, damit bei Spielende TimeOut() ausgelöst wird.
     */
    private void OnEnable()
    {
        EndScreen._OnGameOver += TimeOut;
    }
    
    /**
     * Beim Deaktivieren: Hebt das Abo von EndScreen._OnGameOver auf, um doppelte Aufrufe/Leaks zu vermeiden. 
     */
    private void OnDisable()
    {
        EndScreen._OnGameOver -= TimeOut;
    }
    
    /**
     * Deaktiviert diese Komponente.
     */
    private void TimeOut()
    {
        enabled = false;
    }
    
    /**
     * Initialisiert Auto-Komponenten und startet im Spieler-Modus.
     */
    void Start()
    {
        // Nur Spieler ist zu Beginn aktiv
        SetControlMode(ControlMode.Player);
        playerCamera.SetActive(true);
        carCamera.SetActive(false);
    }
    
    /**
     * Schaltet den Kontrollmodus nach einer Animation.
     * Ein- oder Aussteigen ausgelöst.
     */
    public void SwitchControlAfterAnimation()
    {
        SetControlMode(_currentMode == ControlMode.Player ? ControlMode.Car : ControlMode.Player);
    }
    
    /**
     * Aktiviert/Deaktiviert Steuerung und Input je nach Modus.
     */
    private void SetControlMode(ControlMode mode)
    {
        _currentMode = mode;

        if (mode == ControlMode.Player)
        {
            playerCamera.SetActive(true);
            carCamera.SetActive(false);
            _carController.enabled = false;
            _carInput.enabled = false;

        }
        else // Car Mode
        {
            playerCamera.SetActive(false);
            carCamera.SetActive(true);
            _playerObject.transform.SetParent(_carObject.transform);
            _carController.enabled = true;
            _carInput.enabled = true;
        }
    }

}

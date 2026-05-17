using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using System.Collections;

/**
 * Code für das Autofahren Manuel und Automatik
 * Author: FT
 */

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Fahrdaten pro Gang")]
    [SerializeField] private float[] _gearSpeedLimits = { 0f, 20f, 40f, 60f, 80f, 100f, 200f };
    [SerializeField] private float[] _minSpeedPerGear = { 0f, 0f, 15f, 30f, 50f, 70f, 90f };
    [SerializeField] private float _accelerationForce = 1000f; // Beschleunigungskraft
    [SerializeField] private float _steerSpeed = 50f; // Drehgeschwindigkeit beim Lenken

    [Header("Camera Settings")]
    public Camera assignedCamera; // Die Kamera, die übergeben wird
    [SerializeField] private Vector3 cameraOffset = new Vector3(0, 3, -6);
    [SerializeField] private float cameraRotationSpeed = 100f;
    [SerializeField] private float minYAngle = -10f;
    [SerializeField] private float maxYAngle = 60f;

    [Header("Schaltautomatik")] [SerializeField]
    private static bool schlatautomatik = true; // Ob automatisch geschaltet werden soll


    private Vector2 _lookInput;
    
    private float cameraYaw = 0f; // Horizontale Kamerarotation
    private float cameraPitch = 15f; // Vertikale Kamerarotation


    [Header("Events")]
    private UnityEvent _onEngineStalled;
    private UnityEvent _onEngineRestarted;

    [Header("Debug Info")]
    [SerializeField] private int _currentGear = 0;
    [SerializeField] private bool _clutchPressed = false;
    [SerializeField] private float _currentSpeedKmH;

    private Rigidbody _rb;
    private float _throttleInput;
    private float _steerInput;

    // Getter für andere skripte
    public int CurrentGear => _currentGear;
    public float CurrentSpeedKmH => _currentSpeedKmH;

    
        
    private void OnEnable()
    {
        EndScreen._OnGameOver += TimeOut;
    }

    private void OnDisable()
    {
        EndScreen._OnGameOver -= TimeOut;
    }
    
    private void TimeOut()
    {
        enabled = false;
    }
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.centerOfMass = new Vector3(0, -0.5f, 0); // Schwerpunt setzen
        
    }

    private void Update()
    {
        // Geschwindigkeit berechnen und speichern
        _currentSpeedKmH = _rb.velocity.magnitude * 3.6f;
    }

    private void LateUpdate()
    {
        if (assignedCamera == null) return;
        
        // Input in Kamera-Rotation umrechnen
        cameraYaw += _lookInput.x * cameraRotationSpeed * Time.deltaTime;
        cameraPitch += _lookInput.y * cameraRotationSpeed * Time.deltaTime;
        cameraPitch = Mathf.Clamp(cameraPitch, minYAngle, maxYAngle);
        
        // Kamera-Position berechnen
        Quaternion rotation = Quaternion.Euler(cameraPitch, cameraYaw, 0);
        Vector3 cameraPos = transform.position + rotation * cameraOffset;
        
        assignedCamera.transform.position = cameraPos;
        assignedCamera.transform.LookAt(transform.position + Vector3.up * 1.5f);
    }



    private void FixedUpdate()
    {
        float currentSpeed = _rb.velocity.magnitude * 3.6f;
        _currentSpeedKmH = currentSpeed;

        transform.Rotate(0f, _steerInput * _steerSpeed * Time.fixedDeltaTime, 0f);
        
        // Automatik oder manuell
        if (schlatautomatik)
        {
            // Automatisch aus Leerlauf in 1
            if (_currentGear == 0)
            {
                _currentGear = 1;
                Debug.Log("Automatik: Start in Gang 1");
            }

            ChangeGearAutomatically();
        }

        // Keie bewegungs input annehmen wenn in Gear 0 oder Kupplung gedrückt ist
        if (_clutchPressed || _currentGear == 0) return;

        float maxSpeedForGear = _gearSpeedLimits[_currentGear];

        if (currentSpeed < maxSpeedForGear)
        {
            Vector3 force = transform.forward * _throttleInput * _accelerationForce;
            _rb.AddForce(force * Time.fixedDeltaTime, ForceMode.Force);
        }
        else
        {
            _rb.velocity *= 0.995f;
        }
    }

    /**
     * Void die für die Atomatik option zuständig ist
     */
    private void ChangeGearAutomatically()
    {
        // Hochschalten
        if (_currentGear < _gearSpeedLimits.Length - 1 && _currentSpeedKmH > _gearSpeedLimits[_currentGear])
        {
            _currentGear++;
            Debug.Log("Automatik: Hochgeschaltet auf Gang " + _currentGear);
        }
        // Runterschalten
        else if (_currentGear > 1 && _currentSpeedKmH < _minSpeedPerGear[_currentGear])
        {
            _currentGear--;
            Debug.Log("Automatik: Runtergeschaltet auf Gang " + _currentGear);
        }
    }

    //Input Asset sachen
    
    public void OnThrottle(InputValue value)
    {
        _throttleInput = value.Get<float>();
    }

    public void OnSteer(InputValue value)
    {
        _steerInput = value.Get<float>();
    }

    public void OnClutch(InputValue value)
    {
        _clutchPressed = value.Get<float>() > 0.5f;
    }

    /**
     * Hochschlten oder Warningwerfen das man zulangsam ist!
     */
    public void OnGearUp(InputValue value)
    {
        if (!value.isPressed || !_clutchPressed) return;

        int nextGear = _currentGear + 1;

        if (nextGear < _gearSpeedLimits.Length)
        {
            if (_currentSpeedKmH >= _minSpeedPerGear[nextGear])
            {
                _currentGear = nextGear;
                Debug.Log("Hochgeschaltet: Gang " + _currentGear);
            }
            else
            {
                Debug.LogWarning($"Zu langsam für Gang {nextGear}! ({_currentSpeedKmH:0.0} km/h)");
            }
        }
    }

    /**
     * Runterschalten und ausrollen lassen
     */
    public void OnGearDown(InputValue value)
    {
        if (!value.isPressed || !_clutchPressed) return;

        int nextGear = _currentGear - 1;

        if (nextGear >= 0)
        {
            float maxSpeedForNext = _gearSpeedLimits[nextGear];

            // Zu schnell für den neuen Gang. Gangwechsel erst übernehmen,
            // aber Auto rollt ohne zusätzliche Bremskraft
            if (_currentSpeedKmH > maxSpeedForNext)
            {
                Debug.Log(
                    $"Runterschalten zu früh: { _currentSpeedKmH:0.0} km/h > max {maxSpeedForNext} km/h. Auto rollt aus."
                );
            }

            _currentGear = nextGear;
            Debug.Log("Runtergeschaltet: Gang " + _currentGear);
        }
    }
    
    public void OnLook(InputValue value)
    {
        _lookInput = value.Get<Vector2>();
    }

    public void ToggleAutomatic()
    {
        schlatautomatik = !schlatautomatik;
    }
}

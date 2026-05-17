using System.Collections;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

/**
 * Steuert das Ein- und Aussteigen des Spielers in ein Fahrzeug.
 * Reagiert auf Input über das neue Input System (ActionReference) und bewegt den Spieler animiert zur Sitz- oder Ausstiegsposition.
 * @Author: EZ
 */
public class EnteringCar : MonoBehaviour
{
    public Animator carAnimator;
    private Animator playerAnimator;

    private enum PlayerState { NORMAL, ENTERING, DRIVING, EXITING }
    private PlayerState _playerState = PlayerState.NORMAL;

    public Transform seatTransform; // dem Inspector zuweisen
    public Transform exitingTransform; // dem Inspector zuweisen
    [SerializeField] private InputActionReference _FInput;
    private ThirdPersonController _thirdPersonController;
    
    /**
    * Initialisiert benötigte Komponenten wie Animator und ThirdPersonController.
    */
    private void Start()
    {
        playerAnimator = GetComponent<Animator>();
        _thirdPersonController = GetComponent<ThirdPersonController>();
    }
    
    
    private void Update()
    {
        // _FInput.action.IsPressed()
        if (CarTrigger._instance.IsPlayerInside() && _FInput.action.WasPressedThisFrame())
        {
            switch (_playerState)
            {
                case PlayerState.NORMAL:
                    SetPlayerState(PlayerState.ENTERING);
                    ControllerSwitch._controllerSwitch.SwitchControlAfterAnimation();
                    StartCoroutine(EnterCarSequence());
                    break;
                case PlayerState.DRIVING:
                    ControllerSwitch._controllerSwitch.SwitchControlAfterAnimation();
                    SetPlayerState(PlayerState.EXITING);
                    StartCoroutine(ExitCarSequence());
                    break;
            }
        }
    }
    
    /**
     * Startet die Sequenz für das Einsteigen ins Auto inklusive Türanimation, Animation und Positionsverschiebung.
     */
    private IEnumerator EnterCarSequence()
    {
       _thirdPersonController.enabled = false;

        GetComponent<CharacterController>().enabled = false;

        carAnimator.SetBool("Open", true); 
        playerAnimator.SetBool("InCar", true);
        playerAnimator.SetTrigger("EnterCar");
        
        yield return new WaitForSeconds(2f); // Tür-Öffnungsdauer
        
        yield return StartCoroutine(SmoothMoveTo(seatTransform));
        
        yield return new WaitForSeconds(0.8f); // Tür-Öffnungsdauer
        
        carAnimator.SetBool("Open", false);  
        
        _playerState = PlayerState.DRIVING;
    }
    
    /**
     * Startet die Sequenz für das Aussteigen aus dem Auto inklusive Türanimation, Animation und Positionsverschiebung.
     */
    private IEnumerator ExitCarSequence()
    {
        yield return new WaitForSeconds(1f);
        
        carAnimator.SetBool("Open", true); 
        playerAnimator.SetBool("InCar", false);   
        
        yield return new WaitForSeconds(1.5f);
        yield return StartCoroutine(SmoothMoveTo(exitingTransform));
        yield return new WaitForSeconds(1.5f); // Tür schließen oder was danach kommt
        
        carAnimator.SetBool("Open", false);

        GetComponent<CharacterController>().enabled = true;
        _thirdPersonController.enabled = true;
        SetPlayerState(PlayerState.NORMAL);
    }
    
    /**
     * Bewegt den Spieler über eine festgelegte Dauer sanft zu einer Zielposition und -rotation.
     * @param target: Zieltransform, zu dem sich der Spieler bewegen soll.
     */
    private IEnumerator SmoothMoveTo(Transform target)
    {
        float duration = 1.0f;
        float timeElapsed = 0f;
        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;

        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;
            transform.position = Vector3.Lerp(startPos, target.position, t);
            transform.rotation = Quaternion.Slerp(startRot, target.rotation, t);

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = target.position;
        transform.rotation = target.rotation;
    }
    
    /**
     * Setzt den aktuellen Zustand des Spielers.
     */
    private void SetPlayerState(PlayerState newState)
    {
        _playerState = newState;
    }
}   

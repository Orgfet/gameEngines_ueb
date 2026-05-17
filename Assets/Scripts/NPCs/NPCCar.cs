using System.Collections;
using UnityEngine;
using UnityEngine.AI;
/**
 * Verwaltet wie ein NPC-Auto automatisch eine Liste von Wegpunkten im Loop abfahrt.
 * Hält automatisch an, wenn ein Spieler oder Hindernis vor dem Fahrzeug erkannt wird.
 * @Author: EZ
 */
public class NPCCar : MonoBehaviour
{
    [SerializeField] private Transform[] _waypoints; 
    [SerializeField] private float _stopDistance = 1f;
    [SerializeField] private LayerMask _obstucleLayermask;
    [SerializeField] private float _playerDetectionRadius = 1f;
    private NavMeshAgent _agent;
    private int _currentIndex;
    
    /**
     * Initialisiert den NavMeshAgent und setzt das erste Ziel.
     */
    void Start()
    {
        _currentIndex = 0;
        _agent = GetComponent<NavMeshAgent>();
        _agent.autoBraking = false; // flüssiger Übergang
        SetNextDestination();
    }
    
    /**
     * Überprüft jeder Frame, ob Hindernisse erkannt werden und steuert das Fahrverhalten.
     */
    void Update()
    {
        Vector3 checkPosition = transform.position + transform.forward * 1.5f + Vector3.up * 0.5f;
        bool playerInFront = Physics.CheckSphere(checkPosition, _playerDetectionRadius, _obstucleLayermask);
        
        if (playerInFront)
        {
            
            _agent.isStopped = true;
            return;
        }

        _agent.isStopped = false;
        
        if (!_agent.pathPending && _agent.remainingDistance < _stopDistance)
        {
            _currentIndex = (_currentIndex + 1) % _waypoints.Length;
            SetNextDestination();
        }
    }

    /**
     * Gibt dem NavMeshAgent das nächste Ziel vor.
     */
    private void SetNextDestination()
    {
        _agent.SetDestination(_waypoints[_currentIndex].position);
    }
}

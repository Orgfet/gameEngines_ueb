using System;
using UnityEngine;
using UnityEngine.InputSystem;

/**
 * Teleportiert das Auto
 * Author: FT
 */
public class CarTP : MonoBehaviour
{
    public GameObject car;
    public Transform player;
    public float forwardOffset = 3f;

    public void Teleport()
    {
        if (car == null || player == null) return;

        // Teleportiert dasAuto vor dem SPieler
        Vector3 targetPos = player.position + player.forward * forwardOffset;

        // Rotation auf Spieler ausrichten
        Quaternion targetRot = Quaternion.Euler(0, player.eulerAngles.y, 0);

        // Rigidbody zurücksetzen
        if (car.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Auto teleportieren
        car.transform.position = targetPos;
        car.transform.rotation = targetRot;

        Debug.Log("Car teleported to " + targetPos);
    }
}
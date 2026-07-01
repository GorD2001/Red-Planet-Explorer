using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        DroneDestruction drone = other.GetComponentInParent<DroneDestruction>();

        if (drone != null)
        {
            drone.Explode();
        }
    }
}
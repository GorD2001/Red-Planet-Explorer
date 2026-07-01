using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShipCollision : MonoBehaviour
{
    private EnemyShipDestruction enemyShipDestruction;

    private void Awake()
    {
        enemyShipDestruction = GetComponent<EnemyShipDestruction>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        DroneDestruction droneDestruction =
            collision.gameObject.GetComponentInParent<DroneDestruction>();

        if (droneDestruction != null)
        {
            Debug.Log("Дрон столкнулся с вражеским кораблём!");

            enemyShipDestruction.Explode();
            droneDestruction.Explode();
        }
    }
}
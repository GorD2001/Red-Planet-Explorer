using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShipMove : MonoBehaviour
{
    [SerializeField] private Transform[] routePoints;
    [SerializeField] private float moveSpeed = 3f;

    private Rigidbody2D rigidbody2D;
    private int currentPointIndex;

    private void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (routePoints.Length == 0)
            return;

        Transform targetPoint = routePoints[currentPointIndex];

        Vector2 newPosition = Vector2.MoveTowards(
            rigidbody2D.position,
            targetPoint.position,
            moveSpeed * Time.fixedDeltaTime);

        rigidbody2D.MovePosition(newPosition);

        float distance = Vector2.Distance(rigidbody2D.position, targetPoint.position);

        if (distance < 0.1f)
        {
            currentPointIndex++;

            if (currentPointIndex >= routePoints.Length)
                currentPointIndex = 0;
        }
    }
}
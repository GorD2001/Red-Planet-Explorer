using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroneController : MonoBehaviour
{
    [SerializeField] private float horizontalForce = 10f;
    [SerializeField] private float upForce = 30f;
    [SerializeField] private float downForce = 10f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.W))
        {
            rb.AddForce(Vector2.up * upForce, ForceMode2D.Force);

            SoundManager.Instance.StartFlightSound();
        }
        else
        {
            SoundManager.Instance.StopFlightSound();
        }

        if (Input.GetKey(KeyCode.S))
        {
            rb.AddForce(Vector2.down * downForce, ForceMode2D.Force);
        }

        if (Input.GetKey(KeyCode.A))
        {
            rb.AddForce(Vector2.left * horizontalForce, ForceMode2D.Force);
        }

        if (Input.GetKey(KeyCode.D))
        {
            rb.AddForce(Vector2.right * horizontalForce, ForceMode2D.Force);
        }
    }
}
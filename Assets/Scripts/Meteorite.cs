using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Meteorite : MonoBehaviour
{
    [SerializeField] private float speed = 4f;
    [SerializeField] private float destroyY = -6f;

    private void Update()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<LandingPad>() != null)
        {
            Destroy(gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out DroneDestruction droneDestruction))
        {
            Debug.Log("Метеорит попал в дрон!");
            droneDestruction.Explode();
            Destroy(gameObject);
        }
    }
}
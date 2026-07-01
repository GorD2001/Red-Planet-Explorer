using System.Collections;
using UnityEngine;

public class DroneDestruction : MonoBehaviour
{
    [SerializeField] private float explosionForce = 10f;
    [SerializeField] private float torqueForce = 8f;
    [SerializeField] private float gameOverDelay = 4f;

    private bool isDestroyed;

    public void Explode()
    {
        SoundManager.Instance.PlayDroneExplosion();
        SoundManager.Instance.StopFlightSound();
        if (isDestroyed)
            return;

        isDestroyed = true;

        DroneController controller = GetComponent<DroneController>();

        if (controller != null)
            controller.enabled = false;

        Rigidbody2D mainRb = GetComponent<Rigidbody2D>();

        if (mainRb != null)
            mainRb.simulated = false;

        Collider2D mainCollider = GetComponent<Collider2D>();

        if (mainCollider != null)
            mainCollider.enabled = false;

        foreach (Transform part in GetComponentsInChildren<Transform>())
        {
            if (part == transform)
                continue;

            part.SetParent(null);

            Rigidbody2D partRb = part.GetComponent<Rigidbody2D>();

            if (partRb == null)
                partRb = part.gameObject.AddComponent<Rigidbody2D>();

            partRb.gravityScale = 1f;

            Collider2D partCollider = part.GetComponent<Collider2D>();

            if (partCollider == null)
                partCollider = part.gameObject.AddComponent<BoxCollider2D>();

            Vector2 direction = ((Vector2)part.position - (Vector2)transform.position).normalized;

            if (direction == Vector2.zero)
                direction = Random.insideUnitCircle.normalized;

            partRb.AddForce(direction * explosionForce, ForceMode2D.Impulse);
            partRb.AddTorque(Random.Range(-torqueForce, torqueForce), ForceMode2D.Impulse);
        }

        Debug.Log("Дрон разлетелся на части!");

        StartCoroutine(ShowGameOverAfterDelay());
    }

    private IEnumerator ShowGameOverAfterDelay()
    {
        yield return new WaitForSeconds(gameOverDelay);

        FindObjectOfType<GameOverUI>().ShowDroneBroken();
    }
}
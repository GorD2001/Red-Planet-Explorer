using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnergyCrystal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out DroneCargo cargo))
        {
            if (cargo.TryAddCrystal())
            {
                Debug.Log("Кристалл собран");
                SoundManager.Instance.PlayCrystalPickup();
                Destroy(gameObject);
            }
        }
    }
}
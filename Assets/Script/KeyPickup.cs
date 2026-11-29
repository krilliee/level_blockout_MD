using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public KeyManager keyManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (keyManager != null)
            {
                keyManager.CollectKey();
                Destroy(gameObject);
            }
            else
            {
                Debug.LogError("KeyManager is missing!");
            }
        }
    }
}
using UnityEngine;

public class CastleDoor : MonoBehaviour
{
    private void Update()
    {
        if (KeyManager.Instance != null &&
            KeyManager.Instance.collectedKeys >=
            KeyManager.Instance.totalKeys)
        {
            gameObject.SetActive(false);
        }
    }
}
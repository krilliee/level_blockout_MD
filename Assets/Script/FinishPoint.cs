using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    public GameObject winText;
    public GameObject objectiveText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (KeyManager.Instance != null &&
                KeyManager.Instance.collectedKeys >=
                KeyManager.Instance.totalKeys)
            {
                winText.SetActive(true);
                objectiveText.SetActive(false);
            }
        }
    }
}
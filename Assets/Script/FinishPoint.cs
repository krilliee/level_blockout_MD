using UnityEngine;

public class FinishPoint : MonoBehaviour
{
    public GameObject winText;
    public GameObject objectiveText;
    public MonoBehaviour playerController;

    private void Start()
    {
        Time.timeScale = 1f;
    }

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

                if (playerController != null)
                {
                    playerController.enabled = false;
                }

                Time.timeScale = 0f;

                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }
}
using UnityEngine;
using TMPro;

public class KeyManager : MonoBehaviour
{
    public static KeyManager Instance;

    public int collectedKeys = 0;
    public int totalKeys = 3;

    public TMP_Text keysText;
    public TMP_Text objectiveText;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateKeysText();
    }

    public void CollectKey()
    {
        collectedKeys++;
        UpdateKeysText();
    }

    private void UpdateKeysText()
    {
        if (keysText != null)
        {
            keysText.text = "Keys: " + collectedKeys + "/" + totalKeys;
        }

        if (objectiveText != null)
        {
            if (collectedKeys >= totalKeys)
            {
                objectiveText.text = "All keys collected! Go to the castle!";
            }
            else
            {
                objectiveText.text = "Find all 3 keys to unlock the castle!";
            }
        }
    }
}
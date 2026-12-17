using UnityEngine;
using TMPro;

public class KeyInventory : MonoBehaviour
{
    public int count = 0;
    public TMP_Text countText;

    void Start()
    {
        UpdateText();
    }

    public void AddKey()
    {
        count++;
        UpdateText();
    }

    public bool UseKeys(int amount)
    {
        if (amount <= 0 || count < amount)
            return false;

        count -= amount;
        UpdateText();
        return true;
    }

    void UpdateText()
    {
        if (countText != null)
            countText.text = "열쇠 " + count;
    }
}

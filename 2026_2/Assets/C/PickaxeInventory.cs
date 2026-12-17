using UnityEngine;
using TMPro;

public class PickaxeInventory : MonoBehaviour
{
    public int count = 0;
    public TMP_Text countText;

    void Start()
    {
        UpdateText();
    }

    public void AddPickaxe()
    {
        count++;
        UpdateText();
    }

    public bool UsePickaxe()
    {
        if (count <= 0)
            return false;

        count--;
        UpdateText();
        return true;
    }

    void UpdateText()
    {
        if (countText != null)
            countText.text = "곡괭이 " + count;
    }
}

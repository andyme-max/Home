using UnityEngine;
using TMPro;

public class Inventory : MonoBehaviour
{
    public int keys = 0;
    public TMP_Text keyText;

    public void AddKey()
    {
        keys += 1;
        keyText.text = "곡괭이 " + keys;
    }

    public void UseKey()
    {
        if (keys > 0)
        {
            keys -= 1;
            keyText.text = "곡괭이 " + keys;
        }
    }
}
using UnityEngine;

public class Item : MonoBehaviour
{
    public enum ItemType
    {
        Pickaxe,
        Key
    }

    public ItemType itemType;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        bool collected = false;

        switch (itemType)
        {
            case ItemType.Pickaxe:
                if (other.TryGetComponent<PickaxeInventory>(out var pickaxe))
                {
                    pickaxe.AddPickaxe();
                    collected = true;
                }
                break;

            case ItemType.Key:
                if (other.TryGetComponent<KeyInventory>(out var key))
                {
                    key.AddKey();
                    collected = true;
                }
                break;
        }

        if (collected)
            Destroy(gameObject);
        else
            Debug.LogWarning("플레이어에게 해당 인벤토리가 없습니다.");
    }
}

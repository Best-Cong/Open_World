using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private PlayerRoot playerRoot;
    public void AddItem(string itemId, bool isStackable, int amount = 1)
    {
        if (playerRoot.listItems == null || string.IsNullOrEmpty(itemId)) return;

        if (isStackable)
        {
            ItemEntry existing = playerRoot.listItems.itemDatas.Find(x => x.itemId == itemId);
            if (existing != null)
            {
                existing.amount += amount;
            }
            playerRoot.listItems.itemDatas.Add(new ItemEntry
            {
                itemId = itemId,
                amount = amount,
            });
        }
        else
        {
            for (int i = 0; i < amount; i++)
            {
                playerRoot.listItems.itemDatas.Add(new ItemEntry
                {
                    itemId = itemId,
                    amount = 1,
                });
            }
        }
    }
}
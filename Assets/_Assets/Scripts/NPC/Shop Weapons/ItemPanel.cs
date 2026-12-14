using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemPanel : MonoBehaviour
{
    public PlayerRoot playerRoot;
    [SerializeField] private NPCShopUI npcShopp;
    public ItemData itemData;
    public Image icon;
    public Text title;
    public InputField amountInputField;
    public int amount = 1;
    private void OnEnable()
    {
        this.amount = 1;
        this.amountInputField.text = "" + this.amount;
    }
    public void BuyItem()
    {
        this.playerRoot.playerInventory.AddItem(itemData, amount);
    }
    public void TruAmount()
    {
        if (this.amount <= 1) return;
        this.amount -= 1;
        this.amountInputField.text = "" + this.amount;
    }
    public void CongAmount()
    {
        this.amount += 1;
        this.amountInputField.text = "" + this.amount;
    }
}

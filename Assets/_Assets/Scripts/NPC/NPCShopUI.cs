using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCShopUI : UIShopBase
{
    public List<ItemData> data = new List<ItemData>();
    [SerializeField] private Transform listPanel;
    public ItemPanel itemPanelPrefab;
    [SerializeField] private List<ItemPanel> itemPanels = new List<ItemPanel>();
    private void Start()
    {
        this.itemPanelPrefab.gameObject.SetActive(false);
    }
    private void OnEnable()
    {
        for (int i = 0; i < data.Count; i++)
        {
            ItemPanel itemPanel = Instantiate(itemPanelPrefab);
            itemPanel.transform.SetParent(this.listPanel);
            itemPanel.gameObject.SetActive(true);
            this.itemPanels.Add(itemPanel);

            itemPanel.itemData = this.data[i];
            itemPanel.icon.sprite = this.data[i].icon;

            itemPanel.title.text = Title(this.data[i]);
        }
    }
    private void OnDisable()
    {
        if (itemPanels != null)
        {
            for (int i = 0; i < this.itemPanels.Count; i++)
            {
                Destroy(this.itemPanels[i].gameObject);
            }
            this.itemPanels.Clear();
        }
    }
    private string Title(ItemData itemData)
    {
        string damage = "";
        string magicDamage = "";
        string armorPiercing = "";
        string magicPenetration = "";

        if (itemData.damage > 0)
            damage = ($"Sát thương: {itemData.damage}");
        if (itemData.magicDamage > 0)
            magicDamage = ($"Sát thương phép: {itemData.magicDamage}");
        if (itemData.armorPiercing > 0)
            armorPiercing = ($"Xuyên giáp: {itemData.armorPiercing}");
        if (itemData.magicPenetration > 0)
            magicPenetration = ($"Xuyên giáp phép: {itemData.magicPenetration}"); ;

        string title = itemData.name + "\n" +
            damage + armorPiercing + "\n" + 
            magicDamage + magicPenetration;

        return title;
    }
    public override void OpenPanel()
    {
        base.OpenPanel();
    }
}

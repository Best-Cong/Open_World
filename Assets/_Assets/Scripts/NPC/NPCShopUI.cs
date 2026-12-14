using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCShopUI : UIShopBase
{
    public List<ItemData> data = new List<ItemData>();
    [SerializeField] private Transform listPanel;
    public ItemPanel itemPanelPrefab;
    [SerializeField] private List<ItemPanel> itemPanels = new List<ItemPanel>();
    public void Start()
    {
        this.itemPanelPrefab.gameObject.SetActive(false);
        if (itemPanels != null)
        {
            for (int i = 0; i < this.itemPanels.Count; i++)
            {
                Destroy(this.itemPanels[i]);
            }
            this.itemPanels.Clear();
        }
        for (int i = 0; i < data.Count; i++)
        {
            ItemPanel itemPanel = Instantiate(itemPanelPrefab);
            itemPanel.transform.SetParent(this.listPanel);
            itemPanel.gameObject.SetActive(true);
            this.itemPanels.Add(itemPanel);

            itemPanel.itemData = this.data[i];
            itemPanel.icon.sprite = this.data[i].icon;
            itemPanel.title.text = this.data[i].name + "\b" +
                "Sát thương: " + this.data[i].damage;
        }
    }
    public override void OpenPanel()
    {
        base.OpenPanel();
    }
}

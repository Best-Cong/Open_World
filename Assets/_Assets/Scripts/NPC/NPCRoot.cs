using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCRoot : GetInputF
{
    public NPCShopUI npcShopUI;
    public override void OnClicked()
    {
        base.OnClicked();
        this.playerRoot.playerUI.OpendPanel(this.uiShop.gameObject);
        this.uiShop.OpenPanel();
        this.npcShopUI.itemPanelPrefab.playerRoot = this.playerRoot;
    }
}

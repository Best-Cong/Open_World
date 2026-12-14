using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetInputF : MonoBehaviour
{
    public PlayerRoot playerRoot;
    public UIShopBase uiShop;

    public bool isPress;
    public float timer;
    public float timeCooldown;

    public virtual void OnClicked()
    {
        
    }
}
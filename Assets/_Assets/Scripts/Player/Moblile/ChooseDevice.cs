using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChooseDevice : MonoBehaviour
{
    public PlayerUIManager playerUIManager;
    public void Start()
    {
        playerUIManager.playerRoot.playerSetting.LoadSettings();
    }
    public void OnMobile()
    {
        playerUIManager.playerRoot.playerUI.OnClickDevice(ControlDevice.Mobile, playerUIManager.playerRoot.playerUIManager.mobileButton);
        playerUIManager.playerRoot.playerSetting.SaveSetting();
        Destroy(gameObject);
    }
    public void OnComputer()
    {
        playerUIManager.playerRoot.playerUI.OnClickDevice(ControlDevice.Computer, playerUIManager.playerRoot.playerUIManager.computerButton);
        playerUIManager.playerRoot.playerSetting.SaveSetting();
        Destroy(gameObject);
    }
}

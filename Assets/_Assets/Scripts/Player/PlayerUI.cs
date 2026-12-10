using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    private PlayerRoot playerRoot;
    private Button _oldButton;
    private GameObject _oldPanel;
    private void Awake()
    {
        playerRoot = GetComponent<PlayerRoot>();
    }
    public void Setup()
    {
        for (int i = 0; i < playerRoot.playerUIManager.onInventoryPanel.Length; i++)
        {
            playerRoot.playerUIManager.onInventoryPanel[i].onClick.RemoveAllListeners();
            playerRoot.playerUIManager.onInventoryPanel[i].onClick.AddListener(() => OpendPanel(playerRoot.playerUIManager.inventoryPanel));
        }

        for (int i = 0; i < playerRoot.playerUIManager.onSettingPanel.Length; i++)
        {
            playerRoot.playerUIManager.onSettingPanel[i].onClick.RemoveAllListeners();
            playerRoot.playerUIManager.onSettingPanel[i].onClick.AddListener(() => OpendPanel(playerRoot.playerUIManager.settingPanel));
        }

        playerRoot.playerUIManager.computerButton.onClick.RemoveAllListeners();
        playerRoot.playerUIManager.computerButton.onClick.AddListener(() => OnClickDevice(ControlDevice.Computer, playerRoot.playerUIManager.computerButton));

        playerRoot.playerUIManager.mobileButton.onClick.RemoveAllListeners();
        playerRoot.playerUIManager.mobileButton.onClick.AddListener(() => OnClickDevice(ControlDevice.Mobile, playerRoot.playerUIManager.mobileButton));
    }

    public void OpendPanel(GameObject panelOpen)
    {
        if (panelOpen.activeSelf)
        {
            panelOpen.SetActive(false);
            if (panelOpen == playerRoot.playerUIManager.settingPanel) playerRoot.playerSetting.SaveSetting();
        }
        else
        {
            if (_oldPanel) _oldPanel.SetActive(false);
            panelOpen.SetActive(true);
        }

        _oldPanel = panelOpen;
    }
    public void OnClickDevice(ControlDevice controlDevice, Button buttonClick)
    {
        if (_oldButton != null) _oldButton.image.color = Color.white;
        buttonClick.image.color = Color.gray;
        playerRoot.settingConfig.controlDevice = controlDevice;
        _oldButton = buttonClick;
        if(controlDevice == ControlDevice.Mobile)
            playerRoot.playerUIManager.mobilePanel.SetActive(true);
        else
            playerRoot.playerUIManager.mobilePanel.SetActive(false);
    }
}

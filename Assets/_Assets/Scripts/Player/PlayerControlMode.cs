using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;

public class PlayerControlMode : NetworkBehaviour
{
    private PlayerRoot playerRoot;
    private void Awake()
    {
        playerRoot = GetComponent<PlayerRoot>();
    }
    private void Update()
    {
        if (!IsOwner) return;
        if (playerRoot.settingConfig.controlDevice == ControlDevice.Computer)
        {
            playerRoot.playerMove.moveVer = Input.GetAxis("Vertical");
            playerRoot.playerMove.moveHor = Input.GetAxis("Horizontal");

            playerRoot.playerCamera.axisX = Input.GetAxis("Mouse X");
            playerRoot.playerCamera.axisY = Input.GetAxis("Mouse Y");

            if (Input.GetKeyDown(KeyCode.Escape)) playerRoot.playerUI.OpendPanel(playerRoot.playerUIManager.settingPanel);
            if (Input.GetKeyDown(KeyCode.Tab)) playerRoot.playerUI.OpendPanel(playerRoot.playerUIManager.inventoryPanel);

            if (Input.GetKeyDown(KeyCode.F)) playerRoot.inputF.OnClick(true);
            if (Input.GetKeyUp(KeyCode.F)) playerRoot.inputF.OnClick(false);

            //Combat
            if (Input.GetKeyDown(KeyCode.Alpha1)) this.playerRoot.playerCombat.Choose(1);
            if (Input.GetKeyDown(KeyCode.Alpha2)) this.playerRoot.playerCombat.Choose(2);
            if (Input.GetKeyDown(KeyCode.Alpha3)) this.playerRoot.playerCombat.Choose(3);
            if (Input.GetKeyDown(KeyCode.Alpha4)) this.playerRoot.playerCombat.Choose(4);
        }
        else if (playerRoot.settingConfig.controlDevice == ControlDevice.GameController)
        {

        }
        else
        {
            if (playerRoot != null && playerRoot.playerUIManager != null)
            {

                playerRoot.playerMove.moveVer = playerRoot.playerUIManager.floatingJoystick.Vertical;
                playerRoot.playerMove.moveHor = playerRoot.playerUIManager.floatingJoystick.Horizontal;

                playerRoot.playerCamera.axisX = playerRoot.playerUIManager.fixedTouchField.TouchDist.x;
                playerRoot.playerCamera.axisY = playerRoot.playerUIManager.fixedTouchField.TouchDist.y;
            }
        }
        if (Input.GetKeyDown(KeyCode.F12))
        {
            if (playerRoot.playerServer.uiServer == null && !IsServerInitialized) return;
            if (playerRoot.playerServer.uiServer.gameObject.activeSelf) playerRoot.playerServer.uiServer.gameObject.SetActive(false);
            else playerRoot.playerServer.uiServer.gameObject.SetActive(true);
        }
    }
}

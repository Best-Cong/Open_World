using PlayFab;
using PlayFab.ClientModels;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using FishNet.Object;
using System;
using FishNet.Object.Synchronizing;

public class PlayerRoot : InformationBase
{
    public SettingConfig settingConfig;
    public PlayerUI playerUI;
    public PlayerUIManager playerUIManager;
    public PlayerMove playerMove;
    public PlayerCamera playerCamera;
    public PlayerSetting playerSetting;
    public PlayerSpawned playerSpawned;
}

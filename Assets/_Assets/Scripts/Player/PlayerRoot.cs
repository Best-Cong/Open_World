using FishNet.Object;
using FishNet.Object.Synchronizing;
using PlayFab;
using PlayFab.ClientModels;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.UI;

public class PlayerRoot : NetworkBehaviour
{
    public readonly SyncVar<float> healthCurrent = new SyncVar<float>();
    public readonly SyncVar<float> healthMax = new SyncVar<float>();

    public readonly SyncVar<float> damage = new SyncVar<float>();
    public readonly SyncVar<float> magicDamage = new SyncVar<float>();

    public readonly SyncVar<float> Armor = new SyncVar<float>();
    public readonly SyncVar<float> magicArmor = new SyncVar<float>();

    public readonly SyncVar<int> level = new SyncVar<int>();

    [Header("Inventory")]
    public InventorySaveData inventorySaveData;

    [Header("Input F")]
    public GetInputF getInputF;

    [Header("UI")]
    public Image healthBar;
    public Text levelText;
    public Image expBar;

    public override void OnStartServer()
    {
        base.OnStartServer();
    }
    public override void OnStartClient()
    {
        base.OnStartClient();
        healthCurrent.OnChange += HealthCurrentUpdate;
        level.OnChange += LevelUpdate;
    }
    public override void OnStopClient()
    {
        base.OnStopClient();
        healthCurrent.OnChange -= HealthCurrentUpdate;
    }
    public void TakeDamage(DamageData damageData)
    {
        if (damageData.ignoreArmor)
        {
            healthCurrent.Value = Math.Max(0, healthCurrent.Value -= (damageData.damage + damageData.magicDamage));
            return;
        }
        float damage = (damageData.damage = Math.Max(0, (damageData.damage - Armor.Value) + damageData.armorPiercing) +
            (damageData.magicDamage = Math.Max(0, (damageData.magicDamage - magicArmor.Value) + damageData.magicPenetration)));
        if (damage > 0)
            healthCurrent.Value = Math.Max(0, healthCurrent.Value -= damage);
    }
    private void HealthCurrentUpdate(float value, float next, bool isServer){ if (this.healthBar != null) this.healthBar.fillAmount = next / value; }
    private void LevelUpdate(int value, int next, bool isServer) { if (levelText != null) this.levelText.text = next.ToString(); }

    public SettingConfig settingConfig;
    public PlayerUI playerUI;
    public PlayerUIManager playerUIManager;
    public PlayerMove playerMove;
    public PlayerCamera playerCamera;
    public PlayerSetting playerSetting;
    public PlayerSpawned playerSpawned;
    public PlayerServer playerServer;
    public PlayerCombat playerCombat;
    public InputF inputF;
    public PlayerInventory playerInventory;
}

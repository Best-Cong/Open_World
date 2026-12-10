using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using UnityEngine;

public class PlayerSetting : MonoBehaviour
{
    private PlayerRoot playerRoot;
    [SerializeField] private ChooseDevice chooseDevice;
    private string FilePath => Path.Combine(Application.persistentDataPath, "settings.json");
    private void Awake()
    {
        playerRoot = GetComponent<PlayerRoot>();
    }
    public void SaveSetting()
    {
        try
        {
            string json = JsonUtility.ToJson(playerRoot.settingConfig, true);
            File.WriteAllText(FilePath, json);
            Debug.Log("Save");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Lỗi lưu file cài đặt JSON: {ex.Message}");
        }
    }
    public void LoadSettings()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                playerRoot.settingConfig = new SettingConfig();
                SaveSetting(); // Tạo file mặc định lần đầu
                return;
            }
            string json = File.ReadAllText(FilePath);
            if (!string.IsNullOrWhiteSpace(json))
            {
                SettingConfig loaded = JsonUtility.FromJson<SettingConfig>(json);
                if (loaded != null)
                {
                    playerRoot.settingConfig = loaded;
                    LoadData();
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Lỗi đọc file cài đặt JSON: {ex.Message}");
            playerRoot.settingConfig = new SettingConfig();
        }
    }
    private void LoadData()
    {
        Destroy(this.playerRoot.playerUIManager.chooseDevicePanel);

        if (playerRoot.settingConfig.controlDevice == ControlDevice.Computer)
            playerRoot.playerUI.OnClickDevice(playerRoot.settingConfig.controlDevice, playerRoot.playerUIManager.computerButton);
        else if(playerRoot.settingConfig.controlDevice == ControlDevice.GameController)
            playerRoot.playerUI.OnClickDevice(playerRoot.settingConfig.controlDevice, playerRoot.playerUIManager.computerButton);
        else
            playerRoot.playerUI.OnClickDevice(playerRoot.settingConfig.controlDevice, playerRoot.playerUIManager.mobileButton);
    }
}
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PlayerInventory : MonoBehaviour
{
    private PlayerRoot playerRoot;
    private string FilePath => Path.Combine(Application.persistentDataPath, "Inventory");
    private void Awake()
    {
        this.playerRoot = GetComponent<PlayerRoot>();
    }
    public void AddItem(ItemData itemData, int amount = 1)
    {
        if (playerRoot.listItems == null || string.IsNullOrEmpty(itemData.itemId)) return;

        if (itemData.isStackable)
        {
            ItemEntry existing = playerRoot.listItems.itemDatas.Find(x => x.itemId == itemData.itemId);
            if (existing != null)
            {
                existing.amount += amount;
            }
            playerRoot.listItems.itemDatas.Add(new ItemEntry
            {
                itemId = itemData.itemId,
                amount = amount,
            });
        }
        else
        {
            for (int i = 0; i < amount; i++)
            {
                playerRoot.listItems.itemDatas.Add(new ItemEntry
                {
                    itemId = itemData.itemId,
                    amount = 1,
                });
            }
        }
    }
    public void _Save()
    {
        try
        {
            string json = JsonUtility.ToJson(playerRoot.listItems, true);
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
            string json = File.ReadAllText(FilePath);
            if (!string.IsNullOrWhiteSpace(json))
            {
                ListItems loaded = JsonUtility.FromJson<ListItems>(json);
                if (loaded != null)
                {
                    playerRoot.listItems = loaded;
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Lỗi đọc file cài đặt JSON: {ex.Message}");
            playerRoot.settingConfig = new SettingConfig();
        }
    }
    [CustomEditor(typeof(PlayerInventory))]
    public class SaveInventory : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            PlayerInventory playerInventory = (PlayerInventory)target;

            EditorGUILayout.Space(8);
            if (GUILayout.Button("Save"))
            {
                if (!Application.isPlaying)
                {
                    Debug.LogWarning("Chỉ bấm test khi đang ở chế độ Play!");
                    return;
                }
                playerInventory._Save();
            }
            if (GUILayout.Button("Load"))
            {
                if (!Application.isPlaying)
                {
                    Debug.LogWarning("Chỉ bấm test khi đang ở chế độ Play!");
                    return;
                }
                playerInventory.LoadSettings();
            }
        }
    }
}
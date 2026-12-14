using PlayFab;
using PlayFab.ClientModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private PlayerRoot playerRoot;
    private void Awake()
    {
        this.playerRoot = GetComponent<PlayerRoot>();
    }
    public void AddItem(ItemData itemData, int amount = 1)
    {
        if (playerRoot.inventorySaveData == null || string.IsNullOrEmpty(itemData.itemId)) return;

        if (itemData.isStackable)
        {
            
        }
        else
        {
            
        }
    }
    public void Save()
    {
        string json = JsonUtility.ToJson(playerRoot.inventorySaveData, true);
        var request = new UpdateUserDataRequest
        {
            Data = new Dictionary<string, string>
            {
                { "INVENTORY_KEY",json }
            }
        };
        PlayFabClientAPI.UpdateUserData(request,
            result => Debug.Log("[Inventory] Đã lưu túi đồ lên PlayFab!"),
            error => Debug.LogError($"[Inventory] Lỗi lưu đồ: {error.GenerateErrorReport()}")
        );
    }
    public void Load(Action onLoaded = null)
    {
        var request = new GetUserDataRequest
        {
            Keys = new List<string> { "INVENTORY_KEY" }
        };

        PlayFabClientAPI.GetUserData(request,
            result =>
            {
                if (result.Data != null && result.Data.TryGetValue("INVENTORY_KEY", out var record) && !string.IsNullOrEmpty(record.Value))
                {
                    playerRoot.inventorySaveData = JsonUtility.FromJson<InventorySaveData>(record.Value) ?? new InventorySaveData();
                    Debug.Log($"[Inventory] Đã tải {playerRoot.inventorySaveData.items} loại vật phẩm.");
                }
                else
                {
                    playerRoot.inventorySaveData = new InventorySaveData();
                    Debug.Log("[Inventory] Tài khoản mới, khởi tạo túi đồ trống.");
                }

                onLoaded?.Invoke();
            },
            error => Debug.LogError($"[Inventory] Lỗi tải đồ: {error.GenerateErrorReport()}")
        );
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
                playerInventory.Save();
            }
            if (GUILayout.Button("Load"))
            {
                if (!Application.isPlaying)
                {
                    Debug.LogWarning("Chỉ bấm test khi đang ở chế độ Play!");
                    return;
                }
                playerInventory.Load();
            }
        }
    }
}
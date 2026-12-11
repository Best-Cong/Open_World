using FishNet.Object;
using PlayFab;
using PlayFab.ClientModels;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using FishNet.Object.Synchronizing;

public class PlayerSpawned : NetworkBehaviour
{
    private PlayerRoot playerRoot;
    [SerializeField] private PlayerUIManager playerUIManager;
    public UIServer uiServer, uiServerPrefab;

    public override void OnStartServer()
    {
        base.OnStartServer();
    }
    public override void OnStartClient()
    {
        playerRoot = GetComponent<PlayerRoot>();
        base.OnStartClient();
        if (!IsOwner) return;
        LoadCustomPlayer();
        LoadTitleDisplayName();
        LoadUI();
    }
    private void LoadUI()
    {
        playerUIManager = Instantiate(this.playerUIManager);
        this.playerRoot.playerUIManager = playerUIManager;
        playerUIManager.playerRoot = this.playerRoot;
        playerRoot.playerUI.Setup();
        if (IsServerInitialized) uiServer = Instantiate(this.uiServerPrefab);
    }
    public void LoadCustomPlayer(Action onLoaded = null)
    {
        var request = new GetUserDataRequest
        {
            Keys = new List<string> { "CustomPlayer" }
        };

        PlayFabClientAPI.GetUserData(request,
            result =>
            {
                if (result.Data != null && result.Data.TryGetValue("CustomPlayer", out var record) && !string.IsNullOrEmpty(record.Value))
                {
                    ListCustomPlayer listCustomPlayer = JsonUtility.FromJson<ListCustomPlayer>(record.Value) ?? new ListCustomPlayer();
                    transform.localScale = new Vector3(
                        listCustomPlayer.customPlayers[0].width / 50,
                        listCustomPlayer.customPlayers[0].height / 200,
                        listCustomPlayer.customPlayers[0].width / 50);
                }
                onLoaded?.Invoke();
            },
            error => Debug.LogError($"[Inventory] Lỗi tải đồ: {error.GenerateErrorReport()}")
        );
    }
    private void LoadTitleDisplayName()
    {
        PlayFabClientAPI.GetAccountInfo(new GetAccountInfoRequest(),
            result =>
            {
                string titleDisplayName = result.AccountInfo?.TitleInfo?.DisplayName;

                if (string.IsNullOrEmpty(titleDisplayName))
                {
                    titleDisplayName = "Chưa đặt tên";
                }

                ApplyName(titleDisplayName);

                Debug.Log($"[Player] Title Display Name: {titleDisplayName}");
            },
            error => Debug.LogError($"[Player] Lỗi lấy Display Name: {error.GenerateErrorReport()}")
        );
    }
    [ServerRpc]
    private void ApplyName(string name)
    {
        gameObject.name = name;
    }
}

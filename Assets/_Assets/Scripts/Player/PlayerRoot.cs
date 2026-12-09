using PlayFab;
using PlayFab.ClientModels;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using FishNet.Object;
using System;

public class PlayerRoot : NetworkBehaviour
{
    public string NamePlayer;
    public float heightPlayer;
    public float widthPlayer;
    public string sexPlayer;

    [SerializeField] private ListCustomPlayer listCustomPlayer = new ListCustomPlayer();
    public override void OnStartClient()
    {
        base.OnStartClient();
        LoadTitleDisplayName();
        LoadInventory();
    }
    public void LoadInventory(Action onLoaded = null)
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
                    listCustomPlayer = JsonUtility.FromJson<ListCustomPlayer>(record.Value) ?? new ListCustomPlayer();
                    heightPlayer = listCustomPlayer.customPlayers[0].height;
                    widthPlayer = listCustomPlayer.customPlayers[0].width;
                    sexPlayer = listCustomPlayer.customPlayers[0].sex;

                    float height = heightPlayer / 200f;
                    float width = widthPlayer / 50;
                    transform.localScale = new Vector3(width, height, width);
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

                NamePlayer = titleDisplayName;
                gameObject.name = NamePlayer;

                Debug.Log($"[Player] Title Display Name: {titleDisplayName}");
            },
            error => Debug.LogError($"[Player] Lỗi lấy Display Name: {error.GenerateErrorReport()}")
        );
    }
}

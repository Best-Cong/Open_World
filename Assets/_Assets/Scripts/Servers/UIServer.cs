using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIServer : MonoBehaviour
{
    public PlayerPanel playerPrefabPanel;
    public Transform ListPlayerPanel;
    public List<PlayerRoot> playerRoots = new List<PlayerRoot>();
    public List<Transform> playerPanel = new List<Transform>();
    private void Start()
    {
        this.playerPrefabPanel.gameObject.SetActive(false);
    }
    public void ReloadListPlayer()
    {
        for (int i = 0; i < playerPanel.Count; i++)
        {
            if (playerPanel[i] != null)
            {
                Destroy(playerPanel[i].gameObject);
            }
        }
        playerPanel.Clear();
        playerRoots.Clear();
        PlayerRoot[] foundPlayers = FindObjectsByType<PlayerRoot>(FindObjectsSortMode.None);

        for (int i = 0; i < foundPlayers.Length; i++)
        {
            if (foundPlayers[i] == null) continue;
            playerRoots.Add(foundPlayers[i]);
            PlayerPanel playerPanel = Instantiate(this.playerPrefabPanel);
            playerPanel.transform.SetParent(this.ListPlayerPanel);
            playerPanel.gameObject.SetActive(true);
            playerPanel.playerRoot = foundPlayers[i];
            this.playerPanel.Add(playerPanel.transform);
        }
    }
}

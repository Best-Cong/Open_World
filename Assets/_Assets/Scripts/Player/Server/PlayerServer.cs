using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;

public class PlayerServer : NetworkBehaviour
{
    public GameObject uiServer, uiServerPrefab;
    public NetworkObject spawnerManagement;
    public void SetupServer()
    {
        uiServer = Instantiate(this.uiServerPrefab);
        uiServer.gameObject.SetActive(false);

        NetworkObject spawnerManagement = Instantiate(this.spawnerManagement, Vector3.zero, Quaternion.identity);
        Spawn(spawnerManagement);
    }
}

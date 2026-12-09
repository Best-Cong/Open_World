using FishNet;
using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ConnectionHandler : MonoBehaviour
{
    public void ServerStart()
    {
        InstanceFinder.ServerManager.StartConnection();
        InstanceFinder.ClientManager.StartConnection();
    }
    public void ClientStart()
    {
        InstanceFinder.ClientManager.StartConnection();
    }
}

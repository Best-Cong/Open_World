using FishNet;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;

public class ChooseModeCanvas : NetworkBehaviour
{
    public Transform canvas;
    public ConnectionHandler connectionHandler;
    public void _ServerStart()
    {
        connectionHandler.ServerStart();
    }
    public void _ClientStart()
    {
        connectionHandler.ClientStart();
    }
}

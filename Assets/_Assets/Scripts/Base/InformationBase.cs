using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet;
using FishNet.Object;
using FishNet.Object.Synchronizing;

public class InformationBase : NetworkBehaviour
{
    public readonly SyncVar<float> MaxHP = new SyncVar<float>();
    public readonly SyncVar<float> CurrentHP = new SyncVar<float>();

    public int number;

    public override void OnStartServer()
    {
        base.OnStartServer();
    }
    public override void OnStartClient()
    {
        base.OnStartClient();
        this.MaxHP.OnChange += OnChangeMaxHP;
        this.CurrentHP.OnChange += OnChangeCurrentHP;
    }
    public override void OnStopClient()
    {
        base.OnStopClient();
        this.MaxHP.OnChange -= OnChangeMaxHP;
        this.CurrentHP.OnChange -= OnChangeCurrentHP;
    }
    private void OnChangeMaxHP(float back, float next, bool isServer)
    {

    }
    private void OnChangeCurrentHP(float back, float next, bool isServer)
    {

    }
}

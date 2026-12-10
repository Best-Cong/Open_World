using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;

public class PlayerMove : NetworkBehaviour
{
    private PlayerRoot playerRoot;
    public float moveVer, moveHor;
    private void Awake()
    {
        playerRoot = GetComponent<PlayerRoot>();
    }
    private void Update()
    {
        if (!IsOwner) return;
        Vector3 input = playerRoot.playerCamera.camera1.forward * moveVer +
            playerRoot.playerCamera.camera1.right * moveHor;
        transform.Translate(input.normalized * 10f * Time.deltaTime);
    }
}

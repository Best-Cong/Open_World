using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public class InputF : NetworkBehaviour
{
    [SerializeField] private Transform fCanvas;
    [SerializeField] private Image fButtonImage;
    private bool isFCanvas = false;
    private float distanceScan = 3f;
    private PlayerRoot playerRoot;
    private LayerMask _NPCLayer;
    private float timeScan = 0.25f, timeScanNext;

    private void Awake()
    {
        this.playerRoot = GetComponent<PlayerRoot>();
        this._NPCLayer = LayerMask.GetMask("NPC");
    }
    private void Update()
    {
        if (!IsOwner) return;
        if (this.playerRoot.getInputF != null)
        {
            fCanvas.LookAt(playerRoot.playerCamera.cameraMain);
            if (this.playerRoot.getInputF.isPress)
            {
                if (this.playerRoot.getInputF.timer <= this.playerRoot.getInputF.timeCooldown)
                {
                    this.playerRoot.getInputF.timer += Time.deltaTime;
                    this.fButtonImage.fillAmount = this.playerRoot.getInputF.timer / this.playerRoot.getInputF.timeCooldown;
                }
                else
                {
                    if (this.playerRoot.getInputF.isPress)
                    {
                        this.playerRoot.getInputF.isPress = false;
                        this.playerRoot.getInputF.OnClicked();
                    }
                }
            }
        }
        if (Time.time > timeScanNext)
        {
            timeScanNext = Time.time + timeScan;
            Scan();
        }
    }
    public void OnClick(bool isPress)
    {
        if (this.playerRoot.getInputF.playerRoot == null) return;
        if (isPress)
            this.playerRoot.getInputF.isPress = true;
        else
        {
            this.playerRoot.getInputF.isPress = false;
            this.playerRoot.getInputF.timer = 0f;
            this.fButtonImage.fillAmount = 1f;
        }
    }
    private void Scan()
    {
        if (this.playerRoot.getInputF != null && this.playerRoot.getInputF.playerRoot != null)
        {
            if (!this.isFCanvas)
            {
                this.fCanvas.gameObject.SetActive(true);
                this.isFCanvas = true;
                this.fCanvas.SetParent(null);
                this.fCanvas.localScale = new Vector3(0.009f, 0.009f, 0.009f);
                Vector3 pos = new Vector3(this.playerRoot.getInputF.transform.position.x,
                    this.playerRoot.getInputF.transform.position.y + 1.5f,
                    this.playerRoot.getInputF.transform.localPosition.z + 0.5f);
                this.fCanvas.transform.position = pos;
            }
            if (Vector3.Distance(this.playerRoot.getInputF.transform.position, transform.position) > distanceScan)
            {
                this.fCanvas.SetParent(playerRoot.transform);
                this.playerRoot.getInputF.transform.position = Vector3.zero;
                this.fCanvas.gameObject.SetActive(false);
                this.isFCanvas = false;
                this.playerRoot.getInputF.playerRoot = null;
                this.playerRoot.getInputF = null;
            }
        }

        Collider[] result = Physics.OverlapSphere(transform.position, this.distanceScan, this._NPCLayer);

        if (result == null) return;
        
        for (int i = 0; i < result.Length; i++)
        {
            if (this.playerRoot.getInputF == null)
            {
                this.playerRoot.getInputF = result[i].GetComponent<GetInputF>();
                this.playerRoot.getInputF.playerRoot = this.playerRoot;
                return;
            }
            float distance = (transform.position - result[i].transform.position).sqrMagnitude;
            float distanceOld = (transform.position - playerRoot.getInputF.transform.position).sqrMagnitude;
            if (distance < distanceOld)
            {
                this.playerRoot.getInputF = result[i].GetComponent<GetInputF>();
                this.playerRoot.getInputF.playerRoot = this.playerRoot;
            }
        }
    }
}

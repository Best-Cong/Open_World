using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using FishNet.Object;

public class PlayerCamera : NetworkBehaviour
{
    private PlayerRoot playerRoot;

    public Transform camera1;
    public Transform camera2;
    public Transform camera3;
    public Transform cameraMain;

    private Vector2 rotate;
    public float axisX, axisY;
    private void Awake()
    {
        playerRoot = GetComponent<PlayerRoot>();
    }
    private void Start()
    {
        this.camera1.SetParent(null);
        Debug.Log("camera = null");
    }
    public override void OnStartServer()
    {
        base.OnStartServer();
    }
    public override void OnStartClient()
    {
        base.OnStartClient();
        if (!IsOwner) Destroy(cameraMain.gameObject);
    }
    private void LateUpdate()
    {
        CameraTarget();
        CameraRotation();
    }
    private void CameraTarget()
    {
        Vector3 cameraTarget = new Vector3(
            transform.position.x, transform.position.y + 1.25f, transform.position.z);
        camera1.position = cameraTarget;
    }
    private void CameraRotation()
    {
        rotate = new Vector2(rotate.x + axisX * playerRoot.settingConfig.sensitivity * Time.deltaTime,
            rotate.y + axisY * playerRoot.settingConfig.sensitivity * Time.deltaTime);
        camera1.transform.localRotation = Quaternion.Euler(0f, rotate.x, 0f);
        camera2.transform.localRotation = Quaternion.Euler(rotate.y, 0f, 0f);
    }
}

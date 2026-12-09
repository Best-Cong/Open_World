using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ListPlayerManagement
{
    public string Name;
    public string ID;
    public Vector3 PosCurrent;
}
public class ServerManagement : MonoBehaviour
{
    public List<ListPlayerManagement> listPlayerManagement = new List<ListPlayerManagement>();
    [Header("Player Management")]
    public Transform listPlayerVertical;
    public Transform PlayerPrefabPanel;
}

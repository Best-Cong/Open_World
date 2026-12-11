using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class SettingConfig
{
    public ControlDevice controlDevice;
    public float sensitivity = 200f;
}
[Serializable]
public class HeightAndWidth
{
    public Scrollbar scroll;
    public Button congButton;
    public Button truButton;
    public Text show;
}
[Serializable]
public class DataCustomPlayer
{
    public float height;
    public float width;
    public string sex;
}
[Serializable]
public class ListCustomPlayer
{
    public List<DataCustomPlayer> customPlayers = new List<DataCustomPlayer>();
}
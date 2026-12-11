using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerPanel : MonoBehaviour
{
    [SerializeField] private UIServer UIServer;
    public PlayerRoot playerRoot;
    public Text infoText;
    private float _timeUpdate = 1.5f, _timeUpdateNext;
    private void Update()
    {
        if (Time.time > _timeUpdateNext)
        {
            _timeUpdateNext += _timeUpdate;
            infoText.text = "Tên: " + playerRoot.name + "     ID: " +
                "\n" + playerRoot.transform.position;
        }
    }
    public void OnClickConfig()
    {

    }
}

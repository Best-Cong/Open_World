using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUIManager : MonoBehaviour
{
    public PlayerRoot playerRoot;

    [Header("Status Player Panel")]
    public Image hpBarFront;
    public Text levelCurrentText;
    public Image xpCurrentImage;

    [Header("Inventory Panel")]
    public Button[] onInventoryPanel;
    public GameObject inventoryPanel;

    [Header("SettingPanel")]
    public Button[] onSettingPanel;
    public GameObject settingPanel;
    public Button computerButton;
    public Button mobileButton;

    [Header("Sensitivity")]
    public Slider sensitivitySlider;

    [Header("Mobile Panel")]
    public GameObject mobilePanel;
    public FixedTouchField fixedTouchField;
    public FloatingJoystick floatingJoystick;

    [Header("Choose Device Panel")]
    public GameObject chooseDevicePanel;

    private void Start()
    {
        inventoryPanel.gameObject.SetActive(false);
        settingPanel.SetActive(false);
    }
    public void OnSensitivityChangedSlider()
    {
        this.playerRoot.settingConfig.sensitivity = this.sensitivitySlider.value;
    }
}

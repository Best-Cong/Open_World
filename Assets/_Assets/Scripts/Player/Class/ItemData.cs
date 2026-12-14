using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewData", menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    public Sprite icon;
    public string name;
    public string itemId;
    public float amount;
    public bool isStackable;

    //Weapon
    public float speedAttack = 0.25f;
    public bool isEquipment = false;
    public bool isEquipmented = false;
    public float damage;
    public float magicDamage;
    public float armorPiercing;
    public float magicPenetration;
    public float ignoreArmor;
}
[Serializable]
public class InventoryItemEntry
{
    public string name;
    public string itemId;
    public float amount;
    public bool isStackable;

    //Weapon
    public float speedAttack;
    public bool isEquipment = false;
    public bool isEquipmented = false;
    public float damage;
    public float magicDamage;
    public float armorPiercing;
    public float magicPenetration;
    public float ignoreArmor;
}
[Serializable]
public class InventorySaveData
{
    public List<InventoryItemEntry> items = new List<InventoryItemEntry>();
}
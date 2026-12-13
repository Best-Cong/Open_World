using System;

[Serializable]
public class ItemEntry
{
    //Info
    public string itemId;
    public float amount;

    //Weapon
    public bool isEquipment = false;
    public bool isEquipmented = false;
    public float damage;
    public float magicDamage;
    public float armorPiercing;
    public float magicPenetration;
    public float ignoreArmor;
}
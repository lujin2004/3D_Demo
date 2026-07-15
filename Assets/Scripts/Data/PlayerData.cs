using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine;
using UnityEngine.InputSystem.HID;

public class Item
{
    public enum ItemType
    {
        Weapon,
        Develop,
        Mission
    }

    public int id;
    public ItemType type;
    public string name;
    public int maxNum;
    public int num;
}

public class PlayerData 
{
    public int money=0;
    public List<Item> items = new List<Item>();

}

public class CharacterData
{
    public int level;
    public int currentExp;
    public int nextLeveExp;

    public float maxHealth;
    public float attackPower;
    public float defensePower;
    public float ImpactPower;
    public float criticalHitRate;
    public float criticalHitDamage;
}

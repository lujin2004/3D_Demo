using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine;
using UnityEngine.InputSystem.HID;

public class Item
{
    public int id;
    public string name;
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
    public int exp;
    public int maxExp;

    public float maxHealth;
    public float attackPower;
    public float defense;
    public float criticalHitRate;
    public float criticalHitDamage;
}

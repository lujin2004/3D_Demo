using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum ItemType
{
    TrainingItem,
    WeaponItem,
    MissionItem
}
public class ItemConfig : ScriptableObject
{
    public int id;
    public string itemName;
    public Sprite icon;
    public ItemType type;
    public string introduction;
    public int maxStack=1;
}
[CreateAssetMenu(fileName = "TrainingItemConfig", menuName = "ItemConfig/养成道具配置", order = 1)]
public class TrainingItemConfig : ItemConfig
{
    public int expValue;
}
[CreateAssetMenu(fileName = "weaponConfig", menuName = "ItemConfig/武器配置", order = 1)]
public class WeaponItemConfig : ItemConfig
{
    public int baseAttack;
}
[CreateAssetMenu(fileName = "MissionItemConfig", menuName = "ItemConfig/任务道具配置", order = 1)]
public class MissionItemConfig: ItemConfig
{
    public int ssss;
}


[CreateAssetMenu(fileName = "Data", menuName = "ItemConfig/物品配置表", order = 0)]
public class ItemConfigList : ScriptableObject
{
    public List<ItemConfig> configList;
}
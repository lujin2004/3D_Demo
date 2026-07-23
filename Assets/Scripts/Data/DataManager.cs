using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.HID;

public class DataManager : BaseManager<DataManager>
{
    public Dictionary<int, Item> itemInfo=new Dictionary<int, Item>();
    public PlayerData playerData;

    public void Init()
    {
        List<Item> items = JsonMgr.GetInstance().LoadJson<List<Item>>("ItemsData", JsonType.LitJson);

        foreach (var item in items)
        {
            itemInfo.Add(item.id, item);
        }

        playerData=JsonMgr.GetInstance().LoadJson<PlayerData>("PlayerData",JsonType.LitJson);
    }

    public void SavePlayerData()
    {
        JsonMgr.GetInstance().SaveJson(playerData, "PlayerData", JsonType.LitJson);
    }
    
    public Item GetItem(int id)
    {
        if(itemInfo.ContainsKey(id))
            return itemInfo[id];
        return null;
    }

    public void AddPlayerItem(int id, int count)
    {
        PlayerItemInfo item = playerData.Items.Find(i => i.id == id);

        if (item is not null && GetItem(id).maxStack>1)
        {
            item.num += count;
            if (item.num > GetItem(id).maxStack)
                item.num = GetItem(id).maxStack;
        }
        else
        {
            playerData.Items.Add(new PlayerItemInfo
            {
                id = id,
                num = count
            });
        }
    }
}

#region 玩家数据
public class PlayerData
{
    public int money;

    public CharacterData characterData;

    public List<PlayerItemInfo> Items=new List<PlayerItemInfo>();
}
[System.Serializable]
public class PlayerItemInfo
{
    public int id;
    public int num;
}
[System.Serializable]
public class CharacterData
{
    public string name;

    public int equipedWeaponId;

    public int level;
    public int health;
    public int attack;
    public int defense;
    public int impact;
    public int criticalHitRate;
    public int criticalHitDamage;
}

#endregion

#region 道具数据

public enum ItemType
{
    Weapon,
    Develop,
    Task
}

[System.Serializable]
public class Item
{
    public int id;
    public ItemType type;
    public string name;
    public string description;
    public string icon;
    public int maxStack;

    public int baseAttack;

}
#endregion
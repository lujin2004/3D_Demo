using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataManager : BaseManager<DataManager>
{ 
    public PlayerInfo playerInfo;
    public Dictionary<int, List<PlayerItemInfo>>playerItemDic_id=new Dictionary<int, List<PlayerItemInfo>>();
    public Dictionary<ItemType, List<PlayerItemInfo>>playerItemDic_type=new Dictionary<ItemType, List<PlayerItemInfo>>();
    public ItemConfigList itemConfig;
    public Dictionary<int, ItemConfig> itemConfigDic=new Dictionary<int, ItemConfig>();

    public DataManager()
    {
         
    }
    public void Init()
    {

        itemConfig = ResMgr.GetInstance().Load<ItemConfigList>("ScriptableObject/ItemConfig/ItemConfigList");
        foreach (var item in itemConfig.configList)
        { 
            itemConfigDic.Add(item.id, item);
            
        }

        playerInfo = JsonMgr.GetInstance().LoadJson<PlayerInfo>("PlayerInfo", JsonType.LitJson);
        foreach(var item in playerInfo.itemList)
        {
            UpdateDic(item);
        }
 
    }

    //字典更新
    public void UpdateDic(PlayerItemInfo item)
    {
        if (playerItemDic_id.ContainsKey(item.id))
        {
            //为对应id添加武器
            playerItemDic_id[item.id].Add(item);
        }
        else
        {
            playerItemDic_id.Add(item.id, new List<PlayerItemInfo>());
            playerItemDic_id[item.id].Add(item);
        }

        if (playerItemDic_type.ContainsKey(GetItemConfig(item.id).type))
            playerItemDic_type[GetItemConfig(item.id).type].Add(item);
        else
        {
            playerItemDic_type.Add(GetItemConfig(item.id).type, new List<PlayerItemInfo>());
            playerItemDic_type[GetItemConfig(item.id).type].Add(item);
        }

    }

    public ItemConfig GetItemConfig(int id)
    {
        return itemConfigDic[id];
    }
    public List<PlayerItemInfo> GetPlayerItemInfoListById(int id)
    {
        if (!playerItemDic_id.ContainsKey(id))
            return null;
        return playerItemDic_id[id];
    }
    public List<PlayerItemInfo> GetPlayerItemInfoListByType(ItemType type)
    {
        if(!playerItemDic_type.ContainsKey(type))
            return null;
        return playerItemDic_type[type];
    }

    #region 玩家信息操作
    public void AddPlayerMoney(int money)
    {
        playerInfo.money += money;
    }
    public void SubPlayerMoney(int money)
    {
        playerInfo.money -= money;
    }
    public void AddItemToPlayerItemList(int id,int num)
    {
        ItemConfig itemConfig=GetItemConfig(id);
        

        if (itemConfig.type == ItemType.WeaponItem)
        {
            PlayerItemInfo item = new PlayerItemInfo(id, num);
            playerInfo.itemList.Add(item);
            UpdateDic(item);
        }
        else
        {
            if(playerItemDic_id.ContainsKey(id))
            {
                playerItemDic_id[id][0].num += num;
            }
            else
            {
                PlayerItemInfo item = new PlayerItemInfo(id, num);
                playerInfo.itemList.Add(item);
                UpdateDic(item);
            }
        }
        
    }
    public void SavePlayerInfo()
    {
        JsonMgr.GetInstance().SaveJson(playerInfo, "PlayerInfo", JsonType.LitJson);
    }
    #endregion
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerInfo 
{
    public int money;

    public List<PlayerItemInfo> itemList;

}
[System.Serializable]
public class PlayerItemInfo
{
    public int id;
    public int num;
    public bool isEquiped;
    public PlayerItemInfo() { }

    public PlayerItemInfo(int id,int num)
    {
        this.id = id;
        this.num = num;
        isEquiped = false;
    }
}

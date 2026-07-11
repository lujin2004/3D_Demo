using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine;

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

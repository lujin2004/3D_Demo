using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Events 
{
    public static EventKey<float,int> playerHitted=new EventKey<float,int>();
    public static EventKey playerDied = new EventKey();


}

public class EventKey { }
public class EventKey<T1> { }
public class EventKey<T1, T2> { }
public class EventKey<T1, T2, T3> { }

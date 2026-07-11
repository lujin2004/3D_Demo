using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BufferInput 
{
    public InputType type;
    public float time;

    public BufferInput() { }
    public BufferInput(InputType type)
    {
        this.type = type;
        time=Time.time;
    }
}

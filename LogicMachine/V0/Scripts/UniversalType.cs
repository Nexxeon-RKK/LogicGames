using System;
using UnityEngine;

public class UniversalType
{
    private string _value;
    public bool GetBooleanValue()
    {
        switch(_value.ToLower())
        {
            case "true":
                return true;
            case "false":
                return false;    
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
    public int GetIntValue()
    {
        return int.Parse(_value);
    }
    public float GetFloatValue()
    {
        return float.Parse(_value);
    }
}

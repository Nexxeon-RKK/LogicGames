using System;
using System.Collections;
using UnityEngine;

namespace Island.version_0.Scripts
{
    [Serializable]
    public class Condition
    {
        [SerializeField] private string _name;
        [SerializeField] private Type[] _types;
        public string Name => _name;
        public bool Overload => _types.Length > 0;
        public void Match(Chain chain)
        {
            
        }
    }
    public enum Type
    {
        String, Value
    }
}
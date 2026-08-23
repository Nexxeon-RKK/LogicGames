using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Island.version_0.Scripts
{
    public class ConditionDB : MonoBehaviour
    {
        private Dictionary<string, byte> _dictionary;
        [SerializeField] private Condition[] _conditions;
        public Condition GetCondition(byte value)
        {
            string key = null;
            foreach(var para in _dictionary)
            {
                if (para.Value == value)
                {
                    key = para.Key;
                    break;
                }
            }

            if (key == null)
                throw new System.ArgumentNullException($"Условия с таким id не существует, id: {value}");

            foreach(var condition in _conditions)
            {
                if(condition.Name == key)
                {
                    Debug.Log(condition.Name);
                    return condition;
                }
            }

            throw new System.Exception($"Условия с таким именем нету");
        }
    }
}
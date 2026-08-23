using System;
using System.Collections;
using UnityEngine;

namespace Island.version_0.Scripts
{
    [Serializable]
    public class Reaction
    {
        [SerializeField] private string _name;
        public string Name => _name;
        public void Activate(Chain chain)
        {

        }
    }
}
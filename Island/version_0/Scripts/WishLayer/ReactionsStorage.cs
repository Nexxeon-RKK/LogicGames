using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

namespace Island.version_0.Scripts
{
    public class ReactionStorage : MonoBehaviour
    {
        private Dictionary<string, byte> _dictionary;
        [SerializeField] private Reaction[] _reactions;

        public Reaction GetReaction(byte value)
        {
            string key = null;
            foreach (var para in _dictionary)
            {
                if (para.Value == value)
                {
                    key = para.Key;
                    break;
                }
            }

            if (key == null)
                throw new System.ArgumentNullException($"Действия с таким id не существует, id: {value}");

            foreach (var reaction in _reactions)
            {
                if (reaction.Name == key)
                {
                    Debug.Log(reaction.Name);
                    return reaction;
                }
            }

            throw new System.Exception($"Действия с таким именем нету");
        }
    }
}
using System.Collections;
using UnityEngine;

namespace Island.version_0.Scripts
{
    public class ChainReader : MonoBehaviour
    {
        [SerializeField] private byte[] _bytes;
        private ConditionDB conditionDB;

        private void Awake()
        {
            for(int i = 0; i < _bytes.Length; i++)
            {

            }
            
        }

    }
}
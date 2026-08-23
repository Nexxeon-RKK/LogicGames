using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Island.version_0.Scripts
{
    [Serializable]
    public class HumanSpawner
    {
        [SerializeField] private float _baseFood;
        [SerializeField] private float _baseSleep;
        [SerializeField] private float _baseHealth;
        [SerializeField] private float _baseThirst;
        [SerializeField] private float _baseStamina;

        [SerializeField] private Vector2Int _mapSize;
        [SerializeField] private int _humanCount;
        [SerializeField] private Human _humanPrefab;

        public void SpawnHuman()
        {
            for (int i = 0; i < _humanCount; i++)
            {
                int randomX = UnityEngine.Random.Range(0, _mapSize.x);
                int randomY = UnityEngine.Random.Range(0, _mapSize.y);

                Vector2Int spawnPos = new Vector2Int(randomX, randomY);

                Human human = GameObject.Instantiate(_humanPrefab, (Vector2)spawnPos, Quaternion.identity);
                human.SetBaseNeeds(_baseFood,_baseThirst,_baseSleep,_baseHealth,_baseStamina);
            }
        }


    }
}
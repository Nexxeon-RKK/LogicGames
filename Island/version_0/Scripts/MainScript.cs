using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Island.version_0.Scripts
{
    public class MainScript : MonoBehaviour
    {
        [SerializeField] private HumanSpawner _humanSpawner;
        [SerializeField] private Tilemap _tilemap;
        [SerializeField] private TilePicker _tilePicker;
        private void Awake()
        {
            _humanSpawner.SpawnHuman();
            /*
            Dictionary<string, byte> dictionary = new Dictionary<string, byte>();
            dictionary.Add("example", 0);
            dictionary.Add("example0", 0);
            foreach(var key in dictionary)
            {
                if(key.Value == 0)
                {
                    Debug.Log(key.Key);
                }
            }
            string serialized = JsonConvert.SerializeObject(dictionary, Formatting.Indented);
            File.WriteAllText("Assets/LogicGames/Island/Id/test.json", serialized);
            dictionary = JsonConvert.DeserializeObject<Dictionary<string, byte>>(serialized);
            Debug.Log(dictionary.Count);
            */
        }
        [ContextMenu("CreateJsonFiles")]
        private void CreateFiles()
        {
            Dictionary<string, byte> dictionary = new Dictionary<string, byte>();
            string jsonBase = JsonUtility.ToJson(dictionary, false);
            File.WriteAllText("Assets/LogicGames/Island/Id/tags.json", jsonBase);
            File.WriteAllText("Assets/LogicGames/Island/Id/item.json", jsonBase);
            File.WriteAllText("Assets/LogicGames/Island/Id/object.json", jsonBase);
            File.WriteAllText("Assets/LogicGames/Island/Id/craft.json", jsonBase);
            File.WriteAllText("Assets/LogicGames/Island/Id/reaction.json", jsonBase);
            File.WriteAllText("Assets/LogicGames/Island/Id/condition.json", jsonBase);
        }
    }
}

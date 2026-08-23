using UnityEngine;
using UnityEngine.Tilemaps;

namespace Island.version_0.Scripts
{
    public class Human : MonoBehaviour
    {
        [SerializeField] private ChainStorage _storage;
        [SerializeField] private float _speed;
        private float _food;
        private float _thirst;
        private float _sleep;
        private float _health;
        private float _stamina;
        private GameObject _moveTo;

        public void SetBaseNeeds(float food, float thirst, float sleep, float health, float stamina)
        {
            _food = food;
            _thirst = thirst;
            _sleep = sleep;
            _health = health;
            _stamina = stamina;
        }

        private void OnTriggerEnter2D(Collider2D collider)
        {
            if (collider.gameObject != gameObject)
            {
                Item item = collider.GetComponent<Item>();
                if (item != null)
                {
                    switch(item.Tags[0])
                    {
                        case "apple":
                            _storage.ActivateChain("apple", item);
                            break;
                    }
                }
            }
        }

        private void Update()
        {
            if(_moveTo != null)
            {
                transform.position += (_moveTo.transform.position - transform.position).normalized * Time.deltaTime * _speed;
            }
        }
    }
}
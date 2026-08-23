using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] private string[] _tags;
    public string[] Tags => _tags;
}

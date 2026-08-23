using System.Linq;
using UnityEngine;

public class ChainStorage : MonoBehaviour
{
    [SerializeField] private Chain[] chains;
    public void ActivateChain(string name, Item item)
    {
        Chain chain = chains.Where(chain => chain.Name == name).First();
        Debug.Log(chain.Name);
        chain.Start(item);
    }
}

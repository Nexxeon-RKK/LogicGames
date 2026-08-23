using UnityEngine;

public class ChainSave
{
    [SerializeField] private byte[] _uconvertedArray;
    [SerializeField] private int[] _arrayLength;
    public ChainSave(byte[] unconvertedArray, int[] arrayLength)
    {
        _uconvertedArray = unconvertedArray;
        _arrayLength = arrayLength;
    }
}

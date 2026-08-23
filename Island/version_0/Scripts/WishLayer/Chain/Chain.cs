using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Text;
using System;
using Island.version_0.Scripts;

[Serializable]
public class Chain
{
    [SerializeField] private ConditionDB _conditionStorage;
    [SerializeField] private ReactionStorage _reactionStorage;
    public string Name;
    private byte[][] _conditions;
    private int _conditionNumber;
    private int _byteNumber;
    private bool BaseReactionNow => _conditionNumber == _conditions.Length - 1;
    private Item _item;
    public void Start(Item item)
    {
        _item = item;
        _conditionNumber = 0;
        _byteNumber = 0;

        if (BaseReactionNow)
        {

        }

        if (CheckCondition(_conditions[_conditionNumber][_byteNumber]))
        {
            //InvokeChain(GetNextByte());
        }
        else
        {
            //_conditionNumber++;
            //_byteNumber = 0;
            //StartCondition();
        }
    }
    public byte GetNextByte()
    {    
        _byteNumber++;
        return _conditions[_conditionNumber][_byteNumber];
    }
    public void StartNextCondition()
    {

    }
    private bool CheckCondition(byte value)
    {
        Condition condition = _conditionStorage.GetCondition(value);
        return true;
    }
    private void DoReaction(byte value)
    {
        Reaction reaction = _reactionStorage.GetReaction(GetNextByte());
    }
    private void CheckReaction()
    {

    }
    private void aStart()
    {
        _conditions = new byte[][] { 
            new byte[] { 3, 1, 3 },
            new byte[] { 3, 1, 4, 5, 6}
        };
        ConvertToJson();
    }
    private void ConvertFromJson(byte[] unconvertedArray, int[] dimensionLengths)
    {
        //byte[][] conditions = new byte[dimensionLengths.Length][];
        //for(int i = 0; i < unconvertedArray ; i++)
        //{

        //}
    }
    private void ConvertToJson()
    {
        List<int> arraysLength = new List<int>();
        List<byte> bytes = new List<byte>();
        foreach (var array in _conditions)
        {
            foreach(var @byte in array)
            {
                bytes.Add(@byte);
            }
            arraysLength.Add(array.Length);
        }
        ChainSave save = new ChainSave(bytes.ToArray(), arraysLength.ToArray());
       // File.WriteAllText("Assets/LogicGames/Island/Files/text.json", JsonUtility.ToJson(save));
        //Debug.Log(JsonUtility.ToJson(save));
    }
}

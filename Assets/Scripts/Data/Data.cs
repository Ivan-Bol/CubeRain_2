using System;
using UnityEngine;

public class Data : MonoBehaviour
{
    private int _createdItemsCount;
    private int _spawnedItemsCount;
    private int _activeItemsCount;
    private string _itemName;

    public event Action<string, int, int, int> TextChanged;

    public void GetItemName(string name)
    {
        _itemName = name;
    }

    public void GetPoolCount(int count)
    {
        _createdItemsCount = count;

        TextChanged?.Invoke(_itemName, _createdItemsCount, _spawnedItemsCount, _activeItemsCount);
    }

    public void IncreaseSpawnedValue()
    {
        _spawnedItemsCount += 1;

        TextChanged?.Invoke(_itemName, _createdItemsCount, _spawnedItemsCount, _activeItemsCount);
    }

    public void ChangeActiveValue(int activeCount)
    {
        _activeItemsCount = activeCount;

        TextChanged?.Invoke(_itemName, _createdItemsCount, _spawnedItemsCount, _activeItemsCount);
    }
}
using System;
using System.Collections.Generic;
using UnityEditor.Build;
using UnityEngine;

[CreateAssetMenu(menuName = "Create Fence DB")]
public class FenceDatabase : ScriptableObject
{
    public List<FenceData> fenceData;
}

[Serializable]
public class FenceData
{
    [SerializeField] private string _name;
    public string name
    {
        get { return _name; }
        private set { _name = value; }
    }

    [SerializeField] private int _id;
    public int id
    {
        get { return _id; }
        private set { _id = value; }
    }

    [SerializeField] private Vector2Int _size = Vector2Int.one;
    public Vector2Int size
    {
        get { return _size; }
        private set { _size = value; }
    }

    [SerializeField] private GameObject _prefab;
    public GameObject prefab
    {
        get { return _prefab; }
        private set { _prefab = value; }
    }

    [SerializeField] private int _price;
    public int price
    {
        get { return _price; }
        private set { _price = value; }
    }

    [SerializeField] private Sprite _icon;
    public Sprite icon
    {
        get { return _icon; }
        private set { _icon = value; }
    }

    [SerializeField] private string _type;
    public string type
    {
        get { return _type; }
        private set { _type = value; }
    }
}
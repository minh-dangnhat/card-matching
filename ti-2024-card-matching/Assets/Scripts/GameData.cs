using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Item
{
    public string Description;
    public Sprite Photo, PhotoDescription;
}

[CreateAssetMenu(fileName = "Data", menuName = "Morning/Matching Picture Game Data", order = 1)]
public class GameData : ScriptableObject
{
    public List<Item> Items;
}

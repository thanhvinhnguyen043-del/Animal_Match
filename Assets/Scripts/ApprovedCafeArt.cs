using System;
using UnityEngine;

// Shared references keep the redesigned screens on the game's existing textures.
public sealed class ApprovedCafeArt : ScriptableObject
{
    [Serializable] public struct Entry {public string name;public Sprite sprite;}
    public Entry[] entries=Array.Empty<Entry>();
    public Sprite Find(string name){foreach(var entry in entries)if(entry.name==name)return entry.sprite;return null;}
}

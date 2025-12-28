using System.Collections.Generic;

[System.Serializable]
public class Character
{
    public string name;
    public string sprite;          
    public List<Combo> combos = new();
}
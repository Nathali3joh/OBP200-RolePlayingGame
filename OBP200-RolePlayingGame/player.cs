namespace OBP200_RolePlayingGame;

/* index: 0 Name, 1 Class, 2 HP, 3 MaxHP, 4 ATK, 5 DEF, 6 GOLD, 7 XP, 8 LEVEL, 9 POTIONS, 10 INVENTORY (semicolon-sep)
static string[] Player = new string[11];*/

public abstract class Player
{
    // private, public eller protected? 
    public string Name { get; private set; }  
    public int Hp { get; private set; }
    public int MaxHp { get; private set; }
    public int Atk { get; private set; }
    public int Def { get; private set; }
    public int Gold { get; private set; }
    public int XP { get; private set; }
    public int Potions { get; private set; }
    public List<string> Inventory { get; private set; }
    
    
    
   
}
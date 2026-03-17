namespace OBP200_RolePlayingGame;

public class Mage : Player
{
    /*maxhp = 28; hp = 28; atk = 10; def = 2; potions = 2; gold = 15; */ 
    
    public string Name {get; private set;}
    public int Hp = 28;
    public int MaxHp = 28;
    public int Attack = 10;
    public int Defence = 2;
    public int Gold = 15;
    public int XP = 0; 
    public int Potions = 2;
}
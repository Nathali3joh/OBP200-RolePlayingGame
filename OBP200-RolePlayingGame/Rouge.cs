namespace OBP200_RolePlayingGame;

public class Rouge : Player 
{
    /* Rogue: krit-chans
    maxhp = 32; hp = 32; atk = 8; def = 3; potions = 3; gold = 20;*/ 
    
    public string Name {get; private set;}
    public int Hp = 32;
    public int MaxHp = 32;
    public int Atk = 8;
    public int Def = 3;
    public int Gold = 20;
    public int XP = 0; 
    public int Potions = 3;
    
}
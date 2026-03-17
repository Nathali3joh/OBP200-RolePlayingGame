namespace OBP200_RolePlayingGame;

public class Warrior : Player
{
   // maxhp = 40; hp = 40; atk = 7; def = 5; potions = 2; gold = 15;
    
   public string Name {get; private set;}
   public int Hp = 40;
   public int MaxHp = 40;
   public int Attack = 7;
   public int Defence = 5;
   public int Gold = 15;
   public int XP = 0; 
   public int Potions = 2;
   
   


}
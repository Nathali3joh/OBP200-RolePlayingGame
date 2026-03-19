namespace OBP200_RolePlayingGame;
// maxhp = 40; hp = 40; atk = 7; def = 5; potions = 2; gold = 15;
public class Warrior : Player, IAttack, IDefence
{
   public Warrior() : base("", "Warrior", 32,32,8,3,20,0,0, 3, inventory: new List<string>())
   {
        
   }

   public int Attackera() //kika på dessa
   {
      return 2 * 3;
   }

   public int SpecialAttack()
   {
      return  3 + 4;
   }

   public int Defend ()
   {
      return 3 + 5;
   }

  
}
   
   
   



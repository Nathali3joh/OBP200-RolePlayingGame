namespace OBP200_RolePlayingGame;
/*maxhp = 28; hp = 28; atk = 10; def = 2; potions = 2; gold = 15; */
public class Mage : Player, ISpecialAttack
{
    public Mage() : base("", "Mage", 28,28,10,2,15,0,1,2, inventory: new List<string>())
    {
       
    }
    public int SpecialAttack() => 10;
   
   
   
}
namespace OBP200_RolePlayingGame;
/*maxhp = 28; hp = 28; atk = 10; def = 2; potions = 2; gold = 15; */
public class Mage : Player, IAttack, IDefence
{
    public Mage(string name) : base("", "Mage", 28,28,10,2,15,0,0,2, inventory: new List<string>())
    {
       
    }

    public int Attackera() => 10;
    public int SpecialAttack() => 10;
    public int Defend() => 10;
   
   
}
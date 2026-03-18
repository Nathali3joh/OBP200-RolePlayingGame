namespace OBP200_RolePlayingGame;
/* Rogue: krit-chans
  maxhp = 32; hp = 32; atk = 8; def = 3; potions = 3; gold = 20;*/ 

public class Rouge : Player 
{
    public Rouge() : base("", "Rouge", 32,32,8,3,20,0, 0,3, inventory: new List<string>())
    {
        
    }

    public override void Shield()
    {
        Console.WriteLine($"{Name} is shielding");
    }

    public override void Attackera()
    {
        Console.WriteLine($"{Name} is attacking");
    }
}
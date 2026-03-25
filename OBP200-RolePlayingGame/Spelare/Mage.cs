namespace OBP200_RolePlayingGame;
public class Mage : Player
{
    public Mage () : base( "Mage", 28,28,10,2,15,0,1,2, inventory: new List<string>())
    {
       
    }
    public override bool TryRunAway()
    {  
        double chance = 0.35;
        return Rnd.NextDouble() < chance;
    } 
    public override int CalculatePlayerDamage(Enemy enemy)
    {
        return base.CalculatePlayerDamage(enemy) + 2 ;
    }

    public override void LevelUp()
    {
        MaxHealth += 4;
        Attack += 4;
        Defence += 2;
        HealToMax();

    }
}
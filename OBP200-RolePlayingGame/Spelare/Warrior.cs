namespace OBP200_RolePlayingGame;
public class Warrior : Player
{
    public Warrior() : base("Warrior", 40, 40, 7, 5, 15, 0, 1, 2, inventory: new List<string>())
    {
        
    }
    public override bool TryRunAway()
   {
       double chance = 0.25;
       return Rnd.NextDouble() < chance;
   }
   public override int CalculatePlayerDamage(int enemyDef)
   {
      return base.CalculatePlayerDamage(enemyDef) + 1;
   }
}
   
   
   



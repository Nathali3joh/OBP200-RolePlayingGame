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

    public override int CalculatePlayerDamage(Enemy enemy)
    {
        return base.CalculatePlayerDamage(enemy) + 1;
    }

    public override int SpecialAttack(Enemy enemy)
   {
        // Heavy Strike: hög skada men självskada
       
           Console.WriteLine("Warrior använder Heavy Strike!");
           int specialDamage = Math.Max(2, Attack + 3 - enemy.Defence);
           TakeDamage(2);// självskada
           
           return specialDamage;
      
   }

   public override void LevelUp()
   {
       Level++;
       MaxHealth += 6;
       Attack += 2;
       Defence += 2;
       HealToMax();

   }

   
}
   
   
   



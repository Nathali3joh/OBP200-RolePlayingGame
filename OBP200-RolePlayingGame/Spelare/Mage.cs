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
        return base.CalculatePlayerDamage(enemy) + 2;
    }

    public override int SpecialAttack(Enemy enemy)
    {
        // Fireball: stor skada, kostar guld
        int specialDamage;

        if (Gold >= 3)
        {
            Console.WriteLine("Mage kastar Fireball!");
            Gold -= 3;
            specialDamage = Math.Max(3, Attack + 5 - (enemy.Defence / 2));
        }
        else
        {
            Console.WriteLine("Inte tillräckligt med guld för att kasta Fireball (kostar 3).");
            specialDamage = 0;
        }

        return specialDamage;
    } 
    public override void LevelUp()
    {
        Level++;
        MaxHealth += 4;
        Attack += 4;
        Defence += 2;
        HealToMax();

    }
}
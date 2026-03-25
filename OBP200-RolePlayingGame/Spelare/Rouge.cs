namespace OBP200_RolePlayingGame;

public class Rouge : Player
{
    public Rouge() : base("Rouge", 32, 32, 8, 3, 20, 0, 1, 3, inventory: new List<string>())
    {

    }

    public override bool TryRunAway()
    {
        double chance = 0.5;
        return Rnd.NextDouble() < chance;
    }

    public override int CalculatePlayerDamage(Enemy enemy)
    {
        return base.CalculatePlayerDamage(enemy) + ((Rnd.NextDouble() < 0.2) ? 4 : 0);

    }
    public override void LevelUp()
    {
        MaxHealth += 5;
        Attack += 3;
        Defence += 1;
        HealToMax();

    }
}

    
namespace OBP200_RolePlayingGame;
/* Rogue: krit-chans
  maxhp = 32; hp = 32; atk = 8; def = 3; potions = 3; gold = 20;*/ 

public class Rouge : Player, IUseClassSpecial
{
    public Rouge() : base("Rouge", 32,32,8,3,20,0, 1,3, inventory: new List<string>())
    {
        
    }
    public int SpecialAttack() => 10;

    public override int CalculatePlayerDamage(int enemyDef)
    {
        return base.CalculatePlayerDamage(enemyDef) + ((Rnd.NextDouble() < 0.2) ? 4 : 0);
        ;
    }
}
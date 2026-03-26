namespace OBP200_RolePlayingGame;

public class Enemy: IShowstatus,  ITakeDamage
{ 
    public string Name { get; private set; }
   public string Type { get;  private set; }
   public int Health  { get; private set; }
   public int Attack   { get; set; }
   public int Defence  { get; set; } 
   public int XpReward { get; private set; } 
   public int GoldReward  { get; private set; }
    
   public Enemy(string name, string type, int health, int attack, int defence,int xpReward, int goldReward )
   {
        Name = name;
        Type = type;
        Health = health;
        Attack = attack;
        Defence = defence;
        XpReward = xpReward;
        GoldReward = goldReward;
   }

   public void ShowStatus()
   {
       Console.WriteLine($"En {Type} dyker upp! HP = {Health} | Attack = {Attack} | Defence = {Defence}");
   }
   public int CalculateEnemyDamage(Player player)
   {
       int roll = Game.Rng.Next(0, 3);
       int damage = Math.Max(1, Attack - (player.Defence / 2)) + roll;

       // Liten chans till "glancing blow" (minskad skada)
       if (Game.Rng.NextDouble() < 0.1) damage = Math.Max(1, damage - 2);

       return damage;
   }
   public void TakeDamage(int damage )
   {
       Health -= Math.Max(0,damage);
       
   }
   
}
namespace OBP200_RolePlayingGame;

public class Enemy 

{
    public string Name { get; set; }
   public string Type { get;  set; }
   public int Health  { get; set; }
   public int Attack   { get; set; }
   public int Defence  { get; set; } 
   public int XpReward { get; set; } 
   public int GoldReward  { get;set; }
    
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
   Random slumpEnemy = new Random();
   
   /*  static void InitEnemyTemplates()
        {
            EnemyTemplates.Clear();
            EnemyTemplates.Add(new[] { "beast", "Vildsvin", "18", "4", "1", "6", "4" });
            EnemyTemplates.Add(new[] { "undead", "Skelett", "20", "5", "2", "7", "5" });
            EnemyTemplates.Add(new[] { "bandit", "Bandit", "16", "6", "1", "8", "6" });
            EnemyTemplates.Add(new[] { "slime", "Geléslem", "14", "3", "0", "5", "3" });
        }*/
   
   /*public virtual void TakeDamage(int damage)
    {
        Health -= damage;
    }*/
   
}
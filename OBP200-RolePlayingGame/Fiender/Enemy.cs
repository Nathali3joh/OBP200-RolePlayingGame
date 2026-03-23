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
}
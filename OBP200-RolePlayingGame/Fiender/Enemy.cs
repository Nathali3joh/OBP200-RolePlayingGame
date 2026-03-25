namespace OBP200_RolePlayingGame;

public class Enemy: IShowstatus
{ 
    public string Name { get; private set; }
   public string Type { get;  private set; }
   public int Health  { get; set; }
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
   
}
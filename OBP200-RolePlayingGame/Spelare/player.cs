using System.Data.SqlTypes;
using System.Xml;

namespace OBP200_RolePlayingGame;
public abstract class Player: IIsDead
{
    //private, public eller protected? 
    //public string Name { get; }  
    public string Type { get; set; }
    public int Health { get; set; }
    public int Maxhealth { get; set; }
    public int Attack { get; set; }
    public int Defence { get; set; }
    public int Gold { get; set; }
    public int Xp { get; set; } 
    public int Level { get; set; }
    public int Potions { get; set; }
    public List<string> Inventory { get; set; }
   

    public Player( /*string name,*/ string type, int health, int maxhp, int attack, int defence, int gold, int xp,
        int level, int potions, List<string> inventory)
    {
        // Name = name;
        Type = type;
        Health = health;
        Maxhealth = maxhp;
        Attack = attack;
        Defence = defence;
        Gold = gold;
        Xp = xp;
        Level = level;
        Potions = potions;
        Inventory = new List<string> { "Wooden Sword", "Cloth Armour" }; 
    }
    public Random Rnd = new Random();


    public void ShowStatusPlayer()
    {
        Console.WriteLine($"Type: {Type}  | Health: {Health} / {Maxhealth} | Attack: {Attack} | Defence: {Defence} | Gold: {Gold} | XP: {Xp} | Level: {Level} | Potions: {Potions}");
        Console.Write("Väskans innehåll: ");
        foreach (var inventory in Inventory)
        {
            Console.WriteLine(inventory + ","); // gör så de hamnar på samma rad 

        }
    }
    public virtual bool TryRunAway()
    {
        return false;
    }
    public virtual int CalculatePlayerDamage(int enemyDef)
    {
        int attack = Attack;
        int baseDamage = Math.Max(1, attack - (enemyDef / 2));
        int roll = Rnd.Next(0, 3); // liten variation1

        return Math.Max(1, baseDamage + roll);
    }

    public bool IsDead()
    {
        return Health <= 0;
    }
    /*public bool IsPlayerDead()
    {
        return Health <= 0;
    }*/
    public void DoRest()
    { 
        Health = Maxhealth;
    } 
    public void UsePotion()
     {
        int potion = Potions;
        if (potion <= 0)
        {
          Console.WriteLine("Du har inga drycker kvar.");
          return; 
        }
         int hp = Health;
        
         // Helning av spelare 
         int heal = 12; 
         Health = Math.Min(Maxhealth, Health + heal); 
         Potions -= 1; 
         Console.WriteLine($"Du dricker en dryck och återfår { Health - hp} HP.");
    }
    public void SellMinorGems()
    {
    if (Inventory.Count == 0)
    {
        Console.WriteLine("Du har inga föremål att sälja.");
        return;
    }
    int count = Inventory.Count(x => x == "Minor Gem");
    if (count == 0)
    {
        Console.WriteLine("Inga 'Minor Gem' i väskan.");
        return;
    }

    Inventory.RemoveAll(x => x == "Minor Gem");

    Gold += count * 5;
    Console.WriteLine($"Du säljer {count} st Minor Gem för {count * 5} guld.");
}


   
      

    
} 
        
    
  
    

    
    
    
    
    
    
    
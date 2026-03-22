namespace OBP200_RolePlayingGame;

/* index: 0 Name, 1 Class, 2 HP, 3 MaxHP, 4 ATK, 5 DEF, 6 GOLD, 7 XP, 8 LEVEL, 9 POTIONS, 10 INVENTORY (semicolon-sep)
static string[] Player = new string[11];*/
// Random

public abstract class Player
{
    //private, public eller protected? 
    //public string Name { get; }  
    public string Type { get; set; }
    public int Health { get; set; }
    public int Maxhealth { get; set; }
    public int Attack { get; set; }
    public int Defence { get; set; }
    public int Gold { get; set; }
    public int XP { get; set; } // finns i listan player men inte som startvärde för de olika spelarna..Men när listan fylls..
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
        XP = xp;
        Level = level;
        Potions = potions;
        Inventory = new List<string> { "Wooden Sword", "Cloth Armour" }; // Alla players startar med dessa items i sin invenory
    }
        public Random Rnd = new Random();

    public void ShowStatusPlayer()
    {
        Console.WriteLine($"Type: {Type}  | Health: {Health} / {Maxhealth} | Attack: {Attack} | Defence: {Defence} | Gold: {Gold} | XP: {XP} | Level: {Level} | Potions: {Potions}");
        Console.Write("Väskans innehåll: ");
        foreach (var inventory in Inventory)
        {
            Console.WriteLine(inventory + ","); // gör så de hamnar på samma rad 

        }
    } 
    public virtual int CalculatePlayerDamage(int enemyDef)
    {
        int attack = Attack;
        int baseDamage = Math.Max(1, attack - (enemyDef / 2));
        int roll = Rnd.Next(0, 3); // liten variation1

        return Math.Max(1, baseDamage + roll);
    }
    public bool IsPlayerDead()
    {
        return Health <= 0;
    }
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
         int maxhp = Maxhealth;
      
         // Helning av spelare 
         int heal = 12; 
         Health = Math.Min(maxhp, hp + heal); 
         Potions -= 1; 
         Console.WriteLine($"Du dricker en dryck och återfår { Health - hp} HP.");
    }

    
}
  
    

    
    
    
    
    
    
    
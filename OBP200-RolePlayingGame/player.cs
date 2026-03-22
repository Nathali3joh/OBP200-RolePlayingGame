namespace OBP200_RolePlayingGame;

/* index: 0 Name, 1 Class, 2 HP, 3 MaxHP, 4 ATK, 5 DEF, 6 GOLD, 7 XP, 8 LEVEL, 9 POTIONS, 10 INVENTORY (semicolon-sep)
static string[] Player = new string[11];*/
// Random

public abstract class Player : Character
{
    //private, public eller protected? 
    //public string Name { get; }  
    public string Type { get; private set; }
    public int Health { get; private set; }
    public int Maxhealth { get; private set; }
    public int Attack { get; private set; }
    public int Defence { get; private set; }
    public int Gold { get; private set; }
    public int XP { get; private set; } // finns i listan player men inte som startvärde för de olika spelarna..Men när listan fylls..
    public int Level {get; private set;}
    public int Potions { get; private set; }
    public List<string> Inventory { get; private set; }
    protected IUseClassSpecial Attackera;
   

    public Player( /*string name,*/ string type, int health, int maxhp, int attack, int defence, int gold, int xp, int level, int potions, List<string> inventory)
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
        Inventory = new List<string>{ "Wooden Sword", "Cloth Armour" };  // Alla players startar med dessa items i sin invenory
    }
    // Random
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
    public virtual int CalculatePlayerDamage( int enemyDef)
   {
       int attack = Attack;
      // int atk = ParseInt(Player[4], 5);
       //string cls = Player[1] ?? "Warrior";
       string type = Type;


       // Beräkna grundskada

       int baseDamage = Math.Max(1, attack - (enemyDef / 2)); // atk innan
       int roll = Rnd.Next(0, 3); // liten variation


       switch (Type.Trim())
       {
           case  "Warrior":
               baseDamage += 1; // warrior buff
               break;
           case "Mage":
               baseDamage += 2; // mage buff
               break;
           case "Rogue":
               baseDamage += (Rnd.NextDouble() < 0.2) ? 4 : 0; // rogue crit-chans
               break;
           default:
               baseDamage += 0;
               break;
       }

       return Math.Max(1, baseDamage + roll);
   }

   public int IUseClassSpecial(int x, int y)
    {
        return 0;
    }
    
  

    //DoRest() borde finnas här 
    public void DoRest()
    {
        Health = Maxhealth;
    }
  


    /*public virtual void TryRunAway() abstrakt
    {
        static bool TryRunAway()
        {
            // Flyktschans baserad på karaktärsklass
            string cls = Player[1] ?? "Warrior";
            double chance = 0.25;
            if (cls == "Rogue") chance = 0.5;
            if (cls == "Mage") chance = 0.35;
            return Rng.NextDouble() < chance;*/
}
    //IsplayerDead bör ligga här, även UsePotion 
    

    
    
    
    
    
    
    
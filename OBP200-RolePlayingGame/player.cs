namespace OBP200_RolePlayingGame;

/* index: 0 Name, 1 Class, 2 HP, 3 MaxHP, 4 ATK, 5 DEF, 6 GOLD, 7 XP, 8 LEVEL, 9 POTIONS, 10 INVENTORY (semicolon-sep)
static string[] Player = new string[11];*/

public abstract class Player 
{
    // private, public eller protected? 
    //public string Name { get; }  
    public string Klass { get; private set; }
    public int Health { get; private set; }
    public int Maxhealth { get; private set; }
    public int Attack { get; private set; }
    public int Defence { get; private set; }
    public int Gold { get; private set; }
    public int XP { get; private set; } // finns i listan player men inte som startvärde för de olika spelarna..Men när listan fylls..
    public int Level {get; private set;}
    public int Potions { get; private set; }
    public List<string> Inventory { get; private set; }
    protected IAttack Attackera;
    protected IDefence Defend;

    public Player(string name, string klass, int health, int maxhp, int attack, int defence, int gold, int xp, int level, int potions, List<string> inventory)
    {
        //Name = name;
        Klass = klass;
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
    public void ShowStatusPlayer()
    {
        Console.WriteLine($"Klass {Klass}  | Health: {Health} / Maxhealth: {Maxhealth} | Attack: {Attack} | Defence: {Defence} | Gold: {Gold} | XP: {XP} | level: {Level} | Potions: {Potions}");
        Console.Write("Väskans innehåll: ");
        foreach (var inventory in Inventory)
        {
            Console.WriteLine(inventory + ","); // gör så de hamnar på samma rad 
            
        }
    }
    //DoRest() borde finnas här 
    public void DoRest()
    {
        Health = Maxhealth;
    }

    /*public virtual void TryRunAway()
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
    

    
    
    
    
    
    
    
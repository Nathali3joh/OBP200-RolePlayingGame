namespace OBP200_RolePlayingGame;

/* index: 0 Name, 1 Class, 2 HP, 3 MaxHP, 4 ATK, 5 DEF, 6 GOLD, 7 XP, 8 LEVEL, 9 POTIONS, 10 INVENTORY (semicolon-sep)
static string[] Player = new string[11];*/

public abstract class Player : IAttack, IDefence
{
    // private, public eller protected? 
    public string Name { get; private set; }  
    public string Klass { get; private set; }
    public int Hp { get; private set; }
    public int MaxHp { get; private set; }
    public int Attack { get; private set; }
    public int Defence { get; private set; }
    public int Gold { get; private set; }
    public int XP { get; private set; } // finns i listan player men inte som startvärde för de olika spelarna..Men när listan fylls..
    public int Level {get; private set;}
    public int Potions { get; private set; }
    public List<string> Inventory { get; private set; }

    public Player(string name, string klass, int hp, int maxhp, int attack, int defence, int gold, int xp, int level, int potions, List<string> inventory)
    {
        Name = name;
        Klass = klass;
        Hp = hp;
        MaxHp = maxhp;
        Attack = attack;
        Defence = defence;
        Gold = gold;
        XP = xp;
        Level = level; 
        Potions = potions;
        Inventory = new List<string>{ "Wooden Sword", "Cloth Armour" };  // Alla players startar med dessa items i sin invenory
    }

    public abstract void Attackera();
    public abstract void Shield();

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
    //DoRest() borde finnas här 
    
   /* static void ShowStatus()
    {
        Console.WriteLine($"[{Player[0]} | {Player[1]}]  HP {Player[2]}/{Player[3]}  ATK {Player[4]}  DEF {Player[5]}  LVL {Player[8]}  XP {Player[7]}  Guld {Player[6]}  Drycker {Player[9]}");
        var inv = (Player[10] ?? "");
        if (!string.IsNullOrWhiteSpace(inv))
        {
            Console.WriteLine($"Väska: {inv}");
        }
    }*/
    
    
    
    
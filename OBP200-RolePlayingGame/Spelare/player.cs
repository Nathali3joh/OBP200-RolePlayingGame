using System.Data.SqlTypes;
using System.Xml;

namespace OBP200_RolePlayingGame;

public abstract class Player : IAlive, IShowstatus, ITakeDamage
{
    //private, public eller protected?
    public string Type { get; }
    private int _health { get; set ; }
    protected int MaxHealth { get; set; }
    public int Attack { get; set; }
    public int Defence { get;set; }
    public int Gold { get;set ; }
    public int Xp { get; set; }
    protected int Level { get; set; }
    public int Potions { get; set; }
    public List<string> Inventory {get ; set;  }

    public Player (string type, int health, int maxhp, int attack, int defence, int gold, int xp,
        int level, int potions, List<string> inventory)
    {

        Type = type;
        _health = health;
        MaxHealth = maxhp;
        Attack = attack;
        Defence = defence;
        Gold = gold;
        Xp = xp;
        Level = level;
        Potions = potions;
        Inventory = new List<string> { "Wooden Sword", "Cloth Armour" };
    }

    public Random Rnd = new Random();

    public void ShowStatus()
    {
        Console.WriteLine(
            $"Type: {Type}  | Health: {_health} / {MaxHealth} | Attack: {Attack} | Defence: {Defence} | Gold: {Gold} | XP: {Xp} | Level: {Level} | Potions: {Potions}");
        Console.Write("Väskans innehåll: ");
        foreach (var inventory in Inventory)
        {
            Console.WriteLine(inventory + ",");

        }
    }
    public abstract bool TryRunAway();
    public abstract void LevelUp();
    public abstract int SpecialAttack(Enemy enemy);

    public virtual int CalculatePlayerDamage(Enemy enemy)
    {
        int baseDamage = Math.Max(1, Attack - (enemy.Defence / 2));
        int roll = Rnd.Next(0, 3); // liten variation1

        return Math.Max(1, baseDamage + roll);
    }
    public bool IsDead()
    {
        return _health <= 0;
    } 
    public void DoRest()
    {
        HealToMax();
    }
    public void UsePotion()
    {
        if (Potions <= 0)
        {
            Console.WriteLine("Du har inga drycker kvar.");
            return;
        }
        int currentHealth = _health;

        // Helning av spelare 
        _health = Math.Min(MaxHealth, _health + 12);
        Potions -= 1;
        Console.WriteLine($"Du dricker en dryck och återfår {_health - currentHealth} HP.");
    }

    public void HealToMax()
    {
        _health = MaxHealth;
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
    public void TakeDamage(int damage )
    {
        _health -= Math.Max(0,damage);
       
    }
    public void MaybeLevelUp()
    { 
        int nextThreshold = Level == 1 ? 10 : (Level == 2 ? 25 : (Level == 3 ? 45 : Level * 20));

        if (Xp >= nextThreshold)
        {
            Console.WriteLine($"Du når nivå {Level + 1}! Värden ökade och HP återställd.");
            LevelUp();
        }
    }
}
        
    
  
    

    
    
    
    
    
    
    
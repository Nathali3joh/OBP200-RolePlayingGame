using System.Text;

namespace OBP200_RolePlayingGame;



class Program
{
    // ======= Globalt tillstånd  =======
    
    private static Player player;
   
    // Rum: [type, label]
    // types: battle, treasure, shop, rest, boss
    static List<string[]> Rooms = new List<string[]>();
    
    static List<Enemy> enemies = [];
   
    // Status för kartan
    static int CurrentRoomIndex = 0;

    // Random
   public static Random Rng = new Random();

    // ======= Main =======
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        InitEnemyTemplates();
        while (true)
        {
            ShowMainMenu();
            Console.Write("Välj: ");
            var choice = (Console.ReadLine() ?? "").Trim();

            if (choice == "1")
            {
                StartNewGame();
                RunGameLoop();
            }
            else if (choice == "2")
            {
                Console.WriteLine("Avslutar...");
                return;
            }
            else
            {
                Console.WriteLine("Ogiltigt val.");
            }

            Console.WriteLine();
        }
    }

    // ======= Meny & Init =======
    static void ShowMainMenu()
    {
       
        Console.WriteLine("=== Text-RPG ===");
        Console.WriteLine("1. Nytt spel");
        Console.WriteLine("2. Avsluta");
    }
    static void StartNewGame()
    {
        
        Console.Write("Ange namn: ");
        var name = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name)) name = "Namnlös";
        

        Console.WriteLine("Välj klass: 1) Warrior  2) Mage  3) Rogue");
        Console.Write("Val: ");
        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1: player = new Warrior();
               break;
            
            case 2: player = new Mage();
                break;
            
            case 3: player = new Rouge();
                break;
            
            default: player = new Warrior();
                break;
        }
        
        // Initiera karta (linjärt äventyr)
        Rooms.Clear();
        Rooms.Add(new[] { "battle", "Skogsstig" });
        Rooms.Add(new[] { "treasure", "Gammal kista" });
        Rooms.Add(new[] { "shop", "Vandrande köpman" });
        Rooms.Add(new[] { "battle", "Grottans mynning" });
        Rooms.Add(new[] { "rest", "Lägereld" });
        Rooms.Add(new[] { "battle", "Grottans djup" });
        Rooms.Add(new[] { "boss", "Urdraken" });

        CurrentRoomIndex = 0;

        Console.WriteLine($"Välkommen, {name} the {player.Type}!"); 
        player.ShowStatusPlayer();
        
    }

    static void RunGameLoop()
    {
        while (true)
        {
            var room = Rooms[CurrentRoomIndex];
            Console.WriteLine($"--- Rum {CurrentRoomIndex + 1}/{Rooms.Count}: {room[1]} ({room[0]}) ---");

            bool continueAdventure = EnterRoom(room[0]);
            
            if (player.IsDead())
            {
                Console.WriteLine("Du har stupat... Spelet över.");
                break;
            }
            
            if (!continueAdventure)
            {
                Console.WriteLine("Du lämnar äventyret för nu.");
                break;
            }

            CurrentRoomIndex++;
            
            if (CurrentRoomIndex >= Rooms.Count)
            {
                Console.WriteLine();
                Console.WriteLine("Du har klarat äventyret!");
                break;
            }
            
            Console.WriteLine();
            Console.WriteLine("[C] Fortsätt     [Q] Avsluta till huvudmeny");
            Console.Write("Val: ");
            var post = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

            if (post == "Q")
            {
                Console.WriteLine("Tillbaka till huvudmenyn.");
                break;
            }
            Console.WriteLine();
        }
    }
    // ======= Rumshantering =======
    static bool EnterRoom(string type)
    {
        switch ((type ?? "battle").Trim())
        {
            case "battle":
                return DoBattle(isBoss: false);
            case "boss":
                return DoBattle(isBoss: true);
            case "treasure":
                return DoTreasure();
            case "shop":
                return DoShop();
            case "rest": player.DoRest();
                return true; // varför true?
            default:
                Console.WriteLine("Du vandrar vidare...");
                return true;
        }
    }

    // ======= Strid =======
    static bool DoBattle(bool isBoss)
    {
        var enemy = GenerateEnemy(isBoss);
        Console.WriteLine($"En {enemy.Type} dyker upp! HP = {enemy.Health} | Attack = {enemy.Attack} | Defence = {enemy.Defence}");
        
        
        int enemyHealth = enemy.Health;
        int enemyAttack = enemy.Attack;
        int enemyDefence = enemy.Defence;

        while (enemyHealth > 0 && !player.IsDead())
        {
            Console.WriteLine();
            player.ShowStatusPlayer(); 
            //Console.WriteLine($"Fiende: {enemy[1]} HP={enemyHealth}");
            Console.WriteLine($"Fiende: {enemy.Name} HP = {enemy.Health}");
            Console.WriteLine("[A] Attack   [X] Special   [P] Dryck   [R] Fly");
            if (isBoss) Console.WriteLine("(Du kan inte fly från en boss!)");
            Console.Write("Val: ");

            var cmd  = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

            if (cmd == "A")
            {
                int damage = player.CalculatePlayerDamage(enemyDefence); 
                enemyHealth -= damage;
               // Console.WriteLine($"Du slog {enemy[1]} för {damage} skada.");
                Console.WriteLine($"Du slog {enemy.Name} för {damage} skada.");
            }
            else if (cmd == "X")
            {
                int special = UseClassSpecial(enemyDefence, isBoss);
                enemyHealth -= special;
                //Console.WriteLine($"Special! {enemy[1]} tar {special} skada.");
                Console.WriteLine($"Special! {enemy.Name} tar {special} skada.");
            }
            else if (cmd == "P")
            {
                player.UsePotion();
            }
            else if (cmd == "R" && !isBoss)
            {
                if ( player.TryRunAway())
                {
                    Console.WriteLine("Du flydde!");
                    return true; // fortsätt äventyr
                }
                else
                {
                    Console.WriteLine("Misslyckad flykt!");
                }
            }
            else
            {
                Console.WriteLine("Du tvekar...");
            }

            if (enemyHealth <= 0) break;

            // Fiendens tur
            int enemyDamage = CalculateEnemyDamage(enemyAttack);
            ApplyDamageToPlayer(enemyDamage);
            //Console.WriteLine($"{enemy[1]} anfaller och gör {enemyDamage} skada!");
            Console.WriteLine($"{enemy.Name} anfaller och gör {enemyDamage} skada!");
        }

        if (player.IsDead())
        {
            return false; // avsluta äventyr
        }

        // Vinstrapporter, XP, guld, loot
        int xpReward = player.Xp;
        //int xpReward = ParseInt(enemy[5], 5);
        int goldReward = player.Gold;
       // int goldReward = ParseInt(enemy[6], 3);

        AddPlayerXp(xpReward);
        AddPlayerGold(goldReward);

        Console.WriteLine($"Seger! + {xpReward} XP, + {goldReward} guld.");
        MaybeDropLoot(enemy.Name);
       // MaybeDropLoot(enemy[1]);

        return true;
    }

    //static string[] GenerateEnemy(bool isBoss)
    static Enemy GenerateEnemy(bool isBoss)
    {
        if (isBoss)
        {
            Enemy enemy = new Boss();
            return enemy;
        }
        else 
        {
            // Slumpa bland templates
           
           var enemytemplate = enemies[Rng.Next(enemies.Count)];

           // Slmumpmässig justering av stats
           int hp = enemytemplate.Health + Rng.Next(-1,3);
           int attack = enemytemplate.Attack  + Rng.Next(0,2);
           int defence = enemytemplate.Defence + Rng.Next(0,2);
           int xp = enemytemplate.XpReward + Rng.Next(0,3);
           int gold = enemytemplate.GoldReward + Rng.Next(0,3);
           
           return new Enemy(enemytemplate.Name,enemytemplate.Type, hp, attack, defence, xp, gold);
              
        }
    } 
    static void InitEnemyTemplates()
    {
        enemies.Clear();
        enemies.Add(new Enemy("Beast", "Vildsvin", 18, 4, 1 ,6, 4 ));
        enemies.Add(new Enemy("Undead", "Skelett", 20, 5, 2, 7, 5));
        enemies.Add(new Enemy("Bandit","Skelett", 20, 5,2,7,5));
        enemies.Add(new Enemy("Slime", "Geleslem",14,3,0,5,3));
    }

    static int UseClassSpecial(int enemyDef, bool vsBoss)
    {
        string type = player.Type.Trim();
        int specialDamage; 

        // Hantering av specialförmågor
        if (type == "Warrior")
        {
            // Heavy Strike: hög skada men självskada
            Console.WriteLine("Warrior använder Heavy Strike!");
            specialDamage = Math.Max(2, player.Attack + 3 - enemyDef);
            ApplyDamageToPlayer(2); // självskada
        }
        else if (type == "Mage")
        {
            // Fireball: stor skada, kostar guld
            int gold = player.Gold;
          
            if (gold >= 3)
            {
                Console.WriteLine("Mage kastar Fireball!");
                player.Gold = gold - 3;
                specialDamage = Math.Max(3, player.Attack + 5 - (enemyDef / 2));
            }
            else
            {
                Console.WriteLine("Inte tillräckligt med guld för att kasta Fireball (kostar 3).");
                specialDamage = 0;
            }
        }
        else if (type == "Rogue")
        {
            // Backstab: chans att ignorera försvar, hög risk/hög belöning
            if (Rng.NextDouble() < 0.5)
            {
                Console.WriteLine("Rogue utför en lyckad Backstab!");
                specialDamage = Math.Max(4, player.Attack + 6);
            }
            else
            {
                Console.WriteLine("Backstab misslyckades!");
                specialDamage = 1;
            }
        }
        else
        {
            specialDamage = 0;
        }

        // Dämpa skada mot bossen
        if (vsBoss)
        {
            specialDamage = (int)Math.Round(specialDamage * 0.8);
        }

        return Math.Max(0, specialDamage);
    }

    static int CalculateEnemyDamage(int enemyAttack)
    {
        int defence = player.Defence;
        //int def = ParseInt(Player[5], 0);
        int roll = Rng.Next(0, 3);
        
        int damage = Math.Max(1, enemyAttack - (defence / 2)) + roll;

        // Liten chans till "glancing blow" (minskad skada)
        if (Rng.NextDouble() < 0.1) damage = Math.Max(1, damage - 2);

        return damage;
    }
    static void ApplyDamageToPlayer(int damage)
    {
        int health = player.Health;
       // int hp = ParseInt(Player[2], 0);
        health -= Math.Max(0, damage);
        player.Health = Math.Max(0, health);
    }
    static void AddPlayerXp(int amount)
    { 
        int xp = Math.Max(0, amount);
        //int xp = ParseInt(Player[7], 0) + Math.Max(0, amount);
       // Player[7] = xp.ToString();
       player.Xp += xp;
        MaybeLevelUp();
    }

    static void AddPlayerGold(int amount)
    { 
        int gold = Math.Max(0, amount);
        player.Gold  += gold;
    }

    static void MaybeLevelUp()
    {
        // Nivåtrösklar
        int xp = player.Xp;
       // int xp = ParseInt(Player[7], 0);
       int level = player.Level;
       // int level = ParseInt(Player[8], 1);
        int nextThreshold = level == 1 ? 10 : (level == 2 ? 25 : (level == 3 ? 45 : level * 20));

        if (xp >= nextThreshold)
        {
            player.Level = level + 1;
            //Player[8] = (level + 1).ToString();

            // Uppgradering baserad på karaktärsklass
             string type  = player.Type.Trim();
           // string cls = Player[1] ?? "Warrior";
            int maxhp = player.Maxhealth;
           // int maxhp = ParseInt(Player[3], 1);
            //int atk = ParseInt(Player[4], 1);
            int attack = player.Attack;
            int defence = player.Defence;
           // int def = ParseInt(Player[5], 0);

            switch (type.Trim())
            {
                case "Warrior":
                    maxhp += 6; attack += 2; defence += 2;
                    break;
                case "Mage":
                    maxhp += 4; attack += 4; defence += 1;
                    break;
                case "Rogue":
                    maxhp += 5; attack += 3; defence += 1;
                    break;
                default:
                    maxhp += 4; attack += 3; defence += 1;
                    break;
            }
            player.Maxhealth = maxhp;
           // Player[3] = maxhp.ToString();
           player.Attack = attack;
           // Player[4] = attack.ToString();
           player.Defence = defence;
           // Player[5] = defence.ToString();
           player.Health = player.Maxhealth;// full heal vid level up
            //Player[2] = maxhp.ToString(); 

            Console.WriteLine($"Du når nivå {level + 1}! Värden ökade och HP återställd.");
        }
    }

    static void MaybeDropLoot(string enemyName)
    {
        // Enkel loot-regel
        if (Rng.NextDouble() < 0.35)
        {
            string item = "Minor Gem";
            if (enemyName.Contains("Urdraken")) item = "Dragon Scale";

          // var inventory = (Player[10] ?? "").Trim();
         // var inventory = player.Inventory;
          //if (inventory.Contains(item)) ; // behövs kontroll av väskan ?
          // if (string.IsNullOrEmpty(inventory)) ;
         // else 
            player.Inventory.Add(item);
           
            //else Player[10] = inventory + ";" + item;

            Console.WriteLine($"Föremål hittat: {item} (lagt i din väska)");
        }
    }

    // ======= Rumshändelser =======
    static bool DoTreasure()
    {
        Console.WriteLine("Du hittar en gammal kista...");
        if (Rng.NextDouble() < 0.5)
        {
            int gold = Rng.Next(8, 15);
            AddPlayerGold(gold);
            Console.WriteLine($"Kistan innehåller {gold} guld!");
        }
        else
        {
            var items = new[] { "Iron Dagger", "Oak Staff", "Leather Vest", "Healing Herb" };
            string found = items[Rng.Next(items.Length)];
            //var inventory = player.Inventory;
          //  var inv = (Player[10] ?? "").Trim();
            //Player[10] = string.IsNullOrEmpty(inv) ? found : (inv + ";" + found);
            player.Inventory.Add(found);
            Console.WriteLine($"Du plockar upp: {found}");
        }
        return true;
    } 
    static bool DoShop()
    {
        Console.WriteLine("En vandrande köpman erbjuder sina varor:");
        while (true)
        {
            Console.WriteLine($"Guld: {player.Gold} | Drycker: {player.Potions}");
            Console.WriteLine("1) Köp dryck (10 guld)");
            Console.WriteLine("2) Köp vapen (+2 ATTACK) (25 guld)");
            Console.WriteLine("3) Köp rustning (+2 DEFENCE) (25 guld)");
            Console.WriteLine("4) Sälj alla 'Minor Gem' (+5 guld/st)");
            Console.WriteLine("5) Lämna butiken");
            Console.Write("Val: ");
            var val = (Console.ReadLine() ?? "").Trim();

            if (val == "1")
            {
               TryBuy( 10, () => player.Potions += 1, "Du köper en dryck");
               //TryBuy(10, () => Player[9] = (ParseInt(Player[9], 0) + 1).ToString(), "Du köper en dryck.");
            }
            else if (val == "2")
            {
                TryBuy(25, () => player.Attack += 2, "Du köper ett bättre vapen");
               // TryBuy(25, () => Player[4] = (ParseInt(Player[4], 0) + 2).ToString(), "Du köper ett bättre vapen.");
            }
            else if (val == "3")
            {
                TryBuy(25, () => player.Defence += 3, "Du köper bättre rustning");
               // TryBuy(25, () => Player[5] = (ParseInt(Player[5], 0) + 2).ToString(), "Du köper bättre rustning.");
            }
            else if (val == "4")
            {
                player.SellMinorGems();
            }
            else if (val == "5")
            {
                Console.WriteLine("Du säger adjö till köpmannen.");
                break;
            }
            else
            {
                Console.WriteLine("Köpmannen förstår inte ditt val.");
            }
        }
        return true;
    }

    static void TryBuy(int  cost, Action apply, string successMsg)
    {
        //int gold = ParseInt(Player[6], 0);
        int gold = player.Gold;
        if (gold >= cost)
        {
            player.Gold = (gold - cost);
            apply();
            Console.WriteLine(successMsg);
        }
        else
        {
            Console.WriteLine("Du har inte råd.");
        }
    }
// ======= Hjälpmetoder =======

    static int ParseInt(string s, int fallback)
    {
        try
        {
            int value = Convert.ToInt32(s);
            return value;
        }
        catch (Exception e)
        {
            return fallback;
        }
    }
}

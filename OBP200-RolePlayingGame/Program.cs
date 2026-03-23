using System.Text;

namespace OBP200_RolePlayingGame;



class Program
{
    // ======= Globalt tillstånd  =======

    // Spelarens "databas": alla värden som strängar
    // index: 0 Name, 1 Class, 2 HP, 3 MaxHP, 4 ATK, 5 DEF, 6 GOLD, 7 XP, 8 LEVEL, 9 POTIONS, 10 INVENTORY (semicolon-sep)
   static string [] Player = new String[11];

   private static Player player;
   
    // Rum: [type, label]
    // types: battle, treasure, shop, rest, boss
    static List<string[]> Rooms = new List<string[]>();
    
    // Fiendemallar: [type, name, HP, ATK, DEF, XPReward, GoldReward]
    static List<string[]> EnemyTemplates = new List<string[]>(); 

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
        string choice = (Console.ReadLine() ?? "").Trim();

        switch (choice)
        {
            case "1": // Warrior: tankig
               /* cls = "Warrior";
                maxhp = 40; hp = 40; atk = 7; def = 5; potions = 2; gold = 15;*/
               player = new Warrior();
               break;
            
            case "2": // Mage: hög damage, låg def
                /*cls = "Mage";
                maxhp = 28; hp = 28; atk = 10; def = 2; potions = 2; gold = 15;*/
                player = new Mage();
                break;
            
            case "3": // Rogue: krit-chans 
                /*cls = "Rogue";
                maxhp = 32; hp = 32; atk = 8; def = 3; potions = 3; gold = 20;*/
                player = new Rouge();
                break;
            
            default: player = new Warrior();
                /*cls = "Warrior";
                maxhp = 40; hp = 40; atk = 7; def = 5; potions = 2; gold = 15;*/
                break;
            
        }
       /* string cls = player.Type;
        int hp = player.Health;
        int maxhp = player.Maxhealth;
        int atk = player.Attack;
        int def = player.Defence;
        int gold = player.Gold;
        int xp = player.XP;
        int level = player.Level;
        int potions = player.Potions;*/

        /*// Fyll player-array
        Player[0] = name;
       // name = player.Name;
        Player[1] = cls;
        Player[2] = hp.ToString();
        Player[3] = maxhp.ToString();
        Player[4] = atk.ToString();
        Player[5] = def.ToString();
        Player[6] = gold.ToString();
        Player[7] = "0";   // XP
        Player[8] = "1";   // LEVEL
        Player[9] = potions.ToString();
        Player[10] = "Wooden Sword;Cloth Armor"; // inventory som semicolon-separerad sträng*/
        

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
            
            if (player.IsPlayerDead())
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
        Console.WriteLine($"En {enemy[1]} dyker upp! (HP {enemy[2]}, ATK {enemy[3]}, DEF {enemy[4]})");

        int enemyHealth = ParseInt(enemy[2], 10);
        int enemyAttack = ParseInt(enemy[3], 3);
        int enemyDefence = ParseInt(enemy[4], 0);

        while (enemyHealth > 0 && !player.IsPlayerDead())
        {
            Console.WriteLine();
            player.ShowStatusPlayer(); 
            Console.WriteLine($"Fiende: {enemy[1]} HP={enemyHealth}");
            Console.WriteLine("[A] Attack   [X] Special   [P] Dryck   [R] Fly");
            if (isBoss) Console.WriteLine("(Du kan inte fly från en boss!)");
            Console.Write("Val: ");

            var cmd  = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

            if (cmd == "A")
            {
                int damage = player.CalculatePlayerDamage(enemyDefence); 
                enemyHealth -= damage;
                Console.WriteLine($"Du slog {enemy[1]} för {damage} skada.");
            }
            else if (cmd == "X")
            {
                int special = UseClassSpecial(enemyDefence, isBoss);
                enemyHealth -= special;
                Console.WriteLine($"Special! {enemy[1]} tar {special} skada.");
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
            Console.WriteLine($"{enemy[1]} anfaller och gör {enemyDamage} skada!");
        }

        if (player.IsPlayerDead())
        {
            return false; // avsluta äventyr
        }

        // Vinstrapporter, XP, guld, loot
        int xpReward = player.XP;
        //int xpReward = ParseInt(enemy[5], 5);
        int goldReward = player.Gold;
       // int goldReward = ParseInt(enemy[6], 3);

        AddPlayerXp(xpReward);
        AddPlayerGold(goldReward);

        Console.WriteLine($"Seger! +{xpReward} XP, +{goldReward} guld.");
        MaybeDropLoot(enemy[1]);

        return true;
    }

    static string[] GenerateEnemy(bool isBoss)
    {
        if (isBoss)
        {
            // Boss-mall
            return new[] { "boss", "Urdraken", "55", "9", "4", "30", "50" };
        }
        else
        {
            // Slumpa bland templates
            var template = EnemyTemplates[Rng.Next(EnemyTemplates.Count)];
            
            // Slmumpmässig justering av stats
            int hp = ParseInt(template[2], 10) + Rng.Next(-1, 3);
            int atk = ParseInt(template[3], 3) + Rng.Next(0, 2);
            int def = ParseInt(template[4], 0) + Rng.Next(0, 2);
            int xp = ParseInt(template[5], 4) + Rng.Next(0, 3);
            int gold = ParseInt(template[6], 2) + Rng.Next(0, 3);
            return new[] { template[0], template[1], hp.ToString(), atk.ToString(), def.ToString(), xp.ToString(), gold.ToString() };
        }
    }

    static void InitEnemyTemplates()
    {
        EnemyTemplates.Clear();
        EnemyTemplates.Add(new[] { "beast", "Vildsvin", "18", "4", "1", "6", "4" });
        EnemyTemplates.Add(new[] { "undead", "Skelett", "20", "5", "2", "7", "5" });
        EnemyTemplates.Add(new[] { "bandit", "Bandit", "16", "6", "1", "8", "6" });
        EnemyTemplates.Add(new[] { "slime", "Geléslem", "14", "3", "0", "5", "3" });
    }

   /* static int CalculatePlayerDamage(Player player,  int enemyDef)
    { 
        int attack = player.Attack;
       // int atk = ParseInt(Player[4], 5);
        //string cls = Player[1] ?? "Warrior";
        string cls = player.Type;
        

        // Beräkna grundskada
        
        int baseDmg = Math.Max(1, attack - (enemyDef / 2)); // atk innan 
        int roll = Rng.Next(0, 3); // liten variation
        

        switch (player.Type.Trim())
        {
            case  "Warrior":
                baseDmg += 1; // warrior buff
                break;
            case "Mage":
                baseDmg += 2; // mage buff
                break;
            case "Rogue":
                baseDmg += (Rng.NextDouble() < 0.2) ? 4 : 0; // rogue crit-chans
                break;
            default:
                baseDmg += 0;
                break;
        }

        return Math.Max(1, baseDmg + roll);
    }*/

    static int UseClassSpecial(int enemyDef, bool vsBoss)
    {
        string type = player.Type.Trim(); // trim saknades??
        //string type = Player[1] ?? "Warrior";
        int specialDamage = 0;

        // Hantering av specialförmågor
        if (type == "Warrior")
        {
            // Heavy Strike: hög skada men självskada
            Console.WriteLine("Warrior använder Heavy Strike!");
            int attack = player.Attack;
            //int attack = ParseInt(Player[4], 5);
            specialDamage = Math.Max(2, attack + 3 - enemyDef);
            ApplyDamageToPlayer(2); // självskada
        }
        else if (type == "Mage")
        {
            // Fireball: stor skada, kostar guld
            int gold = player.Gold;
           // int gold = ParseInt(Player[6], 0);
            if (gold >= 3)
            {
                Console.WriteLine("Mage kastar Fireball!");
                //Player[6] = (gold - 3).ToString();
                player.Gold = gold - 3;
               // int attack = ParseInt(Player[4], 5);
               int attack = player.Attack;
                specialDamage = Math.Max(3, attack + 5 - (enemyDef / 2));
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
                int attack = player.Attack;
                //int attack = ParseInt(Player[4], 5);
                specialDamage = Math.Max(4, attack + 6);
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

    /*static void UsePotion()
    {
        int potion = player.Potions;
        //int potion = ParseInt(Player[9], 0);
        if (potion <= 0)
        {
            Console.WriteLine("Du har inga drycker kvar.");
            return;
        }

        int hp = player.Health;
        // int hp = ParseInt(Player[2], 0);
        int maxhp = player.Maxhealth;
        //int maxhp = ParseInt(Player[3], 1);

        // Helning av spelaren
        int heal = 12;
        // Math.Min för att inte överstiga maxhp
       // int newHp
         //int newHealth = Math.Min(maxhp, hp + heal);
        player.Health = Math.Min(maxhp, hp + heal);
       // Player[2] = newHp.ToString();
         player.Potions -= 1;
        //Player[9] = (potion - 1).ToString();

        Console.WriteLine($"Du dricker en dryck och återfår { player.Health - hp} HP.");
    }*/

    /*static bool TryRunAway()
    {
        // Flyktschans baserad på karaktärsklass
        string type = player.Type;
        //string type = Player[1] ?? "Warrior";
        double chance = 0.25;
        if (type == "Rogue") chance = 0.5;
        if (type == "Mage") chance = 0.35;
        return Rng.NextDouble() < chance;
    }*/

   /*static bool IsPlayerDead()
   {
       return player.Health <= 0;
       //return ParseInt(Player[2], 0) <= 0; lägga i player?
   }*/

    static void AddPlayerXp(int  amount)
    { 
        int xp = Math.Max(0, amount);
        //int xp = ParseInt(Player[7], 0) + Math.Max(0, amount);
       // Player[7] = xp.ToString();
       player.XP += xp;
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
        int xp = player.XP;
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

            switch (type)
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
                SellMinorGems();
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

    static void SellMinorGems()
    {
       // var inventory = player.Inventory;
        var inventory = (Player[10] ?? "");
        if (string.IsNullOrWhiteSpace(inventory))
        {
            Console.WriteLine("Du har inga föremål att sälja.");
            return;
        }

        var items = inventory.Split(';').Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
        int count = items.Count(x => x == "Minor Gem");
        if (count == 0)
        {
            Console.WriteLine("Inga 'Minor Gem' i väskan.");
            return;
        }

        items = items.Where(x => x != "Minor Gem").ToList();
        Player[10] = items.Count == 0 ? "" : string.Join(";", items);

        AddPlayerGold(count * 5);
        Console.WriteLine($"Du säljer {count} st Minor Gem för {count * 5} guld.");
    }

    /*static bool DoRest()
    {
        Console.WriteLine("Du slår läger och vilar.");
        int maxhp = ParseInt(Player[3], 1);
        Player[2] = maxhp.ToString();
        Console.WriteLine("HP återställt till max.");
        return true;
    }*/

    // ======= Status =======

   /* static void ShowStatus()
    {
        Console.WriteLine($"[{Player[0]} | {Player[1]}]  HP {Player[2]}/{Player[3]}  ATK {Player[4]}  DEF {Player[5]}  LVL {Player[8]}  XP {Player[7]}  Guld {Player[6]}  Drycker {Player[9]}");
        var inv = (Player[10] ?? "");
        if (!string.IsNullOrWhiteSpace(inv))
        {
            Console.WriteLine($"Väska: {inv}");
        }
    }*/
    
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

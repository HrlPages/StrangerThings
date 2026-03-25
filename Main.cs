using System; // basic

using System.Collections.Generic;

class GameController
{
    static Random rand = new Random();

    static void Main(string[] args)
    {
        Console.WriteLine("Enter your player name:");
        string playerName = Console.ReadLine();

        Player player = new Player(playerName);

        Console.WriteLine("\n🌌 Your journey into the unknown begins...\n");

        // Play Levels
        PlayLevel(player, new Level(1));

        if (player.Sanity > 0)
        {
            PlayLevel(player, new Level(2));
        }

        // End Game
        if (player.Sanity > 0)
        {
            Console.WriteLine("\n🏆 You conquered all horrors and survived!");
        }
        else
        {
            Console.WriteLine("\n💀 You were consumed by the darkness...");
        }
    }

    static void PlayLevel(Player player, Level level)
    {
        level.StartLevel();

        // STORY INTRO
        if (level.GetLevelNumber() == 1)
        {
            Console.WriteLine("\n📖 The last thing you remember was a grandfather clock chiming...");
            Console.WriteLine("You stand in a twisted forest under a purple sky.");

            Console.WriteLine("\nChoose your action:");
            Console.WriteLine("[1] Search the rusted van");
            Console.WriteLine("[2] Follow the black slime");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine("You found a Medicine!");
                player.AddItem("Sanity Potion");
            }
            else
            {
                Console.WriteLine("Your mind fractures... SP -10");
                player.Sanity -= 10;
            }

            // FORCE DEMOGORGON
            Enemy enemy = new Demogorgon();
            Battle(player, enemy);

            if (player.Sanity <= 0) return;

            Console.WriteLine("\n🌑 The sky darkens...");
            Enemy boss = new MindFlayer();
            Battle(player, boss);
        }

        else if (level.GetLevelNumber() == 2)
        {
            Console.WriteLine("\n📖 You enter the Upside Realm...");
            Console.WriteLine("Gravity feels wrong. Vines move beneath your feet.");

            Console.WriteLine("\nChoose your action:");
            Console.WriteLine("[1] Enter the Creel House");
            Console.WriteLine("[2] Stay in the shadows");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine("Memories crush your mind... SP -15");
                player.Sanity -= 15;
            }
            else
            {
                Console.WriteLine("You avoid danger, but something watches you...");
            }

            // SHADOW GUARDS
            Battle(player, new ShadowGuard("Your deepest fear"));
            if (player.Sanity <= 0)
            {
                Console.WriteLine("\n💀 You are lost in the realm forever...");
                return;
            }

            // FINAL BOSS
            Console.WriteLine("\n👁️ You enter the attic...");
            Enemy vecna = new Vecna();
            Battle(player, vecna);

            // ENDINGS
            if (player.Sanity > 0 && vecna is Vecna v && !v.IsAlive())
            {
                Console.WriteLine("\n🏆 Vecna is defeated!");
                Console.WriteLine("You wake up. It's over.");
            }
            else if (player.Sanity <= 0)
            {
                Console.WriteLine("\n💀 Your mind is gone. You become part of the realm...");
            }
        }
    }

    static void Battle(Player player, Enemy enemy)
    {
        Console.WriteLine("\n🎬 " + enemy.GetName() + " appears...");
        
        Console.WriteLine("\n⚔️ Battle Start!");

        // Special intro for boss
        if (enemy is Vecna vecna)
        {
            Console.WriteLine("\n👁️ Vecna has entered the battle...");
            vecna.GrandfatherClockSequence();
        }

        while (enemy.IsAlive() && player.Sanity > 0)
        {
            int choice = player.ChooseAction();

            switch (choice)
            {
                case 1:
                    player.Attack(enemy);
                    break;

                case 2:
                    player.SpecialAbility();
                    break;

                case 3:
                    player.UseItem();
                    break;

                case 4:
                    player.ShowStatus();
                    continue;

                case 5:
                    player.ShowInventory();
                    continue;

                default:
                    Console.WriteLine("Invalid choice!");
                    continue;
            }

            // Enemy Turn
            if (enemy.IsAlive())
            {
                Console.WriteLine("\n👿 Enemy's turn!");

                int damage;

                // Boss logic
                if (enemy is Vecna boss)
                {
                    if (rand.Next(100) < 50)
                    {
                        damage = boss.SpecialAttack();
                    }
                    else
                    {
                        damage = boss.Attack();
                    }

                    // Extra psychological attack
                    int sp = player.Sanity;
                    int hp = player.Sanity;

                    boss.PsychologicalAttack(ref sp, ref hp);

                    // update player after modification
                    player.Sanity = sp;
                }
                else
                {
                    // Normal enemies
                    if (rand.Next(100) < 30)
                    {
                        damage = enemy.SpecialAttack();
                    }
                    else
                    {
                        damage = enemy.Attack();
                    }
                }

                player.TakeSanityDamage(damage);
            }
        }

        if (!enemy.IsAlive())
        {
            Console.WriteLine("\n✅ Enemy defeated: " + enemy.GetName());

            // Boss victory scene
            if (enemy is Vecna boss)
            {
                boss.VictorySequence();
            }
        }
    }

    static void GiveRandomReward(Player player)
    {
        Console.WriteLine("\n🎁 You found an item!");

        string[] rewards = { "Health Potion", "Sanity Potion" };
        string item = rewards[rand.Next(rewards.Length)];

        player.AddItem(item);
    }
}}

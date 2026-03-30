using System;
using System.Collections.Generic;

namespace vecna
{
    public class Level
    {
        private int levelNumber;
        private string levelName = "";
        private List<Enemy> enemies;
        private bool isCompleted;
        private string levelDescription = "";

        public Level(int levelNum)
        {
            levelNumber = levelNum;
            enemies = new List<Enemy>();
            isCompleted = false;

            if (levelNumber == 1)
            {
                levelName = "Abandoned Woods";
                levelDescription = "A forest where trees look like skeletal fingers reaching for a bruised sky.";
                InitializeLevel1Enemies();
            }
            else if (levelNumber == 2)
            {
                levelName = "The Upside Realm";
                levelDescription = "Gravity feels wrong. The world bends and whispers.";
                InitializeLevel2Enemies();
            }
        }

        private void InitializeLevel1Enemies()
        {
            enemies.Add(new Demogorgon());
            enemies.Add(new ShadowGuard("Fear of the dark"));
        }

        private void InitializeLevel2Enemies()
        {
            enemies.Add(new ShadowGuard("Fear of losing yourself"));
            enemies.Add(new ShadowGuard("Fear of being trapped"));
            enemies.Add(new MindFlayer());
            enemies.Add(new Vecna());
        }

        public void StartLevel()
        {
            Console.WriteLine("\n╔════════════════════════════╗");
            Console.WriteLine("║         LEVEL " + levelNumber + "          ║");
            Console.WriteLine("║   " + levelName.ToUpper() + "   ║");
            Console.WriteLine("╚════════════════════════════╝");

            Console.WriteLine("\n" + levelDescription);
            Console.WriteLine("\nPress ENTER to begin...");
            Console.ReadLine();
        }

        public Enemy? SpawnEnemy()
        {
            if (enemies.Count == 0) return null;

            Enemy enemy = enemies[0];
            enemies.RemoveAt(0);
            return enemy;
        }

        public bool HasEnemiesRemaining()
        {
            return enemies.Count > 0;
        }

        public void CompleteLevel(Player player)
        {
            isCompleted = true;

            Console.WriteLine("\n✔ You have completed " + levelName + "!");

            GiveLevelReward(player);
        }

        private void GiveLevelReward(Player player)
        {
            Console.WriteLine("\n🎁 Level Completion Reward!");

            if (levelNumber == 1)
            {
                Console.WriteLine("You received: Med Kit + Iron Sword");
                player.AddItem(new MedKit());
                player.AddItem(new IronSword());
            }
        }

        public void RunLevel(Player player)
        {
            StartLevel();

            if (levelNumber == 1)
            {
                Console.WriteLine("\n📖 A clock chimes in your memory...");
                Console.WriteLine("You wake inside a twisted forest.");

                Console.WriteLine("\n[1] Search abandoned van");
                Console.WriteLine("[2] Follow black slime");

                string choice = Console.ReadLine()?? "";

                Console.WriteLine("");

                if (choice == "1")
                {
                    Console.WriteLine("You found items!");

                    player.AddItem(new SanityPotion());
                    player.AddItem(new Knife());
                }
                else
                {
                    Console.WriteLine("Your mind fractures... -10 Sanity");
                    player.Sanity -= 10;
                }

                BattleAllEnemies(player);
                if (player.Sanity <= 0) return;
            }

            else if (levelNumber == 2)
            {
                Console.WriteLine("\n📖 The Upside Realm consumes you...");
                Console.WriteLine("Nothing feels real anymore.");

                Console.WriteLine("\n[1] Enter Creel House");
                Console.WriteLine("[2] Stay in shadows");

                string choice = Console.ReadLine() ?? "";
                if (choice == "1")
                {
                    Console.WriteLine("Memories attack your mind... -15 Sanity");
                    player.Sanity -= 15;
                }

                BattleAllEnemies(player);
                if (player.Sanity <= 0) return;
            }

            CompleteLevel(player);
        }

        private void BattleAllEnemies(Player player)
        {
            while (HasEnemiesRemaining() && player.Sanity > 0)
            {
                Enemy? enemy = SpawnEnemy();

                if (enemy == null) return;

                Console.WriteLine("\n🎬 " + enemy.GetName() + " appears...");
                enemy.DisplayInfo();

                GameController.Battle(player, enemy);
            }
        }
    }
}
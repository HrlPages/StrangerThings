using System; 
using System.Collections.Generic;

namespace vecna
{
    public class Level
    {
        private int levelNumber;
        private string levelName;
        private List<Enemy> enemies;
        private bool isCompleted;
        private string levelDescription;
        
        public Level(int levelNum)
        {
            levelNumber = levelNum;
            enemies = new List<Enemy>();
            isCompleted = false;
            
            if (levelNumber == 1)
            {
                levelName = "Abandoned Woods";
                levelDescription = "A forest where trees look like skeletal fingers reaching for a bruised, purple sky.";
                InitializeLevel1Enemies();
            }
            else if (levelNumber == 2)
            {
                levelName = "The Upside Realm";
                levelDescription = "The core of the nightmare. Gravity feels wrong, and vines move like snakes under your feet.";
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
            enemies.Add(new Vecna()); // Final boss
        }
        
        public int GetLevelNumber()
        {
            return levelNumber;
        }
        
        public string GetLevelName()
        {
            return levelName;
        }
        
        public string GetLevelDescription()
        {
            return levelDescription;
        }
        
        public bool IsCompleted()
        {
            return isCompleted;
        }
        
        public int GetRemainingEnemies()
        {
            return enemies.Count;
        }
        
        public void StartLevel()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════╗");
            Console.WriteLine("║              LEVEL " + levelNumber + "                      ║");
            Console.WriteLine("║         " + levelName.ToUpper() + "         ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");
            Console.WriteLine("\n" + levelDescription);
            Console.WriteLine("\nPress any key to begin...");
            Console.ReadLine();
        }
        
        public Enemy SpawnEnemy()
        {
            if (enemies.Count > 0)
            {
                Enemy currentEnemy = enemies[0];
                enemies.RemoveAt(0);
                return currentEnemy;
            }
            return null;
        }
        
        public bool HasEnemiesRemaining()
        {
            return enemies.Count > 0;
        }
        
        public void CompleteLevel()
        {
            isCompleted = true;
            Console.WriteLine("\n You have completed " + levelName + "! ");
        }
        
        public void ShowLevelProgress()
        {
            Console.WriteLine("\n=== Level Progress ===");
            Console.WriteLine("Level: " + levelNumber + " - " + levelName);
            Console.WriteLine("Enemies remaining: " + enemies.Count);
            Console.WriteLine("Status: " + (isCompleted ? "COMPLETED ✓" : "IN PROGRESS"));
            Console.WriteLine("======================");
        }

        public void RunLevel(Player player)
        {
            StartLevel();

            if (levelNumber == 1)
            {
                Console.WriteLine("\n📖 The last thing you remember was a grandfather clock chiming...");
                Console.WriteLine("You stand in a twisted forest under a purple sky.");

                Console.WriteLine("\nChoose your action:");
                Console.WriteLine("[1] Search the rusted van");
                Console.WriteLine("[2] Follow the black slime");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.WriteLine("You found a Medicine and Knife!");
                    player.AddItem("Sanity Potion");
                    player.AddItem("Knife");
                }
                else
                {
                    Console.WriteLine("Your mind fractures... SP -10");
                    player.Sanity -= 10;
                }

                // Level enemies
                BattleAllEnemies(player);

                if (player.Sanity <= 0) return;
            }

            else if (levelNumber == 2)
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

                BattleAllEnemies(player);

                if (player.Sanity <= 0) return;
            }

            CompleteLevel();
        }

        private void BattleAllEnemies(Player player)
        {
            while (HasEnemiesRemaining() && player.Sanity > 0)
            {
                Enemy enemy = SpawnEnemy();

                Console.WriteLine("\n🎬 " + enemy.GetName() + " appears...");

                enemy.DisplayInfo(); 

                GameController.Battle(player, enemy);
            }
        }
    }
}
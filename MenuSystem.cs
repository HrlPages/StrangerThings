using System;

namespace vecna
{
    public class MenuSystem
    {
        static Difficulty currentDifficulty;  // Difficulty file
        static Level currentLevel;       // LevelSystem file

        public void ShowMainMenu()
        {
            while (true) // 🔁 keeps program running
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════════════════╗");
                Console.WriteLine("║                                        ║");
                Console.WriteLine("║           THE UPSIDE REALM             ║");
                Console.WriteLine("║                                        ║");
                Console.WriteLine("║         Enter the nightmare...         ║");
                Console.WriteLine("║                                        ║");
                Console.WriteLine("╠════════════════════════════════════════╣");
                Console.WriteLine("║                                        ║");
                Console.WriteLine("║    [1] Start Game                      ║");
                Console.WriteLine("║    [2] Instructions                    ║");
                Console.WriteLine("║    [3] Exit                            ║");
                Console.WriteLine("║                                        ║");
                Console.WriteLine("╚════════════════════════════════════════╝");
                Console.Write("\n> ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    ShowDifficultyMenu();
                }
                else if (choice == "2")
                {
                    ShowInstructions();
                }
                else if (choice == "3")
                {
                    Console.WriteLine("\nSee you again!");
                    break; // exit loop → program ends properly
                }
                else
                {
                    Console.WriteLine("Invalid choice!");
                    Console.ReadKey();
                }
            }
        }
        
        public void ShowInstructions()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║              INSTRUCTIONS              ║");
            Console.WriteLine("╠════════════════════════════════════════╣");
            Console.WriteLine("║                                        ║");
            Console.WriteLine("║  HP = HEALTH POINTS                    ║");
            Console.WriteLine("║     • Reaches 0 → Physical death       ║");
            Console.WriteLine("║                                        ║");
            Console.WriteLine("║  SP = SANITY POINTS                    ║");
            Console.WriteLine("║     • Reaches 0 → Mind is lost         ║");
            Console.WriteLine("║                                        ║");
            Console.WriteLine("║  Make your choices to survive...       ║");
            Console.WriteLine("║  Keep both stats above 0 to win.       ║");
            Console.WriteLine("║                                        ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine("\nPress any key to return to main menu...");
            Console.ReadKey();
            Console.ReadLine();
        }
        
        public void ShowDifficultyMenu()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║           SELECT DIFFICULTY            ║");
            Console.WriteLine("╠════════════════════════════════════════╣");
            Console.WriteLine("║                                        ║");
            Console.WriteLine("║    [1] EASY                            ║");
            Console.WriteLine("║        Lower enemy damage              ║");
            Console.WriteLine("║        More rewards                    ║");
            Console.WriteLine("║                                        ║");
            Console.WriteLine("║    [2] NORMAL                          ║");
            Console.WriteLine("║        Balanced experience             ║");
            Console.WriteLine("║                                        ║");
            Console.WriteLine("║    [3] HARD                            ║");
            Console.WriteLine("║        Stronger enemies                ║");
            Console.WriteLine("║        Less rewards                    ║");
            Console.WriteLine("║                                        ║");
            Console.WriteLine("║    [4] NIGHTMARE                       ║");
            Console.WriteLine("║        Only for the fearless           ║");
            Console.WriteLine("║                                        ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.Write("\n> ");
            
            string difficultyChoice = Console.ReadLine();

            // Difficulty.cs
            if (difficultyChoice == "1")
            {
                currentDifficulty = new Difficulty("Easy");
            }
            else if (difficultyChoice == "2")
            {
                currentDifficulty = new Difficulty("Normal");
            }
            else if (difficultyChoice == "3")
            {
                currentDifficulty = new Difficulty("Hard");
            }
            else if (difficultyChoice == "4")
            {
                currentDifficulty = new Difficulty("Nightmare");
            }

            currentDifficulty = new Difficulty("Easy"); // example
            GameController.CurrentDifficulty = currentDifficulty;

            StartGame();
        }

        public void StartGame()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║           GAME STARTING...             ║");
            Console.WriteLine("╚════════════════════════════════════════╝");

            Console.Write("\nEnter your player name: ");
            string name = Console.ReadLine();

            Player player = new Player(name);

            Console.WriteLine($"\nDifficulty: {currentDifficulty.GetDifficultyLevel()}");

            Console.WriteLine("\n🌌 Your journey begins...\n");

            // LEVEL 1
            Level level1 = new Level(1);
            level1.RunLevel(player);

            if (player.Sanity > 0)
            {
                Level level2 = new Level(2);
                level2.RunLevel(player);
            }

            Console.WriteLine(player.Sanity > 0
                ? "\n🏆 You conquered all horrors and survived!"
                : "\n💀 You were consumed by the darkness...");

            Console.WriteLine("\nPress any key to return to main menu...");
            Console.ReadKey();
            ShowMainMenu();
        }
    }
}
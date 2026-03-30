using System;

namespace vecna
{
    public class MenuSystem
    {
        static Level currentLevel = null!;   

        public void StartGame()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║           GAME STARTING...             ║");
            Console.WriteLine("╚════════════════════════════════════════╝");

            Player player = ChooseCharacter();

            Console.WriteLine($"\nDifficulty: {GameController.CurrentDifficulty.GetDifficultyLevel()}");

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

        public void ShowMainMenu()
        {
            while (true)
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

                string choice = Console.ReadLine()?? "";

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
                    Console.WriteLine("\nSee you again! Thank you for playing.");
                    break;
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

            string choice = Console.ReadLine()?? "";

            switch (choice)
            {
                case "1":
                    GameController.CurrentDifficulty = new Difficulty("Easy");
                    break;

                case "2":
                    GameController.CurrentDifficulty = new Difficulty("Normal");
                    break;

                case "3":
                    GameController.CurrentDifficulty = new Difficulty("Hard");
                    break;

                case "4":
                    GameController.CurrentDifficulty = new Difficulty("Nightmare");
                    break;

                default:
                    GameController.CurrentDifficulty = new Difficulty("Normal");
                    break;
            }

            Console.WriteLine("\nDifficulty set to: " +
                GameController.CurrentDifficulty.GetDifficultyLevel());

            GameController.CurrentDifficulty.ShowDifficultyInfo();
            Console.WriteLine(GameController.CurrentDifficulty.GetDifficultyWarning());

            Console.WriteLine("\nPress any key to start...");
            Console.ReadKey();

            StartGame();
        }

        public static Player ChooseCharacter()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════════════════╗");
                Console.WriteLine("║         CHOOSE YOUR CHARACTER          ║");
                Console.WriteLine("╠════════════════════════════════════════╣");
                Console.WriteLine("║ [1] Eleven                            ║");
                Console.WriteLine("║     • High psychic damage             ║");
                Console.WriteLine("║                                        ║");
                Console.WriteLine("║ [2] Will                              ║");
                Console.WriteLine("║     • Balanced & strong sanity        ║");
                Console.WriteLine("║                                        ║");
                Console.WriteLine("║ [3] Mike                              ║");
                Console.WriteLine("║     • Smart & tactical                ║");
                Console.WriteLine("╚════════════════════════════════════════╝");
                Console.Write("\n> ");

                string choice = Console.ReadLine()?? "";

                switch (choice)
                {
                    case "1":
                        return new Eleven("Eleven");

                    case "2":
                        return new Will("Will");

                    case "3":
                        return new Mike("Mike");

                    default:
                        Console.WriteLine("\nInvalid choice! Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
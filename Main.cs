using System; 

using System.Collections.Generic;

namespace vecna
{
    class GameController
    {
        static Random rand = new Random();

        public static Difficulty CurrentDifficulty;

        static void Main(string[] args)
        {
            MenuSystem menu = new MenuSystem();
            menu.ShowMainMenu();
        }

        public static void Battle(Player player, Enemy enemy)
        {
            Console.WriteLine("\n⚔️ Battle Start!");

            if (enemy is Vecna vecna)
            {
                Console.WriteLine("\n👁️ Vecna has entered the battle...");
                vecna.GrandfatherClockSequence();
            }

            while (enemy.IsAlive() && player.Sanity > 0 && player.Health > 0)
            {
                int choice = player.ChooseAction();

                Console.WriteLine("");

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

                if (!enemy.IsAlive()) break;

                Console.WriteLine("\n👿 Enemy's turn!");

                (int health, int sanity) baseDamage =
                    (rand.Next(100) < 30)
                        ? enemy.SpecialAttack()
                        : enemy.Attack();

                // NEW SYSTEM: split damage (health + sanity)
                int finalHealth = GameController.CurrentDifficulty.CalculateEnemyDamage(baseDamage.health);
                int finalSanity = GameController.CurrentDifficulty.CalculateSanityLoss(baseDamage.sanity);

                player.TakeDamage((finalHealth, finalSanity));

            }

            if (!enemy.IsAlive())
            {
                Console.WriteLine("\n✅ Enemy defeated: " + enemy.GetName());

                if (enemy is Vecna boss)
                {
                    boss.VictorySequence();
                }
            }
        }
    }

}
using System;

namespace vecna
{
    class GameController
    {
        static Random rand = new Random();

        public static Difficulty CurrentDifficulty = new Difficulty("Normal");

        static void Main(string[] args)
        {
            MenuSystem menu = new MenuSystem();

            menu.ShowMainMenu();
        }

        // ================= BATTLE SYSTEM =================
        public static void Battle(Player player, Enemy enemy)
        {
            Console.WriteLine("DEBUG DIFFICULTY IN BATTLE: " +
                GameController.CurrentDifficulty.GetDifficultyLevel());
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
                        player.SpecialAbility(enemy);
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

                if (!enemy.IsAlive())
                    break;

                Console.WriteLine("\n👿 Enemy's turn!");

                (int health, int sanity) damage;

                if (rand.Next(100) < 30)
                {
                    damage = enemy.SpecialAttack();
                }
                else
                {
                    damage = enemy.Attack();
                }

                int finalHealth = CurrentDifficulty.CalculateEnemyDamage(damage.health);
                int finalSanity = CurrentDifficulty.CalculateSanityLoss(damage.sanity);

                player.TakeDamage((finalHealth, finalSanity));
            }

            // ================= WIN CONDITION =================
            if (!enemy.IsAlive())
            {
                Console.WriteLine("\n✅ Enemy defeated: " + enemy.GetName());

                if (enemy is Vecna boss)
                {
                    boss.VictorySequence();
                }

                int xpGain = CurrentDifficulty.CalculateExperience(50);
                player.GainXP(xpGain);
            }
        }
    }
}
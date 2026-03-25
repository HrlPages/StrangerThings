using System; 

using System.Collections.Generic;

namespace vecna
{
    class GameController
    {
        static Random rand = new Random();

        static void Main(string[] args)
        {
            Console.WriteLine("Enter your player name:");
            string playerName = Console.ReadLine();

            Player player = new Player(playerName);

            Console.WriteLine("\n🌌 Your journey begins...\n");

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
        }

        public static void Battle(Player player, Enemy enemy)
        {
            Console.WriteLine("\n⚔️ Battle Start!");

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

                if (!enemy.IsAlive()) break;

                Console.WriteLine("\n👿 Enemy's turn!");

                int damage = (rand.Next(100) < 30)
                    ? enemy.SpecialAttack()
                    : enemy.Attack();

                player.TakeSanityDamage(damage);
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
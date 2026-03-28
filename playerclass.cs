using System;

namespace vecna
{
    public class Player
    {
        private string name;
        private int sanity;
        private int xp;
        private int health;
        private int level;
        private int baseattack;
        private Inventory inventory;


        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Health
        {
            get { return health; }
            set
            {
                health = value;
                if (health < 0) health = 0;
                if (health > 100) health = 100;
            }
        }

        public int Sanity
        {
            get { return sanity; }
            set
            {
                sanity = value;
                if (sanity < 0) sanity = 0;
                if (sanity > 100) sanity = 100;
            }
        }

        public int Baseattack
        {
            get { return baseattack; }
            set { baseattack = value; }
        }

        public int XP
        {
            get { return xp; }
            set
            {
                xp = value;
                if (xp >= 100)
                {
                    LevelUp();
                }
            }
        }

        public int Level
        {
            get { return level; }
            set { level = value; }
        }

        public Inventory PlayerInventory
        {
            get { return inventory; }
            set { inventory = value; }
        }

        public Player(string playerName)
        {
            name = playerName;
            sanity = 100;
            health = 100;
            baseattack = 20;
            xp = 0;
            level = 1;

            inventory = new Inventory();

            Console.WriteLine(name + " has joined the adventure!");
        }

        public virtual int ChooseAction()
        {
            Console.WriteLine("\n=== Choose your action ===");
            Console.WriteLine("1. Attack");
            Console.WriteLine("2. Special Ability");
            Console.WriteLine("3. Use Item");
            Console.WriteLine("4. Status");
            Console.WriteLine("5. Inventory");
            Console.Write("Enter choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input!");
                return 0;
            }

            return choice;
        }

        public virtual void UseItem()
        {
            if (inventory == null)
            {
                Console.WriteLine("No inventory available!");
                return;
            }

            inventory.ShowInventory();

            Console.Write("Enter item name: ");
            string itemName = Console.ReadLine();

            inventory.UseItem(itemName, this);
        }

        public virtual void LevelUp()
        {
            level++;
            xp -= 100;

            Console.WriteLine("\n=== LEVEL UP! Now Level " + level + " ===");

            Sanity += 10;
            Baseattack += 5;
        }

        public virtual void Attack(Enemy target)
        {
            int baseDamage = baseattack + (level * 2);

            if (sanity < 50)
            {
                baseDamage -= 5;
                Console.WriteLine("⚠️ Weak mind reduces damage!");
            }

            int finalDamage = GameController.CurrentDifficulty.CalculatePlayerDamage(baseDamage);

            Console.WriteLine(name + " attacks " + target.Name + " for " + finalDamage + " damage!");
            target.TakeDamage(finalDamage);
        }

        public void TakeSanityDamage(int sanityLoss)
        {
            int finalLoss = GameController.CurrentDifficulty.CalculateSanityLoss(sanityLoss);

            Sanity -= finalLoss;

            Console.WriteLine(name + " loses " + finalLoss + " sanity!");

            if (sanity <= 0)
            {
                Console.WriteLine("Game Over!");
            }
        }

        public virtual void SpecialAbility()
        {
            Console.WriteLine(Name + " has no special ability yet!");
        }

        public void GainXP(int xpGain)
        {
            XP += xpGain;
            Console.WriteLine(name + " gained " + xpGain + " XP!");
        }

        public void AddItem(Item item)
        {
            inventory.AddItem(item);
        }

        public void ShowStatus()
        {
            Console.WriteLine("\n=== Player Status ===");
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Level: " + level);
            Console.WriteLine("Sanity: " + sanity);
            Console.WriteLine("XP: " + xp);
        }

        public void ShowInventory()
        {
            inventory?.ShowInventory();
        }
    }
}
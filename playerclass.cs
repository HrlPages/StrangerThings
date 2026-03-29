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

        private Item activeWeapon;
        private int weaponAttackBonus;

        public int Weaponattackbonus
        {
            get {return weaponAttackBonus; }
            set { weaponAttackBonus = value;}

        }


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
            baseattack = 10;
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

        public void SetWeapon(Item weapon, int attackBonus)
        {
            activeWeapon = weapon;
            weaponAttackBonus = attackBonus;

            Console.WriteLine(Name + " is now using " + weapon.Name);
        }

        public virtual void UseItem()
        {
            inventory.ShowInventory();

            Console.WriteLine("Choose item number:");
            Console.Write("> ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input!");
                return;
            }

            inventory.UseItem(choice - 1, this);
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
            int baseDamage = baseattack + weaponAttackBonus + (level * 2);

            if (sanity < 50)
            {
                baseDamage -= 5;
                Console.WriteLine("⚠️ Weak mind reduces damage!");
            }

            int finalDamage = GameController.CurrentDifficulty.CalculatePlayerDamage(baseDamage);

            Console.WriteLine(name + " attacks " + target.Name + " for " + finalDamage + " damage!");
            target.TakeDamage(finalDamage);
        }

        public void TakeDamage((int health, int sanity) dmg)
        {
            int finalHealthDamage = GameController.CurrentDifficulty.CalculatePlayerDamage(dmg.health);
            int finalSanityDamage = GameController.CurrentDifficulty.CalculateSanityLoss(dmg.sanity);

            Health -= finalHealthDamage;
            Sanity -= finalSanityDamage;

            if (finalHealthDamage > 0)
                Console.WriteLine(Name + " loses " + finalHealthDamage + " HP!");

            if (finalSanityDamage > 0)
                Console.WriteLine(Name + " loses " + finalSanityDamage + " Sanity!");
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
            Console.WriteLine("Health: " + health);
            Console.WriteLine("XP: " + xp);
        }

        public void ShowInventory()
        {
            inventory?.ShowInventory();
        }
    }

    public class Eleven : Player
    {
        private int psychicPower;

        public Eleven(string name) : base(name)
        {
            psychicPower = 50;
            Console.WriteLine("🔮 You are Eleven (Psychic)");
        }

        public override void SpecialAbility()
        {
            if (psychicPower >= 25)
            {
                Console.WriteLine(Name + " uses Mind Blast!");
                Console.WriteLine("💥 Deals 60 damage!");
                psychicPower -= 25;
            }
            else
            {
                Console.WriteLine("Not enough psychic power!");
            }
        }

        public override void Attack(Enemy target)
        {
            int damage = Baseattack + Weaponattackbonus + (Level * 2) + (psychicPower / 10);

            Console.WriteLine(Name + " uses psychic attack on " + target.Name);
            Console.WriteLine("Deals " + damage + " damage!");

            target.TakeDamage(damage);
        }
    }

    public class Will : Player
    {
        private int connection;

        public Will(string name) : base(name)
        {
            connection = 40;
            Console.WriteLine("🌌 You are Will (Connected to the Upside Realm)");
        }

        public override void SpecialAbility()
        {
            Console.WriteLine(Name + " senses danger...");
            connection += 10;
            Sanity += 5;
            Console.WriteLine("🔮 Connection increased!");
        }

        public override void Attack(Enemy target)
        {
            int damage = Baseattack + Weaponattackbonus + (Level * 2) + (connection / 10);
            Console.WriteLine(Name + " strikes with instinct for " + damage);
            target.TakeDamage(damage);
        }
    }

    public class Mike : Player
    {
        private int leadership;

        public Mike(string name) : base(name)
        {
            leadership = 30;
            Console.WriteLine("🎯 You are Mike (The Leader)");
        }

        public override void SpecialAbility()
        {
            Console.WriteLine(Name + " motivates himself!");
            leadership += 10;
            Sanity += 10;
            Console.WriteLine("🔥 Leadership increased!");
        }

        public override void Attack(Enemy target)
        {
            int damage = Baseattack + Weaponattackbonus + (Level * 2) + (leadership / 10);
            Console.WriteLine(Name + " attacks strategically for " + damage);
            target.TakeDamage(damage);
        }
    }
}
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

        private Item? activeWeapon;
        private int weaponAttackBonus;

        public int Weaponattackbonus
        {
            get { return weaponAttackBonus; }
            set { weaponAttackBonus = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Health
        {
            get { return health; }
            set { health = Math.Clamp(value, 0, 100); }
        }

        public int Sanity
        {
            get { return sanity; }
            set { sanity = Math.Clamp(value, 0, 100); }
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

                while (xp >= 100)
                {
                    xp -= 100;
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

        // ================= ACTION MENU =================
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

        // ================= WEAPON =================
        public void SetWeapon(Item weapon, int attackBonus)
        {
            activeWeapon = weapon;
            weaponAttackBonus = attackBonus;

            Console.WriteLine(Name + " is now using " + weapon.Name);
            Console.WriteLine("Attack increased!");
        }

        // ================= ITEM =================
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

        // ================= LEVEL UP =================
        public virtual void LevelUp()
        {
            level++;

            Console.WriteLine("\n=== LEVEL UP! Now Level " + level + " ===");

            Sanity += 10;
            Baseattack += 5;
            Health += 10;
        }

        // ================= ATTACK ==========================
        public virtual void Attack(Enemy target)
        {
            int baseDamage = baseattack + weaponAttackBonus + (level * 2);

            int damage = GameController.CurrentDifficulty.CalculatePlayerDamage(baseDamage);

            if (sanity < 50)
            {
                damage -= 5;
                Console.WriteLine("⚠️ Weak mind reduces damage!");
            }

            if (damage < 0) damage = 0;

            Console.WriteLine(name + " attacks " + target.Name + " for " + damage + " damage!");
            target.TakeDamage(damage);
        }

        // ================= DAMAGE =================
        public void TakeDamage((int health, int sanity) dmg)
        {
            Health -= dmg.health;
            Sanity -= dmg.sanity;

            if (dmg.health > 0)
                Console.WriteLine(Name + " loses " + dmg.health + " HP!");

            if (dmg.sanity > 0)
                Console.WriteLine(Name + " loses " + dmg.sanity + " Sanity!");
        }

        // ================= SPECIAL =================
        public virtual void SpecialAbility(Enemy target)
        {
            Console.WriteLine(Name + " has no special ability yet!");
        }

        // ================= XP =================
        public void GainXP(int xpGain)
        {
            XP += xpGain;
            Console.WriteLine(name + " gained " + xpGain + " XP!");
        }

        // ================= ITEM =================
        public void AddItem(Item item)
        {
            inventory.AddItem(item);
        }

        // ================= STATUS =================
        public void ShowStatus()
        {
            Console.WriteLine("\n=== Player Status ===");
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Level: " + level);
            Console.WriteLine("Health: " + health);
            Console.WriteLine("Sanity: " + sanity);
            Console.WriteLine("XP: " + xp);
        }

        //=============Inventory=====================

        public void ShowInventory()
        {
            inventory?.ShowInventory();
        }
    }

    // =========================================================
    // ================= ELEVEN ===============================
    // =========================================================
    public class Eleven : Player
    {
        private int psychicPower;

        public Eleven(string name) : base(name)
        {
            psychicPower = 50;
            Console.WriteLine("🔮 You are Eleven (Psychic)");
        }

        public override void SpecialAbility(Enemy target)
        {
            if (psychicPower >= 25)
            {
                int baseDamage = 60 + (psychicPower / 5);

                int damage = GameController.CurrentDifficulty.CalculatePlayerDamage(baseDamage);

                Console.WriteLine(Name + " uses Mind Blast!");
                Console.WriteLine("💥 Deals " + damage + " damage!");

                target.TakeDamage(damage);
                psychicPower -= 25;
            }
            else
            {
                Console.WriteLine("Not enough psychic power!");
            }
        }

        public override void Attack(Enemy target)
        {
            int baseDamage = Baseattack + Weaponattackbonus + (Level * 2) + (psychicPower / 10);

            int damage = GameController.CurrentDifficulty.CalculatePlayerDamage(baseDamage);

            Console.WriteLine(Name + " uses psychic attack!");
            Console.WriteLine("Deals " + damage + " damage!");

            target.TakeDamage(damage);
        }
    }

    // =========================================================
    // ================= WILL ================================
    // =========================================================
    public class Will : Player
    {
        private int connection;

        public Will(string name) : base(name)
        {
            connection = 40;
            Console.WriteLine("🌌 You are Will (Connected to Upside Down)");

                AddItem(new Bat());   // survival
                AddItem(new SanityPotion());
        }

        public override void SpecialAbility(Enemy target)
        {
            connection += 10;
            Sanity += 5;

            int baseDamage = Baseattack + Weaponattackbonus + (Level * 2) + (connection / 5);

            int damage = GameController.CurrentDifficulty.CalculatePlayerDamage(baseDamage);

            Console.WriteLine("🌌 Will uses connection strike!");
            Console.WriteLine("💥 Deals " + damage + " damage!");

            target.TakeDamage(damage);
        }

        public override void Attack(Enemy target)
        {
            int baseDamage = Baseattack + Weaponattackbonus + (Level * 2) + (connection / 10);

            int damage = GameController.CurrentDifficulty.CalculatePlayerDamage(baseDamage);

            Console.WriteLine(Name + " attacks for " + damage);
            target.TakeDamage(damage);
        }
    }

    // =========================================================
    // ================= MIKE ================================
    // =========================================================
    public class Mike : Player
    {
        private int leadership;

        public Mike(string name) : base(name)
        {
            leadership = 30;
            Console.WriteLine("🎯 You are Mike (Leader)");
        }

        public override void SpecialAbility(Enemy target)
        {
            leadership += 10;
            Sanity += 10;

            int baseDamage = Baseattack + Weaponattackbonus + (Level * 2) + (leadership / 5);

            int damage = GameController.CurrentDifficulty.CalculatePlayerDamage(baseDamage);

            Console.WriteLine("🎯 Strategic Strike!");
            Console.WriteLine("💥 Deals " + damage + " damage!");

            target.TakeDamage(damage);
        }

        public override void Attack(Enemy target)
        {
            int baseDamage = Baseattack + Weaponattackbonus + (Level * 2) + (leadership / 10);

            int damage = GameController.CurrentDifficulty.CalculatePlayerDamage(baseDamage);

            Console.WriteLine(Name + " attacks strategically for " + damage);
            target.TakeDamage(damage);
        }
    }
}
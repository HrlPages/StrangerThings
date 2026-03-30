using System;

namespace vecna
{
    public class Enemy
    {
        protected string name;
        protected int health;
        protected int maxHealth;
        protected int attackPower;
        protected int specialPoints;
        protected string description;
        protected string enemyType;

        public string Name => name;

        public Enemy(string name, int health, int attackPower, string description, string enemyType)
        {
            this.name = name;
            this.health = health;
            this.maxHealth = health;
            this.attackPower = attackPower;
            this.specialPoints = 100;
            this.description = description;
            this.enemyType = enemyType;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine("=== Enemy Encounter ===");
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Description: " + description);
            Console.WriteLine("Type: " + enemyType);
            Console.WriteLine("Health: " + health + "/" + maxHealth);
        }

        public virtual (int health, int sanity) Attack()
        {
            Console.WriteLine(name + " attacks you!");
            return (attackPower, 0);
        }

        public virtual (int health, int sanity) SpecialAttack()
        {
            if (enemyType == "Psychological")
            {
                Console.WriteLine(name + " uses Sanity Drain!");
                return (5, attackPower + 5);
            }

            Console.WriteLine(name + " performs a heavy strike!");
            return (attackPower + 3, 0);
        }

        public virtual void TakeDamage(int damage)
        {
            health -= damage;
            if (health < 0) health = 0;

            Console.WriteLine($"{name} takes {damage} damage! HP: {health}/{maxHealth}");
        }

        public bool IsAlive() => health > 0;
        public string GetName() => name;
        public string GetEnemyType() => enemyType;
    }

    // ================= PHYSICAL ENEMY =================
    class PhysicalEnemy : Enemy
    {
        private int physicalResistance;

        public PhysicalEnemy(string name, int health, int attackPower, string description, int resistance)
            : base(name, health, attackPower, description, "Physical")
        {
            physicalResistance = resistance;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Physical Resistance: " + physicalResistance + "%");
        }

        public override (int health, int sanity) Attack()
        {
            Console.WriteLine(name + " charges with brute force!"); // 🔥 ADDED DETAIL
            return (attackPower, 0);
        }

        public override (int health, int sanity) SpecialAttack()
        {
            Console.WriteLine(name + " uses Brutal Strike!");
            return (attackPower + 10, 0);
        }

        public override void TakeDamage(int damage)
        {
            int reduced = damage * (100 - physicalResistance) / 100;
            base.TakeDamage(reduced);
        }
    }

    // ================= PSYCHOLOGICAL ENEMY =================
    class PsychologicalEnemy : Enemy
    {
        private int sanityDamage;

        public PsychologicalEnemy(string name, int health, int attackPower, string description, int sanityDamage)
            : base(name, health, attackPower, description, "Psychological")
        {
            this.sanityDamage = sanityDamage;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Sanity Damage: " + sanityDamage);
        }

        public override (int health, int sanity) Attack()
        {
            Console.WriteLine(name + " whispers dark thoughts into your mind!"); // 🔥 ADDED
            return (0, attackPower);
        }

        public override (int health, int sanity) SpecialAttack()
        {
            Console.WriteLine(name + " uses Mind Break!");
            return (0, attackPower + sanityDamage);
        }

        // 🔥 ADDED METHOD
        public void SanityDrain(ref int playerSP)
        {
            Console.WriteLine(name + " drains your sanity!");
            playerSP -= sanityDamage;
            if (playerSP < 0) playerSP = 0;
        }
    }

    // ================= DEMOGORGON =================
    class Demogorgon : PhysicalEnemy
    {
        private bool isEnraged;

        public Demogorgon()
            : base("Demogorgon", 50, 15, "A faceless creature emerges!", 20)
        {
            isEnraged = false;
        }

        public override (int health, int sanity) Attack()
        {
            Console.WriteLine("Demogorgon opens its maw!");

            int dmg = attackPower;
            if (isEnraged)
            {
                Console.WriteLine("ENRAGED!");
                dmg += 8;
            }

            return (dmg, 0);
        }

        public override (int health, int sanity) SpecialAttack()
        {
            Console.WriteLine("Demogorgon uses Petal Maw!");
            isEnraged = true;
            return (attackPower + 12, 0);
        }

        public override void TakeDamage(int damage)
        {
            base.TakeDamage(damage);

            if (health <= maxHealth / 2 && !isEnraged)
            {
                Console.WriteLine("Demogorgon enrages!");
                isEnraged = true;
            }
        }
    }

    // ================= MINDFLAYER =================
    class MindFlayer : PsychologicalEnemy
    {
        private int shadowTendrils = 3;

        public MindFlayer()
            : base("Mind Flayer", 80, 20, "A shadow entity looms.", 15)
        { }

        public override (int health, int sanity) Attack()
        {
            Console.WriteLine("Mind Flayer crushes your mind!");
            return (10, 10);
        }

        public override (int health, int sanity) SpecialAttack()
        {
            if (shadowTendrils > 0)
            {
                Console.WriteLine("Shadow Tendrils attack!");
                shadowTendrils--;
                return (attackPower + 15, 0);
            }

            Console.WriteLine("No tendrils left!");
            return (attackPower - 5, 0);
        }

        // 🔥 ADDED DETAIL
        public void SummonShadows(ref int enemyCount)
        {
            Console.WriteLine("The Mind Flayer summons shadows!");
            enemyCount += 2;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Tendrils: " + shadowTendrils);
        }
    }

    // ================= SHADOW GUARD =================
    class ShadowGuard : PsychologicalEnemy
    {
        private string fearType;

        public ShadowGuard(string fearType)
            : base("Shadow Guard", 40, 12, "A fear manifests.", 10)
        {
            this.fearType = fearType;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Fear: " + fearType);
        }

        // 🔥 IMPROVED VERSION (from script 2)
        public void SetFearFromInventory(Inventory inventory)
        {
            Random rand = new Random();
            string[] fears =
            {
                "Losing your friends",
                "Being trapped forever",
                "Darkness consuming you",
                "Your reflection"
            };

            fearType = fears[rand.Next(fears.Length)];
        }
    }

    // ================= VECNA =================
    class Vecna : PsychologicalEnemy
    {
        private int curseStacks;
        private bool hasShatteredClock;

        public Vecna()
            : base("Vecna", 100, 25, "Vecna rises from vines.", 20)
        { }

        public override (int health, int sanity) Attack()
        {
            Console.WriteLine("Vecna bends reality!");
            return (5, 15);
        }

        public override (int health, int sanity) SpecialAttack()
        {
            curseStacks++;
            Console.WriteLine("Vecna casts Curse!");
            return (attackPower + curseStacks * 5, 15);
        }

        public void GrandfatherClockSequence()
        {
            if (!hasShatteredClock)
            {
                Console.WriteLine("Clock is ticking...");
                attackPower += 10;
                hasShatteredClock = true;
            }
        }

        // 🔥 ADDED (from script 2)
        public void PsychologicalAttack(ref int playerSP, ref int playerHP)
        {
            Console.WriteLine("\nVecna invades your mind!");
            Console.WriteLine("[1] Resist   [2] Attack Vecna");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                playerSP -= 15;
                Console.WriteLine("You resist but lose sanity!");
            }
            else
            {
                playerHP -= 10;
                TakeDamage(20);
                Console.WriteLine("You strike Vecna but take damage!");
            }
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Curse Stacks: " + curseStacks);
        }

        public void VictorySequence()
        {
            Console.WriteLine("Vecna is defeated!");
            Console.WriteLine("The clock shatters!");
        }
    }
}
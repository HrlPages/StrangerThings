using System;

namespace vecna
{
    public abstract class Item
    {
        public string Name { get; set; }

        public abstract void Use(Player player);
    }

    public class HealthPotion : Item
    {
        public HealthPotion()
        {
            Name = "Health Potion";
        }

        public override void Use(Player player)
        {
            player.Health = 100;
            Console.WriteLine("Health restored!");
        }
    }

    public class SanityPotion : Item
    {
        public SanityPotion()
        {
            Name = "Sanity Potion";
        }

        public override void Use(Player player)
        {
            player.Sanity += 25;
            Console.WriteLine("Sanity restored!");
        }
    }

    public class Knife : Item
    {
        public Knife()
        {
            Name = "Knife";
        }

        public override void Use(Player player)
        {
            player.SetWeapon(this, 10);
        }
    }

    public class Bat : Item
    {
        public Bat()
        {
            Name = "Bat";
        }

        public override void Use(Player player)
        {
            player.SetWeapon(this, 12);
        }
    }

    public class Gun : Item
    {
        public Gun()
        {
            Name = "Gun";
        }

        public override void Use(Player player)
        {
            player.SetWeapon(this, 20);
        }
    }

     public class MedKit : Item
    {
        public MedKit()
        {
            Name = "MedKit";
        }

        public override void Use(Player player)
        {
            player.Health = 100;
            player.Sanity += 40;
            Console.WriteLine("Health and Sanity Restored");
        }
    }

     public class IronSword : Item
    {
        public IronSword()
        {
            Name = "Iron Sword";
        }

        public override void Use(Player player)
        {
            player.SetWeapon(this, 16);
            Console.WriteLine("Attack increased!");
        }
    }
}
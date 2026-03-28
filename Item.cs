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
            player.Baseattack += 10;
            Console.WriteLine("Attack increased!");
        }
    }
}
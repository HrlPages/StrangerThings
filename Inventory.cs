using System;
using System.Collections.Generic;

namespace vecna
{
    public class Inventory
    {
        private List<Item> items;

        public Inventory()
        {
            items = new List<Item>();
        }

        public void AddItem(Item item)
        {
            items.Add(item);
            Console.WriteLine(item.Name + " added to inventory.");
        }

        public void UseItem(string itemName, Player player)
        {
            Item item = items.Find(i => i.Name == itemName);

            if (item != null)
            {
                item.Use(player);
                items.Remove(item);
            }
            else
            {
                Console.WriteLine("Item not found!");
            }
        }

        public void ShowInventory()
        {
            Console.WriteLine("\n=== Inventory ===");

            foreach (var item in items)
            {
                Console.WriteLine("- " + item.Name);
            }
        }
    }
}
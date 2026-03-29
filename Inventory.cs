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

        public void UseItem(int index, Player player)
        {
            if (items.Count == 0)
            {
                Console.WriteLine("Inventory is empty!");
                return;
            }

            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine("Invalid item choice!");
                return;
            }

            Item selectedItem = items[index];

            Console.WriteLine($"\nUsing {selectedItem.Name}...");
            selectedItem.Use(player);

            items.RemoveAt(index);

            Console.WriteLine($"{selectedItem.Name} used successfully!");
        }
        public void ShowInventory()
        {
            Console.WriteLine("\n=== Inventory ===");

            if (items.Count == 0)
            {
                Console.WriteLine("Empty");
                return;
            }

            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {items[i].Name}");
            }
        }
    }
}
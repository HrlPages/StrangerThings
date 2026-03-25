using System;

namespace vecna
{
    public class Inventory
    {
        private List<string> items;

        public Inventory()
        {
            items = new List<string>();
        }

        public void AddItem(string item)
        {
            items.Add(item);
            Console.WriteLine(item + " added to inventory.");
        }

        public void UseItem(string item)
        {
            if (items.Contains(item))
            {
                items.Remove(item);
                Console.WriteLine("You used " + item + ".");
            }
            else
            {
                Console.WriteLine(item + " is not in inventory.");
            }
        }

        public void ShowInventory()
        {
            Console.WriteLine("Inventory:");

            foreach (var item in items)
            {
                Console.WriteLine("- " + item);
            }
        }
    }
}

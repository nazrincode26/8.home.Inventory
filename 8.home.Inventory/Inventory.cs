using System;
using System.Collections.Generic;
using System.Text;

namespace _8.home.Inventory
{
    public class Inventory<T>
    {
        private List<T> items;

        public Inventory()
        {
            items = new List<T>();
        }

        public void AddItem(T item)
        {
            items.Add(item);
            Console.WriteLine("Element əlavə edildi.");
        }

        public void RemoveItem(T item)
        {
            if (items.Contains(item))
            {
                items.Remove(item);
                Console.WriteLine("Element silindi.");
            }
            else
            {
                Console.WriteLine("Item tapılmadı!");
            }
        }

        public void GetAllItems()
        {
            Console.WriteLine("--- Bütün Siyahı ---");
            foreach (var item in items)
            {
                Console.WriteLine(item.ToString());
            }
        }

        public T FindByIndex(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine("Error: Index out of range!");
                return default(T); 
            }
            return items[index];
        }
    }
}

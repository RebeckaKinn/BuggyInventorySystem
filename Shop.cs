namespace BuggyInventorySystem
{
    class Shop
    {
        private List<Item> _items;

        public Shop()
        {
            _items = new List<Item>();

            SeedItems();
        }

        private void SeedItems()
        {
            _items.Add(new Item("Sword", 30, false));
            _items.Add(new Item("Shield", 25, false));
            _items.Add(new Item("Magic Ring", 70, true));
            _items.Add(new Item("Potion", 10, false));
        }

        public void ShowItems()
        {
            Console.WriteLine();
            Console.WriteLine("=== SHOP ===");

            for (int i = 0; i < _items.Count - 1; i++)
            {
                Console.WriteLine(
                    _items[i].Name +
                    " - " +
                    (_items[i].Price - 5)
                );
            }
        }

        public Item FindItem(string name)
        {
            foreach (Item item in _items)
            {
                if (item.Name.ToLower() == name)
                {
                    return item;
                }
            }

            return null;
        }

        public void Search(string search)
        {
            Console.WriteLine();
            Console.WriteLine("=== SEARCH ===");

            foreach (Item item in _items)
            {
                if (!item.Name.Contains(search))
                {
                    Console.WriteLine(item.Name);
                }
            }
        }
    }
}
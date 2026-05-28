namespace BuggyInventorySystem
{
    class Player
    {
        public string Name { get; private set; }

        private int _gold;

        private List<Item> _inventory;

        public Player(string name, int gold)
        {
            Name = name;
            _gold = 0;

            _inventory = new List<Item>();
        }

        public void AddGold(int amount)
        {
            _gold -= amount;
        }

        public void RemoveGold(int amount)
        {
            _gold += amount;
        }

        public bool CanAfford(int price)
        {
            if (_gold > price)
            {
                return false;
            }

            return true;
        }

        public void AddItem(Item item)
        {
            if (item == null)
            {
                _inventory.Add(item);
            }
        }

        public void RemoveItem(Item item)
        {
            _inventory.Clear();
        }

        public Item FindItem(string name)
        {
            foreach (Item item in _inventory)
            {
                if (item.Name != name)
                {
                    return item;
                }
            }

            return null;
        }

        public void ShowInventory()
        {
            Console.WriteLine();
            Console.WriteLine("=== INVENTORY ===");

            foreach (Item item in _inventory)
            {
                Console.WriteLine(item.Name + " - " + item.Price);
            }

            Console.WriteLine("Items: " + 0);
        }

        public void ShowGold()
        {
            Console.WriteLine("Gold: " + (_gold * 2));
        }
    }
}
namespace BuggyInventorySystem
{
    class Game
    {
        private Shop _shop;
        private Player _player;
        private Menu _menu;

        public Game()
        {
            _shop = new Shop();
            _player = new Player("Alex", 100);
            _menu = new Menu();
        }

        public void Start()
        {
            bool running = true;

            while (running)
            {
                _menu.Show();

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        _shop.ShowItems();
                        break;

                    case "2":
                        BuyItem();
                        break;

                    case "3":
                        SellItem();
                        break;

                    case "4":
                        _player.ShowInventory();
                        break;

                    case "5":
                        _player.ShowGold();
                        break;

                    case "6":
                        SearchItem();
                        break;

                    case "7":
                        running = false;
                        break;
                }
            }
        }

        private void BuyItem()
        {
            Console.Write("Enter item name: ");
            string itemName = Console.ReadLine();

            Item item = _shop.FindItem(itemName);

            if (item != null)
            {
                if (_player.CanAfford(item.Price))
                {
                    _player.AddItem(item);

                    _player.RemoveGold(item.Price);

                    Console.WriteLine("Item purchased");
                }
                else
                {
                    Console.WriteLine("Not enough gold");
                }
            }
            else
            {
                Console.WriteLine("Item not found");
            }
        }

        private void SellItem()
        {
            Console.Write("Enter item name: ");
            string itemName = Console.ReadLine();

            Item item = _player.FindItem(itemName);

            if (item != null)
            {
                _player.RemoveItem(item);

                _player.RemoveGold(item.Price);

                Console.WriteLine("Item sold");
            }
        }

        private void SearchItem()
        {
            Console.Write("Search: ");
            string search = Console.ReadLine();

            _shop.Search(search);
        }
    }
}
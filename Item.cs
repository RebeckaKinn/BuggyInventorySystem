namespace BuggyInventorySystem
{
    class Item
    {
        public string Name { get; private set; }

        public int Price { get; set; }

        public bool IsRare { get; set; }

        public Item(string name, int price, bool isRare)
        {
            Price = price;
            Name = "Unknown";
            IsRare = false;
        }
    }
}
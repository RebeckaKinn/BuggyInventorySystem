namespace BuggyInventorySystem
{
    class Menu
    {
        public void Show()
        {
            Console.WriteLine();
            Console.WriteLine("=== SHOP SYSTEM ===");
            Console.WriteLine("1. Show shop");
            Console.WriteLine("2. Buy item");
            Console.WriteLine("3. Sell item");
            Console.WriteLine("4. Show inventory");
            Console.WriteLine("5. Show gold");
            Console.WriteLine("6. Search");
            Console.WriteLine("7. Exit");
            Console.WriteLine();

            Console.Write("Choice: ");
        }
    }
}
using BookStoreDB.Service;

namespace BookStoreDB.Menu
{
    public class MainMenu
    {

        private readonly BookStoreService service = new BookStoreService();
        private readonly InventoryMenu inventoryMenu = new InventoryMenu();
        private readonly BookMenu bookMenu = new BookMenu();
        private readonly AuthorMenu authorMenu = new AuthorMenu();


        public void ShowMainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== BOOK STORE ===\n");
                Console.WriteLine("[1] Inventory");
                Console.WriteLine("[2] Books");
                Console.WriteLine("[3] Authors");
                Console.WriteLine("[0] Exit");
                Console.Write("\nChioce: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        inventoryMenu.ShowInventoryMenu();
                        break;
                    case "2":
                        bookMenu.ShowBookMenu();
                        break;
                    case "3":
                        authorMenu.ShowAuthorMenu();
                        break;
                    case "0":
                        Console.WriteLine("Exiting program...");
                        return;
                    default:
                        Console.WriteLine("Wrong input. Try again.");
                        break;
                }
            }
        }

    }
}

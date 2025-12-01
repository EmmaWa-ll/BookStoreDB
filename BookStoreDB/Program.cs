using BookStoreDB.Menu;


namespace BookStoreDB
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var menu = new MainMenu();
            menu.ShowMainMenu();

            Console.ReadKey();
        }
    }
}

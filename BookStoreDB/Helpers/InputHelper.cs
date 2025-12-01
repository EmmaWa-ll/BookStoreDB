using BookStoreDB.Models;
using BookStoreDB.Service;

namespace BookStoreDB.Helpers
{
    public class InputHelper
    {
        private readonly BookStoreService service = new BookStoreService();

        public decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine().Replace(".", ",");

                if (decimal.TryParse(input, out decimal value))
                {
                    return value;
                }

                Console.WriteLine("Invalid price! Try again..");
            }
        }

        public DateOnly ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (DateOnly.TryParse(input, out DateOnly date))
                {
                    return date;
                }

                Console.WriteLine("Invalid date! Try again.");
            }
        }

        public int ReadExistingId<T>(string prompt, IEnumerable<T> items, Func<T, int> getId)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int id) && items.Any(x => getId(x) == id))
                {
                    return id;
                }

                Console.WriteLine("Invalid ID! Choose one of the Id's from the list");
            }
        }


        public Store GetStoreFromUser()
        {
            Console.Write("StoreID: ");

            int id = int.Parse(Console.ReadLine());
            var store = service.ReadById<Store>(id);
            if (store == null)
            {
                Console.WriteLine("STore not found.");
                Pause();
                return null;
            }
            return store;
        }

        public void Pause()
        {
            Console.Write("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}


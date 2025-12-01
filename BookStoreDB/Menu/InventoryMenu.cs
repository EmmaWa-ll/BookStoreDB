using BookStoreDB.Helpers;
using BookStoreDB.Models;
using BookStoreDB.Service;
using System.Data;

namespace BookStoreDB.Menu
{
    public class InventoryMenu
    {

        private readonly BookStoreService service = new BookStoreService();
        private readonly InputHelper input = new InputHelper();

        public void ShowInventoryMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- INVENTORY ---\n");
                Console.WriteLine("[1] List Stores");
                Console.WriteLine("[2] Show inventory for store");
                Console.WriteLine("[3] Add book to store");
                Console.WriteLine("[4] Remove Book from store");
                Console.WriteLine("[0] Back");
                Console.Write("\nChoice: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        foreach (var s in service.ReadAll<Store>())
                        {
                            Console.WriteLine($"{s.StoreId} - {s.StoreName}");
                        }
                        input.Pause();
                        break;
                    case "2":
                        ShowInventoryForStore();
                        break;
                    case "3":
                        AddBookToStore();
                        break;
                    case "4":
                        RemoveBookFromSTore();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Wrong input..");
                        input.Pause();
                        break;
                }
            }
        }

        private void ShowInventoryForStore()
        {
            Console.Clear();
            Console.WriteLine("--- CHOOSE STORE---\n");

            var stores = service.ReadAll<Store>().ToList();
            foreach (var s in service.ReadAll<Store>())
            {
                Console.WriteLine($"{s.StoreId} - {s.StoreName}");
            }

            var store = input.GetStoreFromUser();
            if (store == null)
            {
                return;
            }
            Console.WriteLine($"Inventory for {store.StoreName}:\n");

            var inventory = service.ReadAll<StoreStock>()
                              .Where(item => item.StoreId == store.StoreId).ToList();

            if (inventory.Count == 0)
            {
                Console.WriteLine("No boks in this store");
                input.Pause();
                return;
            }

            foreach (var i in inventory)
            {
                var book = service.ReadById<Book>(i.Isbn13);
                Console.WriteLine($"{i.Isbn13} - {book.Title} | Quantity: {i.Quantity}");
            }
            input.Pause();
        }

        private void AddBookToStore()
        {
            Console.Clear();
            Console.WriteLine("--- AVIABLE STOREES ---\n");
            foreach (var s in service.ReadAll<Store>())
            {
                Console.WriteLine($"{s.StoreId} - {s.StoreName}");
            }
            Console.WriteLine();

            var store = input.GetStoreFromUser();
            if (store == null)
            {
                return;
            }


            Console.Write("Add Book to store:\n");
            foreach (var b in service.ReadAll<Book>())
            {
                Console.WriteLine($"{b.Isbn13} - {b.Title}");
            }

            string isbn13;
            while (true)
            {
                Console.Write("\nISBN13: ");
                isbn13 = Console.ReadLine().Trim();
                if (string.IsNullOrWhiteSpace(isbn13) || isbn13.Length != 13)
                {
                    Console.WriteLine("Invalid Isbn13. Must be 13 digits.");
                }
                var foundBook = service.ReadById<Book>(isbn13);
                if (foundBook == null)
                {
                    Console.WriteLine("Boook not found! Try again.");
                    continue;
                }
                break;
            }

            var book = service.ReadById<Book>(isbn13);
            if (book == null)
            {
                Console.WriteLine("Book not found");
                input.Pause();
                return;
            }

            Console.Write("Quantity: ");
            int quantity = int.Parse(Console.ReadLine());
            var item = service.ReadById<StoreStock>(store.StoreId, isbn13);

            if (item == null)
            {
                service.Create(new StoreStock { StoreId = store.StoreId, Isbn13 = isbn13, Quantity = quantity });
            }
            else
            {
                item.Quantity += quantity;
                service.Update(item);
            }
            Console.WriteLine("The book was added.");
            input.Pause();
        }

        private void RemoveBookFromSTore()
        {
            Console.WriteLine("--- REMOVE BOOK FROM STORE ---");

            var stores = service.ReadAll<Store>().ToList();
            foreach (var s in stores)
            {
                Console.WriteLine($"{s.StoreId} - {s.StoreName}");
            }

            var store = input.GetStoreFromUser();
            if (store == null)
            {
                return;
            }

            var stockItems = service.ReadAll<StoreStock>().Where(ss => ss.StoreId == store.StoreId).ToList();
            if (!stockItems.Any())
            {
                Console.WriteLine("This store has no books in stock.");
                input.Pause();
                return;
            }

            Console.WriteLine($"--- BOOKS IN STORE: {store.StoreName} ---\n");
            var stockItem = service.ReadAll<StoreStock>().Where(ss => ss.StoreId == store.StoreId).ToList();


            var books = service.ReadAll<Book>().ToList();
            foreach (var s in stockItem)
            {
                var book = books.FirstOrDefault(b => b.Isbn13 == s.Isbn13);
                Console.WriteLine($"{s.Isbn13} - {book.Title}  Quantity: {s.Quantity}");
            }

            Console.Write("\nISBN13: ");
            string isbn13 = Console.ReadLine().Trim();

            var item = service.ReadById<StoreStock>(store.StoreId, isbn13);
            if (item == null)
            {
                Console.WriteLine("This book is not in this store.");
                input.Pause();
                return;
            }

            int quantity;
            while (true)
            {
                Console.Write("How many books to remove: ");
                var quantityInput = Console.ReadLine();

                if (int.TryParse(quantityInput, out quantity) && quantity > 0)
                {
                    break;
                }
                Console.WriteLine("Invalid number. Try again");
            }

            if (quantity > item.Quantity)
            {
                Console.WriteLine("Cannot remove more books than it exists.");
                input.Pause();
                return;
            }
            item.Quantity -= quantity;
            service.Update(item);
            Console.WriteLine("The Book was removed");
            input.Pause();
        }
    }
}

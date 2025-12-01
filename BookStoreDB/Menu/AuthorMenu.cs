using BookStoreDB.Helpers;
using BookStoreDB.Models;
using BookStoreDB.Service;

namespace BookStoreDB.Menu
{
    public class AuthorMenu
    {
        private readonly BookStoreService service = new BookStoreService();
        private readonly InputHelper input = new InputHelper();

        public void ShowAuthorMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== AUTHORS ===\n");
                Console.WriteLine("[1] List authors");
                Console.WriteLine("[2] Add author");
                Console.WriteLine("[3] Edit author");
                Console.WriteLine("[4] Delete author");
                Console.WriteLine("[0] Back");
                Console.Write("Choice: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ListAuthors();
                        break;
                    case "2":
                        AddAuthor();
                        break;
                    case "3":
                        EditAuthor();
                        break;
                    case "4":
                        DeleteAuthor();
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

        private void ListAuthors()
        {
            Console.Clear();
            Console.WriteLine("---AUTHORS ---\n");
            foreach (var a in service.ReadAll<Author>())
            {
                Console.WriteLine($"{a.AuthorId} - {a.FirstName} {a.LastName}");
            }
            input.Pause();
        }

        private void AddAuthor()
        {
            Console.Clear();
            Console.WriteLine("---Add Author ---");

            Console.Write("First Name: ");
            string firstname = Console.ReadLine();
            Console.Write("LastName: ");
            string lastname = Console.ReadLine();

            Console.Write("Birth Date ((yyyy-mm-dd): ): ");
            DateOnly birthDate;
            while (!DateOnly.TryParse(Console.ReadLine(), out birthDate))
            {
                Console.WriteLine("Invalid date, try again (yyyy-mm-dd)");
            }

            service.Create(new Author
            {
                FirstName = firstname,
                LastName = lastname,
                BirthDate = birthDate
            });

            Console.WriteLine("The author was added!");
            input.Pause();
        }


        private void EditAuthor()
        {
            Console.Clear();
            Console.WriteLine("--- EDIT AUTHOR ---\n");

            Console.WriteLine("Aviable authors: \n");
            var authors = service.ReadAll<Author>().ToList();
            foreach (var a in service.ReadAll<Author>())
            {
                Console.WriteLine($"{a.AuthorId} - {a.FirstName} {a.LastName}");
            }

            Console.Write("Wrire AuthorID to edit (or 0 to go back): ");
            if (!int.TryParse(Console.ReadLine(), out int authorId))
            {
                Console.WriteLine("Invalid Id, Try again!");
                input.Pause();
                return;
            }

            if (authorId == 0)
            {
                return;
            }

            var author = service.ReadById<Author>(authorId);
            if (author == null)
            {
                Console.WriteLine("Author not found. Try again! ");
                input.Pause();
                return;
            }

            Console.Write($"New first name ({author.FirstName}): ");
            string newFirstName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newFirstName))
            {
                author.FirstName = newFirstName;
            }


            Console.Write($"New last name ({author.LastName}): ");
            string newLastName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newLastName))
            {
                author.LastName = newLastName;
            }

            Console.Write($"New birthdate ({author.BirthDate:yyyy-MM-dd}): ");
            if (DateTime.TryParse(Console.ReadLine(), out var bd))
            {
                author.BirthDate = DateOnly.FromDateTime(bd);
            }
            service.Update(author);
            Console.WriteLine("Author updated!");
            input.Pause();
        }


        private void DeleteAuthor()
        {

            Console.Clear();
            Console.WriteLine("--- DELETE AUTHOR ---\n");
            foreach (var a in service.ReadAll<Author>())
            {
                Console.WriteLine($"{a.AuthorId} - {a.FirstName} {a.LastName}");
            }
            Console.Write("Write AuthorID to delete (press 0 to go back): ");
            if (!int.TryParse(Console.ReadLine(), out int authorId))
            {
                Console.WriteLine("Invalid id. TryAgain!");
                input.Pause();
                return;
            }
            if (authorId == 0)
            {
                return;
            }

            var author = service.ReadById<Author>(authorId);
            if (author == null)
            {
                Console.WriteLine("Author not found!");
                input.Pause();
                return;
            }

            //kolla om author har böcker kopplase, foreignkey grejer
            var books = service.ReadAll<Book>().Where(b => b.AuthorId == author.AuthorId).ToList();
            if (books.Any())
            {
                Console.WriteLine($"\nThis author has {books.Count} book's linked.");
                Console.Write("Do you want to delete the books too? (yes/no): ");
                string choice = Console.ReadLine()?.Trim().ToLower();

                if (choice == "yes")
                {
                    var isbns = books.Select(b => b.Isbn13).ToList();
                    var stockItems = service.ReadAll<StoreStock>().Where(s => isbns.Contains(s.Isbn13)).ToList();
                    foreach (var stock in stockItems)
                    {
                        service.Delete(stock);
                    }
                    foreach (var book in books)
                    {
                        service.Delete(book);
                    }
                    service.Delete(author);
                    Console.WriteLine("\nThe author and all the lonkd books were deleted.");
                    input.Pause();
                    return;
                }
                else
                {
                    Console.WriteLine("Delete cancelled.");
                    input.Pause();
                    return;
                }
            }
            service.Delete(author);
            Console.WriteLine("Author deleted.");
            input.Pause();
        }
    }
}

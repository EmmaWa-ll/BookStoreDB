using BookStoreDB.Helpers;
using BookStoreDB.Models;
using BookStoreDB.Service;

namespace BookStoreDB.Menu
{
    public class BookMenu
    {

        private readonly BookStoreService service = new BookStoreService();
        private readonly InputHelper input = new InputHelper();

        public void ShowBookMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== BOOKS ===\n");
                Console.WriteLine("[1] List books");
                Console.WriteLine("[2] Add book");
                Console.WriteLine("[3] Edit book");
                Console.WriteLine("[4] Delete book");
                Console.WriteLine("[0] Back");
                Console.Write("\nChoice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ListBooks();
                        break;
                    case "2":
                        AddBook();
                        break;
                    case "3":
                        EditBook();
                        break;
                    case "4":
                        DeleteBook();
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
        private void ListBooks()
        {
            Console.Clear();
            Console.WriteLine("\n--- ALL BOOKS ---\n");

            var books = service.ReadAll<Book>();
            var authors = service.ReadAll<Author>();

            foreach (var b in books)
            {
                var author = authors.First(a => a.AuthorId == b.AuthorId);

                Console.WriteLine("ISBN:       " + b.Isbn13);
                Console.WriteLine("Title:      " + b.Title);
                Console.WriteLine("Author:     " + author.FirstName + " " + author.LastName);
                Console.WriteLine("--------------------------------------------");

            }
            input.Pause();
        }

        private void AddBook()
        {

            Console.Clear();
            Console.WriteLine("---ADD BOOK ---\n");

            Console.Write("Title (or 0 to go back): ");
            string title = Console.ReadLine();
            if (title == "0")
            {
                return;
            }

            string isbn13;
            while (true)
            {
                Console.Write("ISBN13: ");
                isbn13 = Console.ReadLine();

                bool onlyDigits = isbn13.All(char.IsDigit);
                if (onlyDigits && isbn13.Length == 13)
                {
                    break;
                }

                Console.WriteLine("Invalid ISBN13! It must be 13 digits (no letterss) Try again.");
            }


            decimal price = input.ReadDecimal("Price: ");
            DateOnly releaseDate = input.ReadDate("Release date (yyyy-mm-dd): ");


            Console.WriteLine("\n--- Choose Author ---\n");
            var authors = service.ReadAll<Author>().ToList();
            foreach (var a in authors)
            {
                Console.WriteLine($"{a.AuthorId} - {a.FirstName} {a.LastName}");
            }
            int authorId = input.ReadExistingId("AuthorId: ", authors, a => a.AuthorId);

            // PUBLISHERS
            Console.WriteLine("\n--- Choose Publisher ---\n");
            var publishers = service.ReadAll<Publisher>().ToList();
            foreach (var p in publishers)
            {
                Console.WriteLine($"{p.PublisherId} - {p.PublisherName}");
            }
            int publisherId = input.ReadExistingId("PublisherId: ", publishers, p => p.PublisherId);

            // LANGUAGE
            Console.WriteLine("\n--- Choose Languagee ---\n");
            var languages = service.ReadAll<Language>().ToList();
            foreach (var l in languages)
            {
                Console.WriteLine($"{l.LanguageId} - {l.LanguageName}");
            }
            int languageId = input.ReadExistingId("LanguageID:  ", languages, l => l.LanguageId);

            // Formats
            Console.WriteLine("\n--- Choose Format ---\n");
            var formats = service.ReadAll<Format>().ToList();
            foreach (var f in formats)
            {
                Console.WriteLine($"{f.FormatId} - {f.FormatType}");
            }
            int formatId = input.ReadExistingId("FormatId: ", formats, f => f.FormatId);

            // GENRES
            Console.WriteLine("\n--- Choose Genre ---\n");
            var genres = service.ReadAll<Genre>().ToList();
            foreach (var g in genres)
            {
                Console.WriteLine($"{g.GenreId} - {g.GenreName}");
            }
            int genreId = input.ReadExistingId("GenreId: ", genres, g => g.GenreId);

            service.Create(new Book
            {
                Title = title,
                Isbn13 = isbn13,
                Price = price,
                ReleaseDate = releaseDate,
                AuthorId = authorId,
                PublisherId = publisherId,
                LanguageId = languageId,
                FormatId = formatId,
                GenreId = genreId
            });

            Console.WriteLine("The book was added.");
            input.Pause();
        }

        private void EditBook()
        {
            Console.Clear();
            Console.WriteLine("--- EDIT BOOK ---\n");

            Console.WriteLine("Aviable books: \n");
            var books = service.ReadAll<Book>().ToList();
            foreach (var b in service.ReadAll<Book>())
            {
                Console.WriteLine($"{b.Isbn13} - {b.Title}");
            }

            Console.Write("\nWrite ISBN13 to edit (or 0 to go back): ");
            string isbn13 = Console.ReadLine();
            if (isbn13 == "0")
            {
                return;
            }

            var book = service.ReadById<Book>(isbn13);
            if (book == null)
            {
                Console.WriteLine("Book not found.");
                input.Pause();
                return;
            }

            // Title
            Console.Write($"New title ({book.Title}): ");
            string newTitle = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newTitle))
            {
                book.Title = newTitle;

            }

            // Prise
            Console.Write($"New price ({book.Price}) (press 'Enter' to keep current): ");
            string newPriceInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newPriceInput))
            {
                newPriceInput = newPriceInput.Replace(".", ",");
                if (decimal.TryParse(newPriceInput, out var newPrice))
                {
                    book.Price = newPrice;

                }
                else
                {
                    Console.WriteLine("Invalid price. Keeping previouse price.");
                }
            }

            //RELEASE DATE
            Console.Write($"New release date ({book.ReleaseDate}) (press 'Enter' to keep current): ");
            string releaseDateInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(releaseDateInput))
            {
                if (DateOnly.TryParse(releaseDateInput, out var newDate))
                {
                    book.ReleaseDate = newDate;
                }
                else
                {
                    Console.WriteLine("Invalide date. Keeping previouse date.");
                }
            }

            //AUTHOR
            Console.WriteLine("\n--- Choose new Author ---\n");
            var authors = service.ReadAll<Author>().ToList();
            foreach (var a in authors)
            {
                Console.WriteLine($"{a.AuthorId} - {a.FirstName} {a.LastName}");
            }
            book.AuthorId = input.ReadExistingId("AuthorId: ", authors, a => a.AuthorId);


            //PUBLISHERS
            Console.WriteLine("\n--- Choose new Publisher ---\n");
            var publishers = service.ReadAll<Publisher>().ToList();
            foreach (var p in publishers)
            {
                Console.WriteLine($"{p.PublisherId} - {p.PublisherName}");
            }
            book.PublisherId = input.ReadExistingId("PublisherId: ", publishers, p => p.PublisherId);

            // LANGUAGE
            Console.WriteLine("\n--- Choose new Language ---\n");
            var languages = service.ReadAll<Language>().ToList();
            foreach (var l in languages)
            {
                Console.WriteLine($"{l.LanguageId} - {l.LanguageName}");
            }
            book.LanguageId = input.ReadExistingId("LanguageId: ", languages, l => l.LanguageId);


            // FORMAT
            Console.WriteLine("\n--- Choose new Format ---\n");
            var formats = service.ReadAll<Format>().ToList();
            foreach (var f in formats)
            {
                Console.WriteLine($"{f.FormatId} - {f.FormatType}");
            }
            book.FormatId = input.ReadExistingId("FormatId: ", formats, f => f.FormatId);

            // GENRE
            Console.WriteLine("\n--- Choose new Genre ---\n");
            var genres = service.ReadAll<Genre>().ToList();
            foreach (var g in genres)
            {
                Console.WriteLine($"{g.GenreId} - {g.GenreName}");
            }
            book.GenreId = input.ReadExistingId("GenreId: ", genres, g => g.GenreId);

            service.Update(book);
            Console.WriteLine("Book was updated!");
            input.Pause();
        }

        private void DeleteBook()
        {
            Console.Clear();
            Console.WriteLine("---DELETE BOOK ---");

            var books = service.ReadAll<Book>().ToList();
            if (!books.Any())
            {
                Console.WriteLine("No book aviable to delete.");
                input.Pause();
                return;
            }
            Console.WriteLine("\nAviable books: ");
            foreach (var b in books)
            {
                Console.WriteLine($"{b.Isbn13} - {b.Title}");
            }

            Console.Write("Write ISBN13 to delete(or 0 to go back): ");
            string isbn13 = Console.ReadLine();
            if (isbn13 == "0")
            {
                return;
            }

            var book = service.ReadById<Book>(isbn13);
            if (book == null)
            {
                Console.WriteLine("Book not found. ");
                return;
            }
            service.Delete(book);
            Console.WriteLine("Book was deleted!");
            input.Pause();
        }
    }
}

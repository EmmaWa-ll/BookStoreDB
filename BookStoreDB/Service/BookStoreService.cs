using BookStoreDB.Models;

namespace BookStoreDB.Service
{
    public class BookStoreService
    {
        private readonly BookStoreContext db;

        public BookStoreService()
        {
            db = new BookStoreContext();
        }

        //Createe
        public void Create<T>(T entity) where T : class
        {
            try
            {
                db.Set<T>().Add(entity);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EError: {ex.Message}");
            }
        }

        //Read All
        public List<T> ReadAll<T>() where T : class
        {
            try
            {
                return db.Set<T>().ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading all: {ex.Message}");
                return new List<T>();
            }
        }

        //Read by Id 
        public T? ReadById<T>(params object[] keyValues) where T : class
        {
            try
            {
                return db.Set<T>().Find(keyValues);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading by id: {ex.Message} ");
                return null;
            }
        }

        //update
        public void Update<T>(T entity) where T : class
        {
            try
            {
                db.Set<T>().Update(entity);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error update: {ex.Message}");
            }
        }

        //delete
        public void Delete<T>(T entity) where T : class
        {
            try
            {
                db.Set<T>().Remove(entity);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error delete: {ex.Message}");
            }
        }
    }
}

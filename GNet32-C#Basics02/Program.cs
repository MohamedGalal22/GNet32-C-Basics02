namespace GNet32_C_Basics02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            // Create a Book class with a Title (string) and Pages (int). Create a Book object and store it in a
            //  variable of type object. Print it.
            Book book = new Book();
            book.Title = "The Great Gatsby";
            book.Pages = 180;
            Console.WriteLine($"Title: {book.Title}, Pages: {book.Pages}");
            #endregion
        }
    }
}

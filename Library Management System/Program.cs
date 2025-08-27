
class Program
{
    static void Main(string[] args)
    {
        // إنشاء مكتبة جديدة
        Library library = new Library();

        // إضافة كتب
        library.AddBook(new Book("C# Basics", "John Doe", "111", true));
        library.AddBook(new Book("OOP in Depth", "Jane Smith", "222", true));
        library.AddBook(new Book("Design Patterns", "Gamma", "333", true));

       
        library.SearchBook("C# Basics");

        library.BorrowBook("111");

        library.SearchBook("C# Basics");

        library.ReturnBook("111");

        library.SearchBook("C# Basics");

        Console.WriteLine("\n--- End of Program ---");
    }
}

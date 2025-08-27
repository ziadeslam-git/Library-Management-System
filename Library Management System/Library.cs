class Library
{
   public  List<Book> books { get; set; } = new List<Book>();

    public void AddBook(Book book)
    {
        books.Add(book);
    }
    public void SearchBook(string keyword)
    {
        Console.WriteLine($"Search results for: {keyword}");
        for(int i=0;  i<books.Count;i++)
        {
            if (books[i].Title.Contains(keyword) || books[i].Author.Contains(keyword))
            {
                Console.WriteLine($"{books[i].Title} by {books[i].Author} | {(books[i].Availability ? "Available" : "Borrowed")}");
            }
        }
    }
  
    public void BorrowBook(string isbn)
    {
        for (int i = 0; i < books.Count; i++) 
        {
            if (books[i].ISBN == isbn && books[i].Availability == true)
            {
                books[i].Availability = false;
                Console.WriteLine($"Book borrowed: {books[i].Title}");
                return;
            }
        }
        Console.WriteLine("Book not found or not available.");
    }

   
    public void ReturnBook(string isbn)
    {
       
        for ( int i = 0;i < books.Count; i++) 
        {
            if (books[i].ISBN == isbn && books[i].Availability == false)
            {
                books[i].Availability = true;
                Console.WriteLine($"Book returned: {books[i].Title}");
                return;
            }
           
        }
        Console.WriteLine("Book not found or wasn't borrowed.");
    }
}

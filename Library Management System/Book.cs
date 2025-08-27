class Book
{

    public string Title { get; private set; }
    public string Author { get; private set; }
    public string ISBN { get;  set; }
    public bool Availability { get; set; }
    public Book(string title, string author, string iSBN, bool availability)
    {
        Title = title;
        Author = author;
        ISBN = iSBN;
        Availability = true ;
    }

}
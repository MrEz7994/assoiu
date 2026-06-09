namespace Seminar6;

public sealed class Book : LibraryItem
{
    public Book(string title, string author, int year) : base(title)
    {
        Author = author;
        Year = year;
    }

    public string Author { get; }

    public int Year { get; }

    public override string GetDisplayInfo()
    {
        return $"Книга: {Title}";
    }
}

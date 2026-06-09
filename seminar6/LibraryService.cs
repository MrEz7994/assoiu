namespace Seminar6;

public sealed class LibraryService
{
    private readonly List<LibraryItem> _items = [];
    private readonly LibraryItemValidator _validator;
    private readonly ILogger _logger;
    private readonly LibraryReportPrinter _reportPrinter;
    private readonly LibraryReportExporter _reportExporter;

    public LibraryService(
        LibraryItemValidator validator,
        ILogger logger,
        LibraryReportPrinter reportPrinter,
        LibraryReportExporter reportExporter)
    {
        _validator = validator;
        _logger = logger;
        _reportPrinter = reportPrinter;
        _reportExporter = reportExporter;
    }

    public void AddBook(string title, string author, int year)
    {
        _validator.ValidateBook(title, author, year);
        _items.Add(new Book(title, author, year));
        _logger.Log($"Добавлена книга «{title}»");
    }

    public void AddMagazine(string title, int issueNumber)
    {
        _validator.ValidateMagazine(title, issueNumber);
        _items.Add(new Magazine(title, issueNumber));
        _logger.Log($"Добавлен журнал «{title}»");
    }

    public void PrintReport()
    {
        _reportPrinter.Print(_items);
        _reportExporter.Export(_items);
    }
}

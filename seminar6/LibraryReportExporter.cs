namespace Seminar6;

public sealed class LibraryReportExporter
{
    private readonly string _path;

    public LibraryReportExporter(string path)
    {
        _path = path;
    }

    public void Export(IReadOnlyCollection<LibraryItem> items)
    {
        File.WriteAllText(_path, $"Всего элементов: {items.Count}{Environment.NewLine}Дата: {DateTime.Now:u}");
    }
}

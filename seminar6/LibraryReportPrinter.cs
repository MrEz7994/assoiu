namespace Seminar6;

public sealed class LibraryReportPrinter
{
    public void Print(IReadOnlyCollection<LibraryItem> items)
    {
        Console.WriteLine($"=== Отчёт: {items.Count} элементов ===");

        foreach (var item in items)
        {
            Console.WriteLine(item.GetDisplayInfo());
        }
    }
}

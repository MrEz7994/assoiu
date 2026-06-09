namespace Seminar6;

public abstract class LibraryItem
{
    protected LibraryItem(string title)
    {
        Title = title;
    }

    public string Title { get; }

    public virtual string GetDisplayInfo()
    {
        return Title;
    }
}

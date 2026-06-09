namespace Seminar6;

public sealed class Magazine : LibraryItem
{
    public Magazine(string title, int issueNumber) : base(title)
    {
        IssueNumber = issueNumber;
    }

    public int IssueNumber { get; }

    public override string GetDisplayInfo()
    {
        return $"Журнал: {Title}";
    }
}

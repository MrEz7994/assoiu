public class Developer
{
    public int Id { get; set; }
    public int DepartmentId { get; set; }
    public string Name { get; set; }

    private int _commits;

    public int Commits
    {
        get => _commits;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Количество коммитов не может быть отрицательным");
            }

            _commits = value;
        }
    }

    public Developer(int id, int departmentId, string name, int commits)
    {
        Id = id;
        DepartmentId = departmentId;
        Name = name;
        Commits = commits;
    }

    public Developer() : this(0, 0, "", 0)
    {
    }

    public override string ToString() => $"[{Id}] {Name} | отдел {DepartmentId} | коммитов {Commits}";
}

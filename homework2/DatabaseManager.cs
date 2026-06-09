using Microsoft.Data.Sqlite;

public class DatabaseManager
{
    private string _connectionString;

    public DatabaseManager(string dbPath)
    {
        _connectionString = $"Data Source={dbPath}";
    }

    public void InitializeDatabase(string depCsvPath, string devCsvPath)
    {
        CreateTables();

        if (GetAllDepartments().Count == 0 && File.Exists(depCsvPath))
        {
            ImportDepartmentsFromCsv(depCsvPath);
        }

        if (GetAllDevelopers().Count == 0 && File.Exists(devCsvPath))
        {
            ImportDevelopersFromCsv(devCsvPath);
        }
    }

    private void CreateTables()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText =
            @"CREATE TABLE IF NOT EXISTS dep (
                dep_id   INTEGER PRIMARY KEY AUTOINCREMENT,
                dep_name TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS dev (
                dev_id      INTEGER PRIMARY KEY AUTOINCREMENT,
                dep_id      INTEGER NOT NULL,
                dev_name    TEXT NOT NULL,
                dev_commits INTEGER NOT NULL,
                FOREIGN KEY (dep_id) REFERENCES dep(dep_id)
            );";
        cmd.ExecuteNonQuery();
    }

    private void ImportDepartmentsFromCsv(string path)
    {
        foreach (var line in File.ReadLines(path).Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split(';');
            if (parts.Length < 2)
            {
                continue;
            }

            using var conn = new SqliteConnection(_connectionString);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO dep (dep_id, dep_name) VALUES (@id, @name)";
            cmd.Parameters.AddWithValue("@id", int.Parse(parts[0]));
            cmd.Parameters.AddWithValue("@name", parts[1].Trim());
            cmd.ExecuteNonQuery();
        }
    }

    private void ImportDevelopersFromCsv(string path)
    {
        foreach (var line in File.ReadLines(path).Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split(';');
            if (parts.Length < 4)
            {
                continue;
            }

            using var conn = new SqliteConnection(_connectionString);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText =
                "INSERT INTO dev (dev_id, dep_id, dev_name, dev_commits) VALUES (@id, @depId, @name, @commits)";
            cmd.Parameters.AddWithValue("@id", int.Parse(parts[0]));
            cmd.Parameters.AddWithValue("@depId", int.Parse(parts[1]));
            cmd.Parameters.AddWithValue("@name", parts[2].Trim());
            cmd.Parameters.AddWithValue("@commits", int.Parse(parts[3]));
            cmd.ExecuteNonQuery();
        }
    }

    public List<Department> GetAllDepartments()
    {
        var result = new List<Department>();

        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT dep_id, dep_name FROM dep ORDER BY dep_id";
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new Department(reader.GetInt32(0), reader.GetString(1)));
        }

        return result;
    }

    public List<Developer> GetAllDevelopers()
    {
        var result = new List<Developer>();

        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT dev_id, dep_id, dev_name, dev_commits FROM dev ORDER BY dev_id";
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new Developer(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetString(2),
                reader.GetInt32(3)));
        }

        return result;
    }

    public Developer? GetDeveloperById(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT dev_id, dep_id, dev_name, dev_commits FROM dev WHERE dev_id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Developer(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetString(2),
                reader.GetInt32(3));
        }

        return null;
    }

    public List<Developer> GetDevelopersByDepartment(int depId)
    {
        var result = new List<Developer>();

        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT dev_id, dep_id, dev_name, dev_commits FROM dev WHERE dep_id = @depId ORDER BY dev_id";
        cmd.Parameters.AddWithValue("@depId", depId);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new Developer(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetString(2),
                reader.GetInt32(3)));
        }

        return result;
    }

    public void AddDeveloper(Developer developer)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO dev (dep_id, dev_name, dev_commits) VALUES (@depId, @name, @commits)";
        cmd.Parameters.AddWithValue("@depId", developer.DepartmentId);
        cmd.Parameters.AddWithValue("@name", developer.Name);
        cmd.Parameters.AddWithValue("@commits", developer.Commits);
        cmd.ExecuteNonQuery();
    }

    public void UpdateDeveloper(Developer developer)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText =
            "UPDATE dev SET dep_id = @depId, dev_name = @name, dev_commits = @commits WHERE dev_id = @id";
        cmd.Parameters.AddWithValue("@id", developer.Id);
        cmd.Parameters.AddWithValue("@depId", developer.DepartmentId);
        cmd.Parameters.AddWithValue("@name", developer.Name);
        cmd.Parameters.AddWithValue("@commits", developer.Commits);
        cmd.ExecuteNonQuery();
    }

    public void DeleteDeveloper(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM dev WHERE dev_id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public (string[] Columns, List<string[]> Rows) ExecuteQuery(string sql)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        using var reader = cmd.ExecuteReader();

        var columns = new string[reader.FieldCount];
        for (int i = 0; i < reader.FieldCount; i++)
        {
            columns[i] = reader.GetName(i);
        }

        var rows = new List<string[]>();
        while (reader.Read())
        {
            var row = new string[reader.FieldCount];
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[i] = reader.GetValue(i)?.ToString() ?? "";
            }

            rows.Add(row);
        }

        return (columns, rows);
    }

    public void ExportToCsv(string depPath, string devPath)
    {
        var depLines = new List<string> { "dep_id;dep_name" };
        foreach (var dep in GetAllDepartments())
        {
            depLines.Add($"{dep.Id};{dep.Name}");
        }
        File.WriteAllLines(depPath, depLines);

        var devLines = new List<string> { "dev_id;dep_id;dev_name;dev_commits" };
        foreach (var dev in GetAllDevelopers())
        {
            devLines.Add($"{dev.Id};{dev.DepartmentId};{dev.Name};{dev.Commits}");
        }
        File.WriteAllLines(devPath, devLines);
    }
}

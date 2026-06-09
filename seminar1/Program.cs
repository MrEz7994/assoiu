using System;
using System.Globalization;

Console.WriteLine("АКГ-ПЗ");
Console.WriteLine();

Console.Write("Введите количество команд: ");
int n = int.Parse(Console.ReadLine()!);
Console.WriteLine();

string[] teams = new string[n];
double[] speeds = new double[n];

InputData(teams, speeds, n);

Console.WriteLine("--- СТАТИСТИКА ---");
PrintStatistics(teams, speeds, n);
Console.WriteLine();

Console.WriteLine("--- ИСХОДНАЯ ТАБЛИЦА ---");
PrintTable(teams, speeds, n, false);
Console.WriteLine();

string[] sortedTeams = new string[n];
double[] sortedSpeeds = new double[n];
CopyData(teams, speeds, sortedTeams, sortedSpeeds, n);

BubbleSortDescending(sortedTeams, sortedSpeeds, n);

Console.WriteLine("--- ИТОГ ПОСЛЕ СОРТИРОВКИ ---");
PrintTable(sortedTeams, sortedSpeeds, n, true);
Console.WriteLine();

FilterByMinSpeed(sortedTeams, sortedSpeeds, n);

Console.WriteLine();
Console.Write("Нажмите Enter для выхода.");
Console.ReadLine();

static void InputData(string[] teams, double[] speeds, int n)
{
    for (int i = 0; i < n; i++)
    {
        Console.WriteLine($"Участник #{i + 1}");
        Console.Write("Команда: ");
        teams[i] = Console.ReadLine() ?? string.Empty;
        Console.Write("Средняя скорость (км/ч): ");
        speeds[i] = ReadDouble();
        Console.WriteLine();
    }
}

static void PrintStatistics(string[] teams, double[] speeds, int n)
{
    double sum = 0;
    for (int i = 0; i < n; i++)
    {
        sum += speeds[i];
    }

    double average = sum / n;

    double maxSpeed = speeds[0];
    double minSpeed = speeds[0];
    string leader = teams[0];
    string slowest = teams[0];

    for (int i = 0; i < n; i++)
    {
        if (speeds[i] > maxSpeed)
        {
            maxSpeed = speeds[i];
            leader = teams[i];
        }

        if (speeds[i] < minSpeed)
        {
            minSpeed = speeds[i];
            slowest = teams[i];
        }
    }

    Console.WriteLine($"Средняя скорость: {FormatSpeed(average)} км/ч");
    Console.WriteLine($"Лидер: {leader} ({FormatSpeed(maxSpeed)} км/ч)");
    Console.WriteLine($"Самый медленный: {slowest} ({FormatSpeed(minSpeed)} км/ч)");
    Console.WriteLine($"Разница темпов: {FormatSpeed(maxSpeed - minSpeed)} км/ч");
}

static void PrintTable(string[] teams, double[] speeds, int n, bool showPositions)
{
    Console.WriteLine("------------------------------------------------");
    if (showPositions)
    {
        Console.WriteLine("| Поз. | Команда              | Скорость (км/ч) |");
    }
    else
    {
        Console.WriteLine("| Команда              | Скорость (км/ч) |");
    }
    Console.WriteLine("------------------------------------------------");

    for (int i = 0; i < n; i++)
    {
        if (showPositions)
        {
            Console.WriteLine($"| {i + 1,4} | {teams[i],-20} | {FormatSpeed(speeds[i]),15} |");
        }
        else
        {
            Console.WriteLine($"| {teams[i],-20} | {FormatSpeed(speeds[i]),15} |");
        }
    }

    Console.WriteLine("------------------------------------------------");
}

static void BubbleSortDescending(string[] teams, double[] speeds, int n)
{
    for (int i = 0; i < n - 1; i++)
    {
        for (int j = 0; j < n - i - 1; j++)
        {
            if (speeds[j] < speeds[j + 1])
            {
                double tempSpeed = speeds[j];
                speeds[j] = speeds[j + 1];
                speeds[j + 1] = tempSpeed;

                string tempTeam = teams[j];
                teams[j] = teams[j + 1];
                teams[j + 1] = tempTeam;
            }
        }
    }
}

static void CopyData(string[] sourceTeams, double[] sourceSpeeds, string[] targetTeams, double[] targetSpeeds, int n)
{
    for (int i = 0; i < n; i++)
    {
        targetTeams[i] = sourceTeams[i];
        targetSpeeds[i] = sourceSpeeds[i];
    }
}

static void FilterByMinSpeed(string[] teams, double[] speeds, int n)
{
    Console.WriteLine("--- ДОПОЛНИТЕЛЬНАЯ ФИЛЬТРАЦИЯ ПО СКОРОСТИ ---");
    Console.Write("Введите минимальную скорость (км/ч): ");
    double minSpeed = ReadDouble();
    Console.WriteLine();
    Console.WriteLine($"Команды со скоростью > {FormatSpeed(minSpeed)} км/ч:");

    int count = 0;
    for (int i = 0; i < n; i++)
    {
        if (speeds[i] > minSpeed)
        {
            Console.WriteLine($"- {teams[i]} ({FormatSpeed(speeds[i])} км/ч)");
            count++;
        }
    }

    Console.WriteLine();
    Console.WriteLine($"Отобрано команд: {count}");
}

static double ReadDouble()
{
    string value = (Console.ReadLine() ?? string.Empty).Trim().Replace(',', '.');
    return double.Parse(value, CultureInfo.InvariantCulture);
}

static string FormatSpeed(double value)
{
    return value.ToString("F2", CultureInfo.InvariantCulture);
}

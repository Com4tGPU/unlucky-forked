/* Color Code:
 * Yellow: Special
 * White: Info
 * Blue: Prompt
 * Green: Success
 * Red: Error
 * DarkCyan: Wait
 * Yellow: Warning
 * Cyan: Confirmation
 */

// Welcome screen
using System.Text.Json;
using System.Text.Json.Nodes;

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("-= unlucky =-");
Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine("A simple C# Console App project that shows all occurrences of Friday the 13th within a certain range of two dates.");
WaitForInput();
Console.Clear();

// Create Range: First Date
DateOnly start = AskForDate("First date of range", "yyyyMM").AddDays(12);
string startFormatted = start.ToString("yyyy-MM");
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"[SUCCESS] First date of range: {startFormatted}");
WaitForInput();
Console.Clear();

// Create Range: Last Date
DateOnly end = AskForDate("Last date of range", "yyyyMM").AddDays(12);
string endFormatted = end.ToString("yyyy-MM");
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"[SUCCESS] Last date of range: {endFormatted}");
WaitForInput();
Console.Clear();

Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine($"Searching from range: {startFormatted} - {endFormatted}");
WaitForInput(2);

// Date searching
int total = 0;
List<DateOnly> results = [];
Console.ForegroundColor = ConsoleColor.White;
for (DateOnly date = start; date <= end;) // Increases months instead of days to save time
{
    if (date.DayOfWeek == DayOfWeek.Friday) // Checks if Friday
    {
        Console.WriteLine($"{date:yyyy-MM}");
        results.Add(date);
        total++; // Increments the friday count since it has found a Friday 13th
    }
    date = date.AddMonths(1);
}
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"[SUCCESS] Searched withing range of {startFormatted} - {endFormatted} and found {total} total of Friday 13ths.");

// Save to file
Save:
string path = AskForString("\nPath to save results (enter nothing to not save)");
Search search;
if (!(path == ""))
{
    Console.WriteLine($"Saving to: {path}");
    WaitForInput(2);
    string label = AskForString("Label for results (enter nothing for default label):");
    if (label == "")
    {
        search = new(start, end, results);
    }
    else
    {
        search = new(label, start, end, results);
    }
    string json = JsonSerializer.Serialize(search, new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
    });
    try
    {
        File.WriteAllText(path, json);
    }
    catch (Exception e)
    {
        Error(e.Message);
        goto Save;
    }
}
else
{
    if (KeyPressConfirmation("Are you sure you don't want to save results to a file? (y = don't save; n = save)", "If you don't save your results, they will be lost", 1000) == 'n')
        goto Save;
}

// Exit screen
Console.Clear();
WaitForInput(0, "exit");

static DateOnly AskForDate(string prompt, string format)
{
    for (; ; )
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write($"[PROMPT] {prompt} [{format}]: ");
        string? input = Console.ReadLine();
        if (DateOnly.TryParseExact(input, format, out DateOnly result))
            return result;
        else
        {
            Error("Invalid Date.");
        }
    }
}
static string AskForString(string label)
{
    for (; ; )
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write($"[PROMPT] {label}: ");
        string? input = Console.ReadLine();
        if (input == null)
        {
            Error("Input cannot be null.");
            Console.Clear();
            continue;
        }
        return input;
    }
}
static char KeyPressConfirmation(string label, string? warning = null, int timeout = 0, string options = "yn", char? @default = null)
{
    if (!(warning == null))
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[WARNING] {warning}");
        Thread.Sleep(timeout);
    }
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write($"[CONFIRMATION] {label} [{options}]... ");
    ConsoleKeyInfo confirmation = Console.ReadKey();
    if (options.Contains(confirmation.KeyChar))
        return confirmation.KeyChar;
    else if (@default == null)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("[INVALID] Invalid option.");
        WaitForInput(1);
        return KeyPressConfirmation(label, warning, timeout, options, @default);
    }
    else
        return @default.Value;
}
static void WaitForInput(int appendLines = 0, string action = "continue")
{
    Console.ForegroundColor = ConsoleColor.DarkCyan;
    Console.Write($"[WAIT] Press any key to {action}... ");
    Console.ReadKey();
    for (int i = 0; i < appendLines; i++)
    {
        Console.WriteLine();
    }
}
<<<<<<< HEAD:src/unlucky/Program.cs
=======
static void Error(string error, int appendLines = 0, string action = "continue")
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"[ERROR] {error}");
    WaitForInput(appendLines, action);
}
class Search
{
    public string Label { get; set; } = "";
    public DateTime TimeStamp { get; set; }
    public DateOnly Start { get; set; }
    public DateOnly End { get; set; }
    public List<DateOnly> Results { get; set; } = [];
    public Search(DateOnly start, DateOnly end, List<DateOnly> results)
    {
        DateTime timeStamp = DateTime.UtcNow;
        Label = $"unlucky search results {timeStamp:F} UTC";
        TimeStamp = timeStamp;
        Start = start;
        End = end;
        Results = results;
    }
    public Search(string label, DateOnly start, DateOnly end, List<DateOnly> results)
    {
        Label = label;
        TimeStamp = DateTime.UtcNow;
        Start = start;
        End = end;
        Results = results;
    }
}
>>>>>>> origin/main:unlucky/Program.cs

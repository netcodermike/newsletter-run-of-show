using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or ArithmeticException or IndexOutOfRangeException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static object Analyze(JsonElement input)
{
    var culture = System.Globalization.CultureInfo.InvariantCulture;
    const string fullFormat = "yyyy-MM-dd'T'HH:mm:sszzz";
    string? publishText = input.GetProperty("publish_at").GetString();
    if (publishText?.EndsWith('Z') == true) publishText = publishText[..^1] + "+00:00";
    string[] publishFormats = { fullFormat, "yyyy-MM-dd'T'HH:mmzzz" };
    if (!DateTimeOffset.TryParseExact(publishText, publishFormats, culture,
        System.Globalization.DateTimeStyles.None, out var publish))
        throw new ArgumentException("Use an ISO 8601 publish time with an explicit UTC offset, such as 2026-11-27T10:00:00-05:00.");

    var milestones = new List<(string Name, string Owner, int Lead)>();
    foreach (var row in input.GetProperty("milestones").EnumerateArray())
    {
        string? name = row.GetProperty("name").GetString()?.Trim();
        string? owner = row.GetProperty("owner").GetString()?.Trim();
        int lead = row.GetProperty("minutes_before").GetInt32();
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(owner) || lead < 0)
            throw new ArgumentException("Each milestone needs a name, owner, and nonnegative whole number of minutes before publication.");
        milestones.Add((name, owner, lead));
    }
    if (milestones.Count == 0) throw new ArgumentException("Supply at least one milestone.");

    var agenda = milestones.OrderByDescending(item => item.Lead).Select(item => new
    {
        name = item.Name, owner = item.Owner, minutes_before = item.Lead,
        due_at = publish.AddMinutes(-item.Lead).ToString(fullFormat, culture),
    }).ToArray();
    return new
    {
        publish_at = publish.ToString(fullFormat, culture),
        lead_minutes = agenda[0].minutes_before,
        agenda,
    };
}

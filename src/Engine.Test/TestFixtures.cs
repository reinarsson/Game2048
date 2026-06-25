using System.Text.Json;

namespace Engine.Test;

internal static class TestFixtures
{
    private static readonly Dictionary<string, List<List<int?>>> Data = Load();

    public static Board GetBoard(string key) =>
        new([.. Data[key].Select(row => (List<int?>)[.. row])]);

    private static Dictionary<string, List<List<int?>>> Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "data.json");
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<Dictionary<string, List<List<int?>>>>(json)
            ?? throw new InvalidOperationException("Failed to load test fixtures.");
    }
}

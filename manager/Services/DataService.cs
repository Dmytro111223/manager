using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using manager.Models;

namespace manager.Services;

public static class DataService
{
    private static readonly string FilePath = "transactions.json";

    public static void Save(List<Transaction> transactions)
    {
        var json = JsonSerializer.Serialize(transactions);
        File.WriteAllText(FilePath, json);
    }

    public static List<Transaction> Load()
    {
        if (!File.Exists(FilePath)) return new List<Transaction>();
        var json = File.ReadAllText(FilePath);
        return JsonSerializer.Deserialize<List<Transaction>>(json) ?? new List<Transaction>();
    }
}
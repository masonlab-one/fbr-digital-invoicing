using MasonLab.Fbr.DigitalInvoicing.Domain;
using MasonLab.Fbr.DigitalInvoicing.Infrastructure;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MasonLab.Fbr.DigitalInvoicing.Tests;

/// <summary>Loads the language-neutral conformance kit copied next to the test assembly.</summary>
internal static class Kit
{
    private static string Root => Path.Combine(AppContext.BaseDirectory, "kit");

    public static IEnumerable<object[]> ScenarioIds() =>
        Directory.GetFiles(Path.Combine(Root, "scenarios"), "SN*.json").Select(Path.GetFileNameWithoutExtension).Order().Select(id => new object[] { id! });

    public static JsonObject ScenarioInvoiceNode(string id) =>
        JsonNode.Parse(File.ReadAllText(Path.Combine(Root, "scenarios", id + ".json")))!["invoice"]!.AsObject();

    public static FbrInvoice ToInvoice(JsonNode node) => node.Deserialize<FbrInvoice>(FbrDiClient.Json)!;

    public static FbrInvoice Scenario(string id) => ToInvoice(ScenarioInvoiceNode(id));

    public static IEnumerable<object[]> Vectors(string group)
    {
        var doc = JsonNode.Parse(File.ReadAllText(Path.Combine(Root, "vectors", "invalid.json")))!;
        return doc[group]!.AsArray().Select(c => new object[] { c!["id"]!.GetValue<string>() });
    }

    public static (FbrInvoice Invoice, string Rule, string? FbrCode) Vector(string group, string caseId)
    {
        var doc = JsonNode.Parse(File.ReadAllText(Path.Combine(Root, "vectors", "invalid.json")))!;
        var c = doc[group]!.AsArray().Single(x => x!["id"]!.GetValue<string>() == caseId)!;
        var inv = ScenarioInvoiceNode(c["base"]!.GetValue<string>());
        foreach (var (path, value) in c["set"]!.AsObject())
            Set(inv, path.Split('.'), value?.DeepClone());
        return (ToInvoice(inv), c["rule"]!.GetValue<string>(), c["fbrErrorCode"]?.GetValue<string>());
    }

    private static void Set(JsonNode node, string[] path, JsonNode? value)
    {
        for (var i = 0; i < path.Length - 1; i++)
            node = int.TryParse(path[i], out var idx) ? node[idx]! : node[path[i]]!;
        var last = path[^1];
        if (int.TryParse(last, out var j)) node.AsArray()[j] = value;
        else node.AsObject()[last] = value;
    }
}

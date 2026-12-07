using System.ComponentModel;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

public record Nice(string Name, string Gift);
public record Naughty(string Name, string Reason);
public record NeedsSantaApproval(string Name, string Note);
public record NotFound(string Name);

// C# 15 union: a CheckResult is exactly one of these four cases.
public union CheckResult(Nice, Naughty, NeedsSantaApproval, NotFound);

[McpServerToolType]
public static class NaughtyList
{
    private static readonly Dictionary<string, CheckResult> List = new(StringComparer.OrdinalIgnoreCase)
    {
        ["kevin"] = new NeedsSantaApproval("Kevin", "Shipped to prod on a Friday, but fixed it before dinner."),
        ["ada"] = new Nice("Ada", "A shiny new analytical engine"),
        ["grace"] = new Nice("Grace", "A fresh pack of nanosecond wires"),
        ["alice"] = new Nice("Alice", "A fresh set of encryption keys"),
        ["bobby"] = new Naughty("Bobby", "Dropped the students table. Again."),
        ["mallory"] = new Naughty("Mallory", "Tampered with the reindeer manifest"),
        ["matt"] = new NeedsSantaApproval("Matt", "Started C# Advent, but is writing more Python and C++ these days"),
        ["calvin"] = new Nice("Calvin", "Kept C# Advent going in 2026")
    };

    public static CheckResult Lookup(string name) =>
        List.TryGetValue(name.Trim(), out var result) ? result : new NotFound(name);

    [McpServerTool(Name = "check_naughty_list"), Description("Check whether a person is on Santa's nice or naughty list.")]
    public static CallToolResult CheckNaughtyList([Description("The person's first name.")] string name) =>
        // No default arm: add a case to CheckResult and this switch stops compiling until you handle it.
        Lookup(name) switch
        {
            Nice n => Text($"🎁 {n.Name} is NICE! Santa is bringing: {n.Gift}."),
            Naughty n => Text($"🪨 {n.Name} is NAUGHTY. Reason: {n.Reason}"),
            NeedsSantaApproval n => Text(
                $"⏸️ {n.Name} needs Santa's approval. A human must confirm before any gift is decided. Note: {n.Note}"),
            NotFound n => Text($"No list entry for '{n.Name}'.", isError: true),
        };

    private static CallToolResult Text(string text, bool isError = false) => new()
    {
        Content = [new TextContentBlock { Text = text }],
        IsError = isError,
    };
}

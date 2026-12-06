using System.ComponentModel;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

[McpServerToolType]
public static class NaughtyList
{
    // Exact full name first ("Kevin G."), then first name ("Kevin"). First names are unique in the list.
    public static CheckResult Lookup(string name)
    {
        name = name.Trim();
        if (SantasList.Entries.TryGetValue(name, out var result))
            return result;

        var key = SantasList.Entries.Keys.FirstOrDefault(k => k.StartsWith(name + " ", StringComparison.OrdinalIgnoreCase));
        return key is null ? new NotFound(name) : SantasList.Entries[key];
    }

    [McpServerTool(Name = "check_naughty_list"), Description("Check whether a person is on Santa's nice or naughty list.")]
    public static CallToolResult CheckNaughtyList([Description("The person's name, such as \"Kevin G.\" or \"Kevin\".")] string name)
    {
        var result = Lookup(name);
        return Text(Describe(result), isError: result is NotFound);
    }

    [McpServerTool(Name = "pull_list"), Description("Pull Santa's whole list: every person and their nice or naughty status.")]
    public static CallToolResult PullList() =>
        Text(string.Join("\n", SantasList.Entries.Values.Select(Describe)));

    private static string Describe(CheckResult result) =>
        // No default arm: add a case to CheckResult and this switch stops compiling until you handle it.
        result switch
        {
            Nice n => $"🎁 {n.Name} is NICE! Santa is bringing: {n.Gift}.",
            Naughty n => $"🪨 {n.Name} is NAUGHTY. Reason: {n.Reason}",
            NeedsSantaApproval n =>
                $"⏸️ {n.Name} needs Santa's approval. A human must confirm before any gift is decided. Note: {n.Note}",
            NotFound n => $"No list entry for '{n.Name}'.",
        };

    private static CallToolResult Text(string text, bool isError = false) => new()
    {
        Content = [new TextContentBlock { Text = text }],
        IsError = isError,
    };
}

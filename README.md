# Naughty List MCP

A small MCP server (stdio) in .NET 11 and C# 15. It shows how a union type and an exhaustive `switch` keep a human in the loop.

## The point

`CheckResult` is a C# 15 union:

```csharp
public union CheckResult(Nice, Naughty, NeedsSantaApproval, NotFound);
```

The tool maps each case with a `switch` that has **no default arm**. The project promotes `CS8509` (non-exhaustive switch) to an error. If you add a new case, such as `CoalOnly`, the build fails until you decide how the tool handles it:

```text
error CS8509: The switch expression does not handle all possible values of its input type
(it is not exhaustive). For example, the pattern 'CoalOnly' is not covered.
```

`NeedsSantaApproval` returns no gift. It tells the client that a human must confirm.

## Tool

`check_naughty_list(name)` takes a full name (`Kevin G.`) or a first name (`Kevin`). The lookup ignores case.

`pull_list()` returns the whole list.

The list is in `src/SantasList.cs`: 150 people, each one Nice, Naughty or NeedsSantaApproval. Some examples:

| Name | Result |
| --- | --- |
| `Kevin G.` | NeedsSantaApproval |
| `Anton Z.`, `Arjun L.` | Nice (with a gift) |
| `Aisha T.`, `Grace Z.` | Naughty (with a silly reason) |
| anything else | NotFound (`isError: true`) |

## Run

Requires the .NET 11 SDK.

```sh
dotnet run --project src
```

The server reads JSON-RPC on stdin and writes it on stdout. Logs go to stderr. Normally an MCP client starts it for you.

## VS Code

Create `.vscode/mcp.json` in your workspace:

```json
{
  "servers": {
    "naughty-list": {
      "type": "stdio",
      "command": "dotnet",
      "args": ["run", "--project", "/absolute/path/to/naughty-list-mcp/src"]
    }
  }
}
```

Start the server from the `mcp.json` CodeLens, then ask Copilot Chat in Agent mode: "Is kevin on the naughty list?"

## Claude Code

```sh
claude mcp add naughty-list -- dotnet run --project /absolute/path/to/naughty-list-mcp/src
```

## Claude Desktop

Add this to `claude_desktop_config.json`:

```json
{
  "mcpServers": {
    "naughty-list": {
      "command": "dotnet",
      "args": ["run", "--project", "/absolute/path/to/naughty-list-mcp/src"]
    }
  }
}
```

# Start Claude Code with only the naughty-list MCP server and no built-in tools,
# from an empty folder, so it can't read the code: it can only call the MCP tools.
$project = Join-Path $PSScriptRoot 'src'
$demoDir = Join-Path $env:TEMP 'naughty-list-demo'
New-Item -ItemType Directory -Force $demoDir | Out-Null

# Build once here. The MCP server starts with --no-build, so a running copy that locks bin\ can't stall startup.
# CopyRetryCount=0 fails fast if bin\ is locked; the last good build is used.
dotnet build $project -v q -nologo -p:CopyRetryCount=0 | Out-Null
if ($LASTEXITCODE -ne 0) { Write-Warning 'Build failed or bin\ is locked; using the last build.' }

$mcp = @{
    mcpServers = @{
        'naughty-list' = @{ type = 'stdio'; command = 'dotnet'; args = @('run', '--no-build', '--project', $project) }
    }
}
$mcpFile = Join-Path $demoDir 'naughty-list.mcp.json'
# WriteAllText writes UTF-8 without a BOM in Windows PowerShell 5.1 and PowerShell 7.
[IO.File]::WriteAllText($mcpFile, ($mcp | ConvertTo-Json -Depth 5))

Push-Location $demoDir
try {
    claude --mcp-config $mcpFile --strict-mcp-config --tools= @args  # "--tools=" means no built-in tools; PowerShell 5.1 drops a bare ""
}
finally {
    Pop-Location
}

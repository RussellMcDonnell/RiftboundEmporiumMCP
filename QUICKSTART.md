# Quick Start Guide

This guide will get you up and running with the Riftbound Emporium MCP Server in VS Code in under 5 minutes.

## Prerequisites Check

Before starting, ensure you have:
- [ ] .NET 9.0 SDK installed - Run `dotnet --version` (should show 9.x.x)
- [ ] VS Code installed with GitHub Copilot extension
- [ ] Inventory Management API running at http://localhost:5000

## Quick Setup (VS Code - Local)

### Step 1: Build the Project

```powershell
cd c:\git\RiftboundEmporiumMCP
dotnet build
```

### Step 2: Configure VS Code

1. Open VS Code Settings (Ctrl+Shift+P → "Preferences: Open User Settings (JSON)")

2. Add this configuration:

```json
{
  "github.copilot.chat.mcp.enabled": true,
  "github.copilot.chat.mcp.servers": {
    "riftbound-emporium": {
      "command": "dotnet",
      "args": ["run", "--project", "c:\\git\\RiftboundEmporiumMCP"],
      "env": {
        "INVENTORY_API_URL": "http://localhost:5000"
      }
    }
  }
}
```

3. Save and restart VS Code

### Step 3: Test It

Open GitHub Copilot Chat in VS Code and try:

```
@workspace list all products
```

You should see product data from your inventory API!

## Quick Setup (VS Code - Podman)

### Step 1: Build Container

```powershell
cd c:\git\RiftboundEmporiumMCP
podman build -t riftbound-emporium-mcp .
```

### Step 2: Test Container

```powershell
# Quick test - should show "RiftboundEmporiumMCP server starting..." in stderr
podman run -i --rm riftbound-emporium-mcp 2>&1 | Select-Object -First 5
```

Press Ctrl+C to stop.

### Step 3: Configure VS Code

Add this to VS Code settings.json:

```json
{
  "github.copilot.chat.mcp.enabled": true,
  "github.copilot.chat.mcp.servers": {
    "riftbound-emporium": {
      "command": "podman",
      "args": ["run", "-i", "--rm", "riftbound-emporium-mcp"]
    }
  }
}
```

Restart VS Code and test with Copilot Chat.

## Troubleshooting

### "dotnet: command not found"
**Solution:** Install .NET 9.0 SDK from https://dotnet.microsoft.com/download

### "Build failed"
**Solution:** Make sure you're in the correct directory (`c:\git\RiftboundEmporiumMCP`) and run `dotnet restore` first

### "Server can't connect to API"
**Solution:** 
- Verify API is running: Open http://localhost:5000/swagger in browser
- Check if firewall is blocking
- From Podman: Use `http://host.containers.internal:5000`

### "Tools not appearing in Copilot"
**Solution:**
1. Verify settings.json is correct
2. Restart VS Code completely
3. Check Output panel → "MCP Servers" for errors
4. Ensure `github.copilot.chat.mcp.enabled` is `true`

## Next Steps

- See [README.md](README.md) for complete documentation
- Try all 17 available tools (list_products, create_sale, create_delivery, etc.)
- Set up custom API URLs for different environments
- Explore advanced Podman deployment options

## Example Prompts to Try

```
@workspace Show me the first 10 products

@workspace Search for products containing "Magic"

@workspace Create a test product called "Black Lotus" as a Card type

@workspace List recent sales

@workspace Show me all deliveries from this month

@workspace Create an inventory adjustment for product [id] with quantity 5
```

## Getting Help

- **VS Code Issues:** Check Output → MCP Servers for detailed logs
- **API Issues:** Check http://localhost:5000/swagger for API status
- **Container Issues:** Run `podman logs [container-id]` for debug output

Happy inventory management! 🎉

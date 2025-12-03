# Riftbound Emporium MCP Server - Setup Script
# Run this script to verify prerequisites and set up the MCP server

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "Riftbound Emporium MCP Server - Setup" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Check .NET SDK
Write-Host "Checking .NET SDK..." -ForegroundColor Yellow
try {
    $dotnetVersion = dotnet --version
    Write-Host "✓ .NET SDK found: $dotnetVersion" -ForegroundColor Green
    
    if ($dotnetVersion -notmatch '^9\.') {
        Write-Host "⚠ Warning: .NET 9.0 is recommended (you have $dotnetVersion)" -ForegroundColor Yellow
    }
} catch {
    Write-Host "✗ .NET SDK not found!" -ForegroundColor Red
    Write-Host "  Please install .NET 9.0 SDK from: https://dotnet.microsoft.com/download" -ForegroundColor Red
    exit 1
}

Write-Host ""

# Check if in correct directory
if (-not (Test-Path "RiftboundEmporiumMCP.csproj")) {
    Write-Host "✗ Error: Please run this script from the RiftboundEmporiumMCP directory" -ForegroundColor Red
    exit 1
}

Write-Host "✓ Project directory verified" -ForegroundColor Green
Write-Host ""

# Restore packages
Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Package restore failed!" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Packages restored" -ForegroundColor Green
Write-Host ""

# Build project
Write-Host "Building project..." -ForegroundColor Yellow
dotnet build -c Release
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Build failed!" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Build successful" -ForegroundColor Green
Write-Host ""

# Check for Inventory API
Write-Host "Checking Inventory API..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5000/swagger" -TimeoutSec 2 -ErrorAction Stop
    Write-Host "✓ Inventory API is running at http://localhost:5000" -ForegroundColor Green
} catch {
    Write-Host "⚠ Warning: Inventory API not reachable at http://localhost:5000" -ForegroundColor Yellow
    Write-Host "  Make sure your Inventory Management API is running before using the MCP server" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "Setup Complete!" -ForegroundColor Green
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Cyan
Write-Host "1. Configure VS Code with the MCP server" -ForegroundColor White
Write-Host "   - Open VS Code settings (Ctrl+Shift+P → 'Preferences: Open User Settings (JSON)')" -ForegroundColor White
Write-Host "   - Copy content from vscode-settings-example.json" -ForegroundColor White
Write-Host "   - Restart VS Code" -ForegroundColor White
Write-Host ""
Write-Host "2. Test the server locally (optional):" -ForegroundColor White
Write-Host "   dotnet run" -ForegroundColor Gray
Write-Host ""
Write-Host "3. Or build a container:" -ForegroundColor White
Write-Host "   podman build -t riftbound-emporium-mcp ." -ForegroundColor Gray
Write-Host ""
Write-Host "For detailed instructions, see:" -ForegroundColor Cyan
Write-Host "- QUICKSTART.md (5-minute guide)" -ForegroundColor White
Write-Host "- README.md (complete documentation)" -ForegroundColor White
Write-Host ""

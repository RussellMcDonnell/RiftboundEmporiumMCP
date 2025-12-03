# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /source

# Copy csproj and restore dependencies
COPY *.csproj .
RUN dotnet restore

# Copy everything else and build
COPY . .
RUN dotnet publish -c Release -o /app --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:9.0
WORKDIR /app
COPY --from=build /app .

# Set environment variable for API URL (can be overridden at runtime)
ENV INVENTORY_API_URL=http://localhost:5000

ENTRYPOINT ["dotnet", "RiftboundEmporiumMCP.dll"]

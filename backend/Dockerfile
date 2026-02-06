# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY TradingPlatform.sln .
COPY src/TradingPlatform.Domain/*.csproj ./src/TradingPlatform.Domain/
COPY src/TradingPlatform.Application/*.csproj ./src/TradingPlatform.Application/
COPY src/TradingPlatform.Infrastructure/*.csproj ./src/TradingPlatform.Infrastructure/
COPY src/TradingPlatform.API/*.csproj ./src/TradingPlatform.API/

# Restore dependencies
RUN dotnet restore

# Copy all source code
COPY . .

# Build the application
WORKDIR /src/src/TradingPlatform.API
RUN dotnet build -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 5000
ENTRYPOINT ["dotnet", "TradingPlatform.API.dll"]

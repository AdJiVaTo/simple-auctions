# Bygger och publicerar vårt .NET-API.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY SimpleAuctions/ SimpleAuctions/
RUN dotnet publish SimpleAuctions/SimpleAuctions.csproj -c Release -o /publish

# Skapar miljön där API:et ska köras.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /publish/ .

# Startar API:et på porten som Render anger.
CMD ["sh", "-c", "export ASPNETCORE_URLS=http://0.0.0.0:${PORT:-10000}; exec dotnet SimpleAuctions.dll"]
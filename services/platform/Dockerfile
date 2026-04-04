# -----------------------------
# 1. Build Stage
# -----------------------------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Now paths are LOCAL (no services/platform prefix)
COPY PlatformService/PlatformService.csproj PlatformService/
RUN dotnet restore PlatformService/PlatformService.csproj

COPY . .

RUN dotnet publish PlatformService/PlatformService.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# -----------------------------
# 2. Runtime Stage
# -----------------------------
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app

RUN adduser --disabled-password --gecos "" appuser
USER appuser

COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "PlatformService.dll"]
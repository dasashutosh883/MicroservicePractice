# -----------------------------
# 1. Build Stage
# -----------------------------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Now paths are LOCAL (no services/Command prefix)
COPY CommandService/CommandService.csproj CommandService/
RUN dotnet restore CommandService/CommandService.csproj

COPY . .

RUN dotnet publish CommandService/CommandService.csproj \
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
ENV ASPNETCORE_URLS=http://+:8082
EXPOSE 8082

ENTRYPOINT ["dotnet", "CommandService.dll"]
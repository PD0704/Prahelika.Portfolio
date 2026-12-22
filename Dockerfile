# ---------- Stage 1: build with the full .NET SDK ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only the project file first and restore packages.
# Docker caches this layer, so packages aren't downloaded again unless the .csproj changes.
COPY Prahelika.Portfolio.Web/Prahelika.Portfolio.Web.csproj Prahelika.Portfolio.Web/
RUN dotnet restore Prahelika.Portfolio.Web/Prahelika.Portfolio.Web.csproj

# Now copy the rest of the website and publish it
COPY Prahelika.Portfolio.Web/ Prahelika.Portfolio.Web/
RUN dotnet publish Prahelika.Portfolio.Web/Prahelika.Portfolio.Web.csproj -c Release -o /app/publish --no-restore

# ---------- Stage 2: run with the small runtime-only image ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# Run as a normal user, not as root
USER $APP_UID

ENTRYPOINT ["dotnet", "Prahelika.Portfolio.Web.dll"]
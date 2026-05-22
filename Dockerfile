# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env
WORKDIR /app

# Copy csproj and restore as distinct layers
COPY MikuChat.csproj ./
RUN dotnet restore

# Copy everything else and build
COPY . ./
RUN dotnet publish -c Release -o out

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build-env /app/out .

# Expose port (ASP.NET Core 8.0 default is 8080)
EXPOSE 8080

# Run under port assigned by Render, default to 8080
CMD ["sh", "-c", "dotnet MikuChat.dll --urls http://0.0.0.0:${PORT:-8080}"]

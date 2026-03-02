# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj files
COPY ["Ged.API/Ged.API.csproj", "Ged.API/"]
COPY ["Ged.Application/Ged.Application.csproj", "Ged.Application/"]
COPY ["Ged.Infrastructure/Ged.Infrastructure.csproj", "Ged.Infrastructure/"]
COPY ["Ged.Domain/Ged.Domain.csproj", "Ged.Domain/"]

# Restore dependencies
RUN dotnet restore "Ged.API/Ged.API.csproj"

# Copy everything else
COPY . .

# Build
WORKDIR "/src/Ged.API"
RUN dotnet build "Ged.API.csproj" -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "Ged.API.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Ged.API.dll"]

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["TechWavePortal/TechWavePortal.csproj", "TechWavePortal/"]
COPY ["TechWavePortal.Api/TechWavePortal.Api.csproj", "TechWavePortal.Api/"]
COPY ["TechWavePortal.Tests/TechWavePortal.Tests.csproj", "TechWavePortal.Tests/"]

RUN dotnet restore "TechWavePortal/TechWavePortal.csproj"

COPY . .
WORKDIR "/src/TechWavePortal"
RUN dotnet publish "TechWavePortal.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TechWavePortal.dll"]
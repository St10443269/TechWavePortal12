# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["TechWavePortal.Api/TechWavePortal.Api.csproj", "TechWavePortal.Api/"]
COPY ["TechWavePortal/TechWavePortal.csproj", "TechWavePortal/"]
COPY ["TechWavePortal.Tests/TechWavePortal.Tests.csproj", "TechWavePortal.Tests/"]

RUN dotnet restore "TechWavePortal.Api/TechWavePortal.Api.csproj"

COPY . .
WORKDIR "/src/TechWavePortal.Api"
RUN dotnet publish "TechWavePortal.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TechWavePortal.Api.dll"]
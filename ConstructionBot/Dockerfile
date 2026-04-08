FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ConstructionBot.Api/ConstructionBot.Api.csproj", "ConstructionBot.Api/"]
COPY ["ConstructionBot.Infrastructure/ConstructionBot.Infrastructure.csproj", "ConstructionBot.Infrastructure/"]
COPY ["ConstructionBot.Application/ConstructionBot.Application.csproj", "ConstructionBot.Application/"]
COPY ["ConstructionBot.Domain/ConstructionBot.Domain.csproj", "ConstructionBot.Domain/"]
RUN dotnet restore "./ConstructionBot.Api/ConstructionBot.Api.csproj"
COPY . .
WORKDIR "/src/ConstructionBot.Api"
RUN dotnet build "./ConstructionBot.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ConstructionBot.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ConstructionBot.Api.dll"]

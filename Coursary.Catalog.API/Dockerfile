FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Coursary.Catalog.API/Coursary.Catalog.API.csproj", "Coursary.Catalog.API/"]
RUN dotnet restore "Coursary.Catalog.API/Coursary.Catalog.API.csproj"
COPY . .
WORKDIR "/src/Coursary.Catalog.API"
RUN dotnet build "./Coursary.Catalog.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Coursary.Catalog.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Coursary.Catalog.API.dll"]


# Etapa 1: compilación
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/ClubDeportivo.Web/ClubDeportivo.Web.csproj src/ClubDeportivo.Web/
RUN dotnet restore src/ClubDeportivo.Web/ClubDeportivo.Web.csproj

COPY . .
RUN dotnet publish src/ClubDeportivo.Web/ClubDeportivo.Web.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Etapa 2: ejecución
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "ClubDeportivo.Web.dll"]

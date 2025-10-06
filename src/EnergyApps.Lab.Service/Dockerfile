#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:5.0 AS base
WORKDIR /app
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:5.0 AS build
WORKDIR /src
COPY ["src/EnergyApps.Lab.Service/EnergyApps.Lab.Service.csproj", "src/EnergyApps.Lab.Service/"]
COPY ["src/EnergyApps.Lab.Shared/EnergyApps.Lab.Shared.csproj", "src/EnergyApps.Lab.Shared/"]
RUN dotnet restore "src/EnergyApps.Lab.Service/EnergyApps.Lab.Service.csproj"
COPY . .
WORKDIR "/src/src/EnergyApps.Lab.Service"
RUN dotnet build "EnergyApps.Lab.Service.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EnergyApps.Lab.Service.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EnergyApps.Lab.Service.dll"]
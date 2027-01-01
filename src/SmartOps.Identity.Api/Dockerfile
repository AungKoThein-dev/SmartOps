FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["src/SmartOps.Identity.Api/SmartOps.Identity.Api.csproj", "src/SmartOps.Identity.Api/"]
COPY ["src/SmartOps.ServiceDefaults/SmartOps.ServiceDefaults.csproj", "src/SmartOps.ServiceDefaults/"]

RUN dotnet restore "src/SmartOps.Identity.Api/SmartOps.Identity.Api.csproj"

COPY . .
WORKDIR "/src/src/SmartOps.Identity.Api"
RUN dotnet build "SmartOps.Identity.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SmartOps.Identity.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SmartOps.Identity.Api.dll"]
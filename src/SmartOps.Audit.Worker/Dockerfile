FROM mcr.microsoft.com/dotnet/runtime:11.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["src/SmartOps.Audit.Worker/SmartOps.Audit.Worker.csproj", "src/SmartOps.Audit.Worker/"]
COPY ["src/SmartOps.Core/SmartOps.Core.csproj", "src/SmartOps.Core/"]
COPY ["src/SmartOps.Infrastructure/SmartOps.Infrastructure.csproj", "src/SmartOps.Infrastructure/"]
COPY ["src/SmartOps.Application/SmartOps.Application.csproj", "src/SmartOps.Application/"]
COPY ["src/SmartOps.ServiceDefaults/SmartOps.ServiceDefaults.csproj", "src/SmartOps.ServiceDefaults/"]

RUN dotnet restore "src/SmartOps.Audit.Worker/SmartOps.Audit.Worker.csproj"

COPY . .
WORKDIR "/src/src/SmartOps.Audit.Worker"
RUN dotnet build "SmartOps.Audit.Worker.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SmartOps.Audit.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SmartOps.Audit.Worker.dll"]
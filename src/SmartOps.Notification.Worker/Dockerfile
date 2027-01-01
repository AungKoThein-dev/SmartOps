FROM mcr.microsoft.com/dotnet/runtime:11.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["src/SmartOps.Notification.Worker/SmartOps.Notification.Worker.csproj", "src/SmartOps.Notification.Worker/"]
COPY ["src/SmartOps.Core/SmartOps.Core.csproj", "src/SmartOps.Core/"]
COPY ["src/SmartOps.Infrastructure/SmartOps.Infrastructure.csproj", "src/SmartOps.Infrastructure/"]
COPY ["src/SmartOps.Application/SmartOps.Application.csproj", "src/SmartOps.Application/"]
COPY ["src/SmartOps.ServiceDefaults/SmartOps.ServiceDefaults.csproj", "src/SmartOps.ServiceDefaults/"]

RUN dotnet restore "src/SmartOps.Notification.Worker/SmartOps.Notification.Worker.csproj"

COPY . .
WORKDIR "/src/src/SmartOps.Notification.Worker"
RUN dotnet build "SmartOps.Notification.Worker.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SmartOps.Notification.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SmartOps.Notification.Worker.dll"]
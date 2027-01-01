FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["src/SmartOps.Ticket.Api/SmartOps.Ticket.Api.csproj", "src/SmartOps.Ticket.Api/"]
COPY ["src/SmartOps.Application/SmartOps.Application.csproj", "src/SmartOps.Application/"]
COPY ["src/SmartOps.Core/SmartOps.Core.csproj", "src/SmartOps.Core/"]
COPY ["src/SmartOps.Infrastructure/SmartOps.Infrastructure.csproj", "src/SmartOps.Infrastructure/"]
COPY ["src/SmartOps.ServiceDefaults/SmartOps.ServiceDefaults.csproj", "src/SmartOps.ServiceDefaults/"]

RUN dotnet restore "src/SmartOps.Ticket.Api/SmartOps.Ticket.Api.csproj"

COPY . .
WORKDIR "/src/src/SmartOps.Ticket.Api"
RUN dotnet build "SmartOps.Ticket.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SmartOps.Ticket.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SmartOps.Ticket.Api.dll"]
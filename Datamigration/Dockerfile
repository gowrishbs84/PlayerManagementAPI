FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["Datamigration/Datamigration.csproj", "Datamigration/"]
COPY ["PlayerManagement.Infrastructure/PlayerManagement.Infrastructure.csproj", "PlayerManagement.Infrastructure/"]
COPY ["PlayerManagement.Application/PlayerManagement.Application.csproj", "PlayerManagement.Application/"]
COPY ["PlayerManagement.Domain/PlayerManagement.Domain.csproj", "PlayerManagement.Domain/"]
COPY ["PlayerManagement.Contracts/PlayerManagement.Contracts.csproj", "PlayerManagement.Contracts/"]

RUN dotnet restore "Datamigration/Datamigration.csproj"

COPY . .

RUN dotnet publish "Datamigration/Datamigration.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Datamigration.dll"]
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["PlayerManagement.Api/PlayerManagement.Api.csproj", "PlayerManagement.Api/"]
COPY ["PlayerManagement.Application/PlayerManagement.Application.csproj", "PlayerManagement.Application/"]
COPY ["PlayerManagement.Domain/PlayerManagement.Domain.csproj", "PlayerManagement.Domain/"]
COPY ["PlayerManagement.Infrastructure/PlayerManagement.Infrastructure.csproj", "PlayerManagement.Infrastructure/"]
COPY ["PlayerManagement.Contracts/PlayerManagement.Contracts.csproj", "PlayerManagement.Contracts/"]
COPY ["PlayerManagement.Tests/PlayerManagement.Tests.csproj","PlayerManagement.Tests/"]

RUN dotnet restore "PlayerManagement.Api/PlayerManagement.Api.csproj"

COPY . .

RUN dotnet publish "PlayerManagement.Api/PlayerManagement.Api.csproj" \
	-c Release \
	-o /app/publish \
	--no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet","PlayerManagement.Api.dll"]

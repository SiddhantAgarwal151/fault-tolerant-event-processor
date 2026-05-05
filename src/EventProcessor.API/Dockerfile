FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY EventProcessor.sln .
COPY src/EventProcessor.Core/EventProcessor.Core.csproj src/EventProcessor.Core/
COPY src/EventProcessor.Infrastructure/EventProcessor.Infrastructure.csproj src/EventProcessor.Infrastructure/
COPY src/EventProcessor.API/EventProcessor.API.csproj src/EventProcessor.API/
COPY src/EventProcessor.Simulator/EventProcessor.Simulator.csproj src/EventProcessor.Simulator/

RUN dotnet restore

COPY . .
RUN dotnet publish src/EventProcessor.API/EventProcessor.API.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "EventProcessor.API.dll"]

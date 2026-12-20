# Build multi-architettura: funziona su Mac Apple Silicon (arm64) e su server Linux (amd64).
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY SA.slnx ./
COPY src/SA.Api/SA.Api.csproj src/SA.Api/
COPY src/SA.Application/SA.Application.csproj src/SA.Application/
COPY src/SA.Infrastructure/SA.Infrastructure.csproj src/SA.Infrastructure/
RUN dotnet restore src/SA.Api/SA.Api.csproj
COPY src/ src/
RUN dotnet publish src/SA.Api/SA.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "SA.Api.dll"]

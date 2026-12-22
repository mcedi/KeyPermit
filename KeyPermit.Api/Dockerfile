# Build stage: SDK image compiles the app
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY KeyPermit.Api/KeyPermit.Api.csproj KeyPermit.Api/
COPY KeyPermit.Application/KeyPermit.Application.csproj KeyPermit.Application/
COPY KeyPermit.Domain/KeyPermit.Domain.csproj KeyPermit.Domain/
COPY KeyPermit.Infrastructure/KeyPermit.Infrastructure.csproj KeyPermit.Infrastructure/
RUN dotnet restore KeyPermit.Api/KeyPermit.Api.csproj

COPY . .
RUN dotnet publish KeyPermit.Api/KeyPermit.Api.csproj -c Release -o /app/publish --no-restore

# Runtime stage: smaller image, only the published app
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "KeyPermit.Api.dll"]
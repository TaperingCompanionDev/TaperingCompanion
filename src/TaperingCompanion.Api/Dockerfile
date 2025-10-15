FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-frontend
WORKDIR /src

COPY ["src/TaperingCompanion.Web/TaperingCompanion.Web.csproj", "src/TaperingCompanion.Web/"]
COPY ["src/TaperingCompanion.Application/TaperingCompanion.Application.csproj", "src/TaperingCompanion.Application/"]
COPY ["src/TaperingCompanion.Core/TaperingCompanion.Core.csproj", "src/TaperingCompanion.Core/"]
COPY ["src/TaperingCompanion.Infrastructure/TaperingCompanion.Infrastructure.csproj", "src/TaperingCompanion.Infrastructure/"]

RUN dotnet restore "src/TaperingCompanion.Web/TaperingCompanion.Web.csproj"

COPY . .
WORKDIR "/src/src/TaperingCompanion.Web"

RUN dotnet publish "TaperingCompanion.Web.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-backend
WORKDIR /src

COPY ["src/TaperingCompanion.Api/TaperingCompanion.Api.csproj", "src/TaperingCompanion.Api/"]
COPY ["src/TaperingCompanion.Application/TaperingCompanion.Application.csproj", "src/TaperingCompanion.Application/"]
COPY ["src/TaperingCompanion.Core/TaperingCompanion.Core.csproj", "src/TaperingCompanion.Core/"]
COPY ["src/TaperingCompanion.Infrastructure/TaperingCompanion.Infrastructure.csproj", "src/TaperingCompanion.Infrastructure/"]

RUN dotnet restore "src/TaperingCompanion.Api/TaperingCompanion.Api.csproj"

COPY . .
WORKDIR "/src/src/TaperingCompanion.Api"

RUN dotnet publish "TaperingCompanion.Api.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

COPY --from=build-backend /app/publish .
COPY --from=build-frontend /app/publish/wwwroot ./wwwroot

ENTRYPOINT ["dotnet", "TaperingCompanion.Api.dll"]

# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["nuget-local", "/packages/nuget-local/"]
COPY ["ArlebERP.Back/ArlebERP.Authentication/ArlebERP.Authentication.API/ArlebERP.Authentication.API.csproj", "ArlebERP.Authentication.API/"]
COPY ["ArlebERP.Back/ArlebERP.Authentication/ArlebERP.Authentication.BLL/ArlebERP.Authentication.BLL.csproj", "ArlebERP.Authentication.BLL/"]
COPY ["ArlebERP.Back/ArlebERP.Authentication/ArlebERP.Authentication.DAL/ArlebERP.Authentication.DAL.csproj", "ArlebERP.Authentication.DAL/"]
COPY ["ArlebERP.Back/ArlebERP.Authentication/ArlebERP.Authentication.DL/ArlebERP.Authentication.DL.csproj", "ArlebERP.Authentication.DL/"]
RUN dotnet nuget add source /packages/nuget-local/ -n LocalPackageArlebERPAuthentication
RUN dotnet restore "./ArlebERP.Authentication.API/ArlebERP.Authentication.API.csproj"
COPY . .
WORKDIR "/src/ArlebERP.Back/ArlebERP.Authentication/ArlebERP.Authentication.API"
RUN dotnet build "./ArlebERP.Authentication.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ArlebERP.Authentication.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ArlebERP.Authentication.API.dll"]
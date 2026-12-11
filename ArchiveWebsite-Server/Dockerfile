FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 5239


FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ArchiveWebsite-Server.csproj", "./"]
RUN dotnet restore "./ArchiveWebsite-Server.csproj"
COPY . .
WORKDIR "/src/"
RUN dotnet build "./ArchiveWebsite-Server.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ArchiveWebsite-Server.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENV ASPNETCORE_HTTP_PORTS=5239 \
    FILESTORAGE_ROOTPATH=/app/storage
    
USER root
RUN mkdir -p /app/Data /app/Storage \
    && chown -R "$APP_UID":"$APP_UID" /app/Data /app/Storage 
USER $APP_UID

ENTRYPOINT ["dotnet", "ArchiveWebsite-Server.dll"]

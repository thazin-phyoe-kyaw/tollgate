#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["IV.WebSyncServer/IV.WebSyncServer.csproj", "IV.WebSyncServer/"]
RUN dotnet restore "IV.WebSyncServer/IV.WebSyncServer.csproj"
COPY . .
WORKDIR "/src/IV.WebSyncServer"
RUN dotnet build "IV.WebSyncServer.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "IV.WebSyncServer.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "IV.WebSyncServer.dll"]
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ApiManagement.csproj", "."]
RUN dotnet restore "./ApiManagement.csproj"
COPY . .
RUN dotnet build "ApiManagement.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ApiManagement.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
COPY ocelot.json .
ENTRYPOINT ["dotnet", "ApiManagement.dll"]

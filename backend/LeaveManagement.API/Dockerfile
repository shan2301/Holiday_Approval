FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY LeaveManagement.API.csproj .
COPY .config/dotnet-tools.json .config/
RUN dotnet tool restore
RUN dotnet restore LeaveManagement.API.csproj

COPY . .
RUN dotnet publish LeaveManagement.API.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM base AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "LeaveManagement.API.dll"]

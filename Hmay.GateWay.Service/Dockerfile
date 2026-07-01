# Hmay.GateWay.Service Dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Hmay.Common/ ./Hmay.Common/
COPY Hmay.GateWay.Service/ ./Hmay.GateWay.Service/

WORKDIR /src/Hmay.GateWay.Service
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8000
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8000

ENTRYPOINT ["dotnet", "Hmay.GateWay.Service.dll"]

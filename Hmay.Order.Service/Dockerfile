# Hmay.Order.Service Dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Hmay.Common/ ./Hmay.Common/
COPY Hmay.Order.Service/ ./Hmay.Order.Service/

WORKDIR /src/Hmay.Order.Service
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5002
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 5002

ENTRYPOINT ["dotnet", "Hmay.Order.Service.dll"]

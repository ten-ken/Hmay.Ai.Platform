# Hmay.Auth.Service Dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 复制公共库
COPY Hmay.Common/ ./Hmay.Common/

# 复制 Auth Service
COPY Hmay.Auth.Service/ ./Hmay.Auth.Service/

# 还原依赖
WORKDIR /src/Hmay.Auth.Service
RUN dotnet restore

# 发布
RUN dotnet publish -c Release -o /app/publish --no-restore

# 运行时镜像
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5001
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 5001

ENTRYPOINT ["dotnet", "Hmay.Auth.Service.dll"]

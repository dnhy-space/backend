# syntax=docker/dockerfile:1

# ---------- 构建 ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .

RUN dotnet restore src/DnhySpace.HttpApi.Host/DnhySpace.HttpApi.Host.csproj
RUN dotnet publish src/DnhySpace.HttpApi.Host/DnhySpace.HttpApi.Host.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# ---------- 运行 ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080

COPY --from=build /app/publish ./
RUN mkdir -p /app/blobs

ENTRYPOINT ["dotnet", "DnhySpace.HttpApi.Host.dll"]

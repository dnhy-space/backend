# ---------- 构建 ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 只复制工程文件，先还原依赖：源码变化不会让 NuGet 缓存失效
COPY common.props NuGet.Config ./
COPY src/DnhySpace.Domain.Shared/DnhySpace.Domain.Shared.csproj src/DnhySpace.Domain.Shared/
COPY src/DnhySpace.Domain/DnhySpace.Domain.csproj src/DnhySpace.Domain/
COPY src/DnhySpace.Application.Contracts/DnhySpace.Application.Contracts.csproj src/DnhySpace.Application.Contracts/
COPY src/DnhySpace.Application/DnhySpace.Application.csproj src/DnhySpace.Application/
COPY src/DnhySpace.EntityFrameworkCore/DnhySpace.EntityFrameworkCore.csproj src/DnhySpace.EntityFrameworkCore/
COPY src/DnhySpace.HttpApi/DnhySpace.HttpApi.csproj src/DnhySpace.HttpApi/
COPY src/DnhySpace.HttpApi.Client/DnhySpace.HttpApi.Client.csproj src/DnhySpace.HttpApi.Client/
COPY src/DnhySpace.HttpApi.Host/DnhySpace.HttpApi.Host.csproj src/DnhySpace.HttpApi.Host/
COPY src/DnhySpace.DbMigrator/DnhySpace.DbMigrator.csproj src/DnhySpace.DbMigrator/

RUN dotnet restore src/DnhySpace.HttpApi.Host/DnhySpace.HttpApi.Host.csproj

COPY . .

RUN dotnet publish src/DnhySpace.HttpApi.Host/DnhySpace.HttpApi.Host.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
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

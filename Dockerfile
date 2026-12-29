# syntax=docker/dockerfile:1
# ChineseArtwork 正式環境 Image（ASP.NET Core 8）
#
#   docker build -t chinese-artwork-backend .
#   docker run -p 8080:8080 \
#     -e ConnectionStrings__ChineseArtwork='Server=...;Database=chinese_artwork;User Id=...;Password=...;TrustServerCertificate=True' \
#     chinese-artwork-backend
#
# 連線字串等機密資料只在執行時以環境變數提供。

# ---- 建置 ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 先只複製專案檔還原套件，程式碼變動時可重用這一層快取
COPY ChineseArtwork/ChineseArtwork.csproj ChineseArtwork/
RUN dotnet restore ChineseArtwork/ChineseArtwork.csproj

COPY ChineseArtwork/ ChineseArtwork/
RUN dotnet publish ChineseArtwork/ChineseArtwork.csproj \
      --configuration Release \
      --no-restore \
      --output /app/publish \
      /p:UseAppHost=false

# ---- 執行 ----
# 使用 Ubuntu 24.04（noble）：系統套件的修正比預設的 Debian 12 快
FROM mcr.microsoft.com/dotnet/aspnet:8.0-noble AS runtime
# 補上基底映像檔發布後才修正的系統套件
RUN apt-get update \
 && apt-get upgrade -y \
 && rm -rf /var/lib/apt/lists/*
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true

COPY --from=build --chown=app:app /app/publish ./

# 上傳目錄與 Data Protection 金鑰目錄；Kubernetes 會以 NAS 掛載覆蓋
RUN mkdir -p /app/wwwroot/upload /home/app/.aspnet/DataProtection-Keys \
 && chown -R app:app /app/wwwroot/upload /home/app/.aspnet

# .NET 8 官方 Image 內建的非 root 使用者 app（UID 1654）
USER 1654
EXPOSE 8080
ENTRYPOINT ["dotnet", "ChineseArtwork.dll"]

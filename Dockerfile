# VMotors'u Linux sunucuda (ör. Render) çalıştırmak için Docker tarifi.
# 1) Derleme: .NET 8 SDK ile projeyi yayına hazırla
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY VMotors.csproj ./
RUN dotnet restore VMotors.csproj
COPY . .
RUN dotnet publish VMotors.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# 2) Çalıştırma: sadece ASP.NET Core çalışma ortamı + yayınlanmış dosyalar
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

# Veritabanı dosyası ve yüklenen araç fotoğrafları için yazılabilir klasörler
RUN mkdir -p /app/data /app/wwwroot/img/araclar/yuklenen \
 && chown -R $APP_UID /app/data /app/wwwroot/img/araclar/yuklenen
USER $APP_UID

ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    ConnectionStrings__VMotors="Data Source=/app/data/vmotors.db" \
    TZ=Europe/Istanbul
EXPOSE 8080
ENTRYPOINT ["dotnet", "VMotors.dll"]

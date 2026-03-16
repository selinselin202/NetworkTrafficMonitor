FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

# NuGet paketleri geri yükle
COPY NetworkTrafficMonitor.csproj .
RUN dotnet restore "NetworkTrafficMonitor.csproj"

# Uygulamayı derle
COPY . .
RUN dotnet build "NetworkTrafficMonitor.csproj" -c Release -o /app/build

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS publish

WORKDIR /src
COPY --from=build /app/build .
RUN dotnet publish -c Release -o /app/publish

# Runtime imajı
FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app

# libpcap kütüphanesini yükle
RUN apt-get update && \
    apt-get install -y libpcap-dev && \
    rm -rf /var/lib/apt/lists/*

COPY --from=publish /app/publish .

EXPOSE 80 443

ENTRYPOINT ["dotnet", "NetworkTrafficMonitor.dll"]

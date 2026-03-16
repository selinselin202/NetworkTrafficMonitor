# Ağ Trafiği İzleme (Network Traffic Monitor) - C# Backend

## 📋 Proje Özeti

Bu proje, C# ve ASP.NET Core kullanarak ağ trafiğini gerçek zamanlı olarak izleyen bir backend uygulamasıdır. **POC (Proof of Concept)** amaçlı geliştirilmiş, eğitim ve öğrenme için ideal bir projedir.

### Özellikler
- ✅ Gerçek zamanlı ağ paketi yakalama
- ✅ TCP/UDP protokol analizi
- ✅ Trafik istatistikleri ve raporlar
- ✅ IP adresi başına trafik özeti
- ✅ REST API ile erişim
- ✅ Swagger/OpenAPI dokümantasyonu
- ✅ Docker desteği

---

## 🛠️ Gereksinimler

### Yazılım
- **.NET 8.0 SDK** veya üzeri
- **libpcap** (Linux/Mac) veya **WinPcap/Npcap** (Windows)
- **Docker** (isteğe bağlı)

### Sistemde libpcap Kurulumu

**Ubuntu/Debian:**
```bash
sudo apt-get update
sudo apt-get install libpcap-dev
```

**macOS (Homebrew):**
```bash
brew install libpcap
```

**Windows:**
- [Npcap](https://npcap.com/dist/npcap-1.79.exe) indir ve yükle
- Yönetici izni gereklidir

---

## 📦 Kurulum

### 1. Projeyi Klonla/Oluştur
```bash
mkdir NetworkTrafficMonitor
cd NetworkTrafficMonitor
```

### 2. Bağımlılıkları Yükle
```bash
dotnet restore
```

### 3. Projeyi Derle
```bash
dotnet build
```

### 4. Uygulamayı Çalıştır
```bash
dotnet run
```

Başarılı olursa, uygulama `http://localhost:5000` adresinde çalışacaktır.

---

## 🚀 Kullanım

### API Endpoints

#### 1. Mevcut Ağ Aygıtlarını Listele
```bash
GET /api/traffic/devices
```

**Yanıt Örneği:**
```json
{
  "success": true,
  "message": "Ağ aygıtları başarıyla alındı",
  "data": [
    "eth0 - Ethernet adapter",
    "wlan0 - Wireless adapter"
  ]
}
```

#### 2. Paket Yakalamaya Başla
```bash
POST /api/traffic/start?deviceIndex=0&packetCount=0
```

**Parametreler:**
- `deviceIndex`: Aygıt indeksi (0'dan başlar)
- `packetCount`: Yaklanacak paket sayısı (0 = sınırsız)

#### 3. Paket Yakalamayı Durdur
```bash
POST /api/traffic/stop
```

#### 4. Yakalan Paketleri Görüntüle
```bash
GET /api/traffic/packets?limit=100
```

**Yanıt Örneği:**
```json
{
  "success": true,
  "message": "Paketler başarıyla alındı",
  "count": 42,
  "data": [
    {
      "id": 1,
      "timestamp": "2024-03-16T10:30:45.123Z",
      "sourceIp": "192.168.1.100",
      "destinationIp": "8.8.8.8",
      "sourcePort": 54321,
      "destinationPort": 53,
      "protocol": "Udp",
      "packetLength": 512,
      "packetInfo": "UDP: 192.168.1.100:54321 -> 8.8.8.8:53"
    }
  ]
}
```

#### 5. Trafik İstatistiklerini Al
```bash
GET /api/traffic/statistics
```

**Yanıt Örneği:**
```json
{
  "success": true,
  "message": "İstatistikler başarıyla alındı",
  "data": {
    "totalPackets": 150,
    "totalBytes": 65432,
    "packetsByProtocol": {
      "Udp": 45,
      "Tcp": 105
    },
    "bytesByProtocol": {
      "Udp": 23000,
      "Tcp": 42432
    },
    "startTime": "2024-03-16T10:30:45.123Z",
    "endTime": "2024-03-16T10:35:00.456Z",
    "duration": "00:04:15.3330000"
  }
}
```

#### 6. IP Adresi Başına Trafik Özeti
```bash
GET /api/traffic/ip-summary
```

#### 7. Health Check
```bash
GET /api/traffic/health
```

---

## 📊 Örnek Kullanım Senaryosu

### cURL ile Test Etme

```bash
# 1. Cihazleri listele
curl http://localhost:5000/api/traffic/devices

# 2. İlk cihazdan paket yakalamaya başla (sınırsız)
curl -X POST http://localhost:5000/api/traffic/start?deviceIndex=0

# 3. Biraz bekle (örneğin 30 saniye)
sleep 30

# 4. Son yakalan paketleri görüntüle
curl http://localhost:5000/api/traffic/packets?limit=50

# 5. İstatistikleri görüntüle
curl http://localhost:5000/api/traffic/statistics

# 6. IP özetini görüntüle
curl http://localhost:5000/api/traffic/ip-summary

# 7. Yakalamayı durdur
curl -X POST http://localhost:5000/api/traffic/stop
```

---

## 🐳 Docker ile Çalıştırma

### Build
```bash
docker build -t network-traffic-monitor .
```

### Run
```bash
# Linux/Mac (root yetkisi gerekli paket yakalama için)
docker run --rm \
  --net=host \
  --cap-add=NET_ADMIN \
  -p 5000:80 \
  network-traffic-monitor

# Windows (Hyper-V terminali)
docker run --rm \
  -p 5000:80 \
  network-traffic-monitor
```

---

## 📝 Proje Yapısı

```
NetworkTrafficMonitor/
├── Controllers/
│   └── TrafficController.cs        # API uç noktaları
├── Services/
│   └── PacketCaptureService.cs     # Paket yakalama mantığı
├── Models/
│   └── NetworkPacket.cs            # Veri modelleri
├── Program.cs                       # Uygulamanın ana giriş noktası
├── NetworkTrafficMonitor.csproj    # Proje dosyası
├── Dockerfile                       # Container yapılandırması
└── README.md                        # Bu dosya
```

---

## 🔧 Teknik Detaylar

### Kullanılan Kütüphaneler
- **SharpPcap**: Ağ paketi yakalama
- **PacketDotNet**: Paket analizi ve protokol desteği
- **ASP.NET Core**: Web API framework
- **Swagger/Swashbuckle**: API dokümantasyonu

### Mimarisi
- **Thread-Safe**: Lock mekanizması ile paket listesi korunur
- **Async**: ASP.NET Core async/await desteği
- **Modular**: Hizmet ve kontrolör ayrımı

---

## ⚠️ Önemli Notlar

### Linux/Mac'de Paket Yakalama
Paket yakalama için **root/sudo** yetkisi gereklidir:

```bash
sudo dotnet run
```

### Windows'ta Paket Yakalama
- **Npcap** veya **WinPcap** yüklü olmalıdır
- Bazı durumlarda **yönetici olarak çalıştırma** gerekli olabilir

### Performans
- `packetCount=0` sınırsız paket yaklar (dikkat!)
- Büyük ağlarda filtreleme kullanmayı düşünün
- Hafıza kullanımını göz önünde bulundurun

---

## 🐛 Sorun Giderme

| Sorun | Çözüm |
|-------|-------|
| "libpcap not found" | `libpcap-dev` paketini yükleyin |
| "Permission denied" | `sudo` ile çalıştırın |
| "Device not found" | `/api/traffic/devices` endpoint'ine kontrol edin |
| Port 5000 zaten kullanımda | `Program.cs`'de port değiştirin |

---

## 🎓 Öğrenme Kaynakları

- [SharpPcap Dokümantasyonu](https://github.com/dotpcap/sharppcap)
- [PacketDotNet GitHub](https://github.com/dotpcap/packetnet)
- [ASP.NET Core Rehberi](https://learn.microsoft.com/en-us/aspnet/core/)
- [Ağ Protokolleri Temelleri](https://en.wikipedia.org/wiki/Internet_protocol_suite)

---

## 📜 Lisans

Bu proje eğitim amaçlı açık kaynak olarak sağlanmaktadır.

---

## 💡 Geliştirebileceğiniz Alanlar

1. **Database Entegrasyonu**: SQLite/PostgreSQL ile paket verilerini depolayın
2. **Real-time WebSocket**: Tarayıcıda canlı trafik izleyin
3. **Gelişmiş Filtreleme**: Belirli IP'ler, portlar veya protokolleri filtreleyin
4. **Performans Ölçümleri**: Ağ gecikme süresi ve bant genişliği analizi
5. **Görselleştirme**: Grafik ve dashboard ekleyin
6. **Anomali Tespiti**: Şüpheli trafik desenleri tespit edin

---

**Sorularınız varsa, GitHub issues'te bildirin! 🚀**

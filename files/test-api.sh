#!/bin/bash

# Ağ Trafiği İzleme API Test Script

BASE_URL="http://localhost:5000/api/traffic"
DEVICE_INDEX=0

echo "═══════════════════════════════════════════════════════════════"
echo "  Ağ Trafiği İzleme API Test Betiği"
echo "═══════════════════════════════════════════════════════════════"
echo ""

# 1. Health Check
echo "📡 1. Health Check Yapılıyor..."
curl -s -X GET "$BASE_URL/health" | jq '.' || echo "Bağlantı başarısız"
echo ""
echo "---"
echo ""

# 2. Cihazları Listele
echo "📱 2. Mevcut Ağ Aygıtları Listeleniyor..."
DEVICES=$(curl -s -X GET "$BASE_URL/devices")
echo "$DEVICES" | jq '.'
echo ""
echo "---"
echo ""

# 3. Paket Yakalamaya Başla
echo "▶️  3. Paket Yakalamaya Başlanıyor (Cihaz Index: $DEVICE_INDEX)..."
START_RESPONSE=$(curl -s -X POST "$BASE_URL/start?deviceIndex=$DEVICE_INDEX&packetCount=0")
echo "$START_RESPONSE" | jq '.'
echo ""

# 4. Yakalamaya izin ver
echo "⏳ 4. 20 saniye paket yaklanıyor..."
sleep 20
echo ""
echo "---"
echo ""

# 5. Yakalan paketleri göster
echo "📦 5. Son 20 Paket Gösteriliyor..."
PACKETS=$(curl -s -X GET "$BASE_URL/packets?limit=20")
echo "$PACKETS" | jq '.data[] | {timestamp, sourceIp, destinationIp, protocol, packetLength}'
echo ""
echo "---"
echo ""

# 6. İstatistikleri göster
echo "📊 6. Trafik İstatistikleri..."
STATS=$(curl -s -X GET "$BASE_URL/statistics")
echo "$STATS" | jq '.data | {totalPackets, totalBytes, packetsByProtocol, bytesByProtocol, duration}'
echo ""
echo "---"
echo ""

# 7. IP Özeti
echo "🌐 7. IP Adresi Başına Trafik Özeti..."
IP_SUMMARY=$(curl -s -X GET "$BASE_URL/ip-summary")
echo "$IP_SUMMARY" | jq '.data[] | {ipAddress, packetCount, bytesTransferred}' | head -10
echo ""
echo "---"
echo ""

# 8. Yakalamayı Durdur
echo "⏹️  8. Paket Yakalama Durdurulüyor..."
STOP_RESPONSE=$(curl -s -X POST "$BASE_URL/stop")
echo "$STOP_RESPONSE" | jq '.'
echo ""

echo "═══════════════════════════════════════════════════════════════"
echo "✅ Test Tamamlandı!"
echo "═══════════════════════════════════════════════════════════════"

using SharpPcap;
using SharpPcap.LibPcap;
using PacketDotNet;
using NetworkTrafficMonitor.Models;

namespace NetworkTrafficMonitor.Services
{
    /// <summary>
    /// Ağ paketlerini yakalar ve işler
    /// </summary>
    public class PacketCaptureService
    {
        private readonly ILogger<PacketCaptureService> _logger;
        private CaptureDeviceList? _deviceList;
        private ICaptureDevice? _device;
        private readonly List<NetworkPacket> _packets = new();
        private readonly object _lockObject = new();
        private int _packetIdCounter = 1;

        public PacketCaptureService(ILogger<PacketCaptureService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Mevcut ağ aygıtlarını listeler
        /// </summary>
        public List<string> GetAvailableDevices()
        {
            try
            {
                _deviceList = CaptureDeviceList.Instance;
                var devices = new List<string>();

                foreach (var device in _deviceList)
                {
                    devices.Add($"{device.Name} - {device.Description}");
                }

                _logger.LogInformation($"Toplam {devices.Count} ağ aygıtı bulundu");
                return devices;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Cihaz listesi alınamadı: {ex.Message}");
                return new List<string> { "Hata: İzin sorunu veya libpcap yüklü değil" };
            }
        }

        /// <summary>
        /// Belirtilen aygıttan paket yakalamaya başlar
        /// </summary>
        public bool StartCapture(int deviceIndex, int packetCount = 0)
        {
            try
            {
                if (_deviceList == null)
                    _deviceList = CaptureDeviceList.Instance;

                if (deviceIndex < 0 || deviceIndex >= _deviceList.Count)
                {
                    _logger.LogError("Geçersiz cihaz indeksi");
                    return false;
                }

                _device = _deviceList[deviceIndex];
                _device.OnPacketArrival += OnPacketArrival;
                _device.Open(DeviceMode.Promiscuous, 1000);

                // TCP ve UDP trafiğini yakala
                _device.Filter = "ip";

                _logger.LogInformation($"Paket yakalama başlatıldı: {_device.Description}");
                _packets.Clear();
                _packetIdCounter = 1;

                _device.Capture(packetCount);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Paket yakalama başlatılamadı: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Paket yakalama durdur
        /// </summary>
        public void StopCapture()
        {
            try
            {
                if (_device != null && _device.Opened)
                {
                    _device.StopCapture();
                    _device.Close();
                    _logger.LogInformation("Paket yakalama durduruldu");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Paket yakalama durdurma hatası: {ex.Message}");
            }
        }

        /// <summary>
        /// Yakalan paketler
        /// </summary>
        private void OnPacketArrival(object sender, PacketCapture e)
        {
            try
            {
                var rawPacket = e.GetPacket();
                var packet = Packet.ParsePacket(rawPacket.LinkLayerType, rawPacket.Data);

                var ipPacket = packet.Extract<IpPacket>();
                if (ipPacket == null)
                    return;

                var networkPacket = new NetworkPacket
                {
                    Timestamp = rawPacket.Timeval.Date,
                    SourceIp = ipPacket.SourceAddress.ToString(),
                    DestinationIp = ipPacket.DestinationAddress.ToString(),
                    Protocol = ipPacket.Protocol.ToString(),
                    PacketLength = rawPacket.Data.Length,
                    SourcePort = 0,
                    DestinationPort = 0
                };

                // UDP paketleri işle
                var udpPacket = ipPacket.Extract<UdpPacket>();
                if (udpPacket != null)
                {
                    networkPacket.SourcePort = udpPacket.SourcePort;
                    networkPacket.DestinationPort = udpPacket.DestinationPort;
                    networkPacket.PacketInfo = $"UDP: {networkPacket.SourceIp}:{networkPacket.SourcePort} -> {networkPacket.DestinationIp}:{networkPacket.DestinationPort}";
                }

                // TCP paketleri işle
                var tcpPacket = ipPacket.Extract<TcpPacket>();
                if (tcpPacket != null)
                {
                    networkPacket.SourcePort = tcpPacket.SourcePort;
                    networkPacket.DestinationPort = tcpPacket.DestinationPort;
                    networkPacket.PacketInfo = $"TCP: {networkPacket.SourceIp}:{networkPacket.SourcePort} -> {networkPacket.DestinationIp}:{networkPacket.DestinationPort}";
                }

                lock (_lockObject)
                {
                    networkPacket.Id = _packetIdCounter++;
                    _packets.Add(networkPacket);
                }

                _logger.LogDebug($"Paket yaklandı: {networkPacket.PacketInfo} ({networkPacket.PacketLength} bytes)");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Paket işleme hatası: {ex.Message}");
            }
        }

        /// <summary>
        /// Tüm yakalan paketleri döndür
        /// </summary>
        public List<NetworkPacket> GetCapturedPackets(int limit = 100)
        {
            lock (_lockObject)
            {
                return _packets.TakeLast(limit).ToList();
            }
        }

        /// <summary>
        /// Trafik istatistiklerini hesapla
        /// </summary>
        public TrafficStatistics GetTrafficStatistics()
        {
            lock (_lockObject)
            {
                var stats = new TrafficStatistics
                {
                    TotalPackets = _packets.Count,
                    TotalBytes = _packets.Sum(p => p.PacketLength),
                    StartTime = _packets.FirstOrDefault()?.Timestamp ?? DateTime.Now,
                    EndTime = _packets.LastOrDefault()?.Timestamp ?? DateTime.Now
                };

                // Protokollere göre grupla
                var groupedByProtocol = _packets.GroupBy(p => p.Protocol);
                foreach (var group in groupedByProtocol)
                {
                    stats.PacketsByProtocol[group.Key ?? "Unknown"] = group.Count();
                    stats.BytesByProtocol[group.Key ?? "Unknown"] = group.Sum(p => p.PacketLength);
                }

                return stats;
            }
        }

        /// <summary>
        /// IP adresine göre trafik özeti
        /// </summary>
        public List<IpTrafficSummary> GetIpTrafficSummary()
        {
            lock (_lockObject)
            {
                var summary = _packets
                    .GroupBy(p => p.SourceIp)
                    .Select(g => new IpTrafficSummary
                    {
                        IpAddress = g.Key,
                        PacketCount = g.Count(),
                        BytesTransferred = g.Sum(p => p.PacketLength)
                    })
                    .OrderByDescending(x => x.BytesTransferred)
                    .ToList();

                return summary;
            }
        }
    }
}

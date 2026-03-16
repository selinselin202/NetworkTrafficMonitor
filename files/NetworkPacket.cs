using System;

namespace NetworkTrafficMonitor.Models
{
    /// <summary>
    /// Ağ paketi bilgilerini temsil eden model
    /// </summary>
    public class NetworkPacket
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string? SourceIp { get; set; }
        public string? DestinationIp { get; set; }
        public int SourcePort { get; set; }
        public int DestinationPort { get; set; }
        public string? Protocol { get; set; }
        public long PacketLength { get; set; }
        public string? PacketInfo { get; set; }
    }

    /// <summary>
    /// Trafik istatistikleri özeti
    /// </summary>
    public class TrafficStatistics
    {
        public int TotalPackets { get; set; }
        public long TotalBytes { get; set; }
        public Dictionary<string, int> PacketsByProtocol { get; set; } = new();
        public Dictionary<string, long> BytesByProtocol { get; set; } = new();
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public TimeSpan Duration => EndTime - StartTime;
    }

    /// <summary>
    /// IP adresi başına trafik özeti
    /// </summary>
    public class IpTrafficSummary
    {
        public string? IpAddress { get; set; }
        public int PacketCount { get; set; }
        public long BytesTransferred { get; set; }
    }
}

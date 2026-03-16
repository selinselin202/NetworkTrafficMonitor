using Microsoft.AspNetCore.Mvc;
using NetworkTrafficMonitor.Services;

namespace NetworkTrafficMonitor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrafficController : ControllerBase
    {
        private readonly PacketCaptureService _captureService;
        private readonly ILogger<TrafficController> _logger;

        public TrafficController(PacketCaptureService captureService, ILogger<TrafficController> logger)
        {
            _captureService = captureService;
            _logger = logger;
        }

        /// <summary>
        /// Mevcut ağ aygıtlarını listele
        /// </summary>
        [HttpGet("devices")]
        public IActionResult GetAvailableDevices()
        {
            try
            {
                var devices = _captureService.GetAvailableDevices();
                return Ok(new
                {
                    success = true,
                    message = "Ağ aygıtları başarıyla alındı",
                    data = devices
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Cihaz listeleme hatası: {ex.Message}");
                return BadRequest(new
                {
                    success = false,
                    message = "Cihaz listeleme başarısız",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Paket yakalamaya başla
        /// </summary>
        [HttpPost("start")]
        public IActionResult StartCapture([FromQuery] int deviceIndex = 0, [FromQuery] int packetCount = 0)
        {
            try
            {
                bool success = _captureService.StartCapture(deviceIndex, packetCount);
                if (success)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Paket yakalama başlatıldı",
                        deviceIndex = deviceIndex
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Paket yakalama başlatılamadı"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Paket yakalama başlatma hatası: {ex.Message}");
                return BadRequest(new
                {
                    success = false,
                    message = "Paket yakalama başlatma başarısız",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Paket yakalamayı durdur
        /// </summary>
        [HttpPost("stop")]
        public IActionResult StopCapture()
        {
            try
            {
                _captureService.StopCapture();
                return Ok(new
                {
                    success = true,
                    message = "Paket yakalama durduruldu"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Paket yakalama durdurma hatası: {ex.Message}");
                return BadRequest(new
                {
                    success = false,
                    message = "Paket yakalama durdurma başarısız",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Yakalan paketleri listele
        /// </summary>
        [HttpGet("packets")]
        public IActionResult GetPackets([FromQuery] int limit = 100)
        {
            try
            {
                var packets = _captureService.GetCapturedPackets(limit);
                return Ok(new
                {
                    success = true,
                    message = "Paketler başarıyla alındı",
                    count = packets.Count,
                    data = packets
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Paket listeleme hatası: {ex.Message}");
                return BadRequest(new
                {
                    success = false,
                    message = "Paket listeleme başarısız",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Trafik istatistiklerini al
        /// </summary>
        [HttpGet("statistics")]
        public IActionResult GetStatistics()
        {
            try
            {
                var stats = _captureService.GetTrafficStatistics();
                return Ok(new
                {
                    success = true,
                    message = "İstatistikler başarıyla alındı",
                    data = stats
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"İstatistik alme hatası: {ex.Message}");
                return BadRequest(new
                {
                    success = false,
                    message = "İstatistik alme başarısız",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// IP adresine göre trafik özeti
        /// </summary>
        [HttpGet("ip-summary")]
        public IActionResult GetIpSummary()
        {
            try
            {
                var summary = _captureService.GetIpTrafficSummary();
                return Ok(new
                {
                    success = true,
                    message = "IP trafik özeti başarıyla alındı",
                    count = summary.Count,
                    data = summary
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"IP özeti alme hatası: {ex.Message}");
                return BadRequest(new
                {
                    success = false,
                    message = "IP özeti alme başarısız",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Health check
        /// </summary>
        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok(new
            {
                success = true,
                message = "Servis çalışıyor",
                timestamp = DateTime.UtcNow
            });
        }
    }
}

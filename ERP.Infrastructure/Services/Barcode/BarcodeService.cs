using ERP.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Services.Barcode;

public class BarcodeService : IBarcodeService
{
    private readonly ILogger<BarcodeService> _logger;

    public BarcodeService(ILogger<BarcodeService> logger)
    {
        _logger = logger;
    }

    public string GenerateBarcode(string input, string format = "CODE128")
    {
        _logger.LogInformation("Generating barcode for {Input} in format {Format}", input, format);
        return $"BARCODE:{format}:{input}";
    }

    public byte[] GenerateBarcodeImage(string input, string format = "CODE128", int width = 300, int height = 100)
    {
        _logger.LogInformation("Generating barcode image for {Input}", input);
        return System.Text.Encoding.UTF8.GetBytes($"BARCODE_IMAGE:{format}:{input}");
    }

    public string GenerateQRCode(string input, int size = 200)
    {
        _logger.LogInformation("Generating QR code for {Input}", input);
        return $"QRCODE:{input}";
    }

    public byte[] GenerateQRCodeImage(string input, int size = 200)
    {
        _logger.LogInformation("Generating QR code image for {Input}", input);
        return System.Text.Encoding.UTF8.GetBytes($"QR_IMAGE:{input}");
    }

    public string DecodeBarcode(byte[] imageData)
    {
        _logger.LogInformation("Decoding barcode from image");
        return "DECODED_BARCODE_DATA";
    }
}

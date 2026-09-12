namespace ERP.Infrastructure.Services.Barcode;

public interface IBarcodeService
{
    string GenerateBarcode(string input, string format = "CODE128");
    byte[] GenerateBarcodeImage(string input, string format = "CODE128", int width = 300, int height = 100);
    string GenerateQRCode(string input, int size = 200);
    byte[] GenerateQRCodeImage(string input, int size = 200);
    string DecodeBarcode(byte[] imageData);
}

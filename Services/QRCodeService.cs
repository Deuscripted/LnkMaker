using QRCoder;

namespace LnkMaker.Services
{
    public class QRCodeService
    {
        public string GenerateQrCodeBase64(string text, int pixelsPerModule = 20)
        {
            using (var qrGenerator = new QRCodeGenerator())
            using (var qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q))
            using (var qrCode = new PngByteQRCode(qrCodeData))
            {
                var qrCodeBytes = qrCode.GetGraphic(pixelsPerModule);
                return Convert.ToBase64String(qrCodeBytes);
            }
        }
    }
}

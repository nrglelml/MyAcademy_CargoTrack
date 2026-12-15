using QRCoder;

namespace CargoTrack.WebUI.Services
{
    public interface IQRCodeService
    {
        // Verilen metni (genelde bir adres) PNG QR koda çevirir
        byte[] GeneratePng(string content, int pixelsPerModule = 10);
    }
    // QRCoder'ın PngByteQRCode sınıfı System.Drawing'e ihtiyaç duymaz; Windows dışında da çalışır
    public class QRCodeService : IQRCodeService
    {
        public byte[] GeneratePng(string content, int pixelsPerModule = 10)
        {
            using var generator = new QRCodeGenerator();
            // M seviyesi: QR'ın ~%15'i bozulsa da okunur
            using var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.M);
            return new PngByteQRCode(data).GetGraphic(pixelsPerModule);
        }
    }
}

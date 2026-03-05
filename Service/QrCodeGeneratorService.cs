using QRCoder;
namespace Ben.Services
{
    public class QrCodeGeneratorService
    {
        public static Bitmap GenerateQrCode(string text)
        {
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);

                QRCode qrCode = new QRCode(qrCodeData);
                Bitmap qrCodeImage = qrCode.GetGraphic(10); 

                return qrCodeImage;
            }
        }
    }
}

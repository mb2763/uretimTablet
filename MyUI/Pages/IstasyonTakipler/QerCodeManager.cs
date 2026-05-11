 
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;

namespace MyUI.Pages.IstasyonTakipler;

public static class QuerCodeManager
{


    public static string GetQuerCode(string QRCodeText)
    {
        string QRByte = "";
         using (MemoryStream ms = new())
         {
             QRCodeGenerator qrCodeGenerate = new();
             QRCodeData qrCodeData = qrCodeGenerate.CreateQrCode(QRCodeText, QRCodeGenerator.ECCLevel.Q);
             QRCode qrCode = new(qrCodeData);
             using Bitmap qrBitMap = qrCode.GetGraphic(20);
             qrBitMap.Save(ms, ImageFormat.Png);
             string base64 = Convert.ToBase64String(ms.ToArray());
             QRByte = string.Format("data:image/png;base64,{0}", base64);
             qrCodeGenerate.Dispose();
             qrCodeData.Dispose();
             qrCode.Dispose();
             qrBitMap.Dispose(); 
        }
        GC.Collect(); 
        return QRByte;
    }

   


}

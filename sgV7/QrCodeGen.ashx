<%@ WebHandler Language="C#" Class="QrCodeGen" %>

using System;
using System.Web;

public class QrCodeGen : IHttpHandler
{
    
    public void ProcessRequest (HttpContext context) {

        //Get value to encode from querystring
        string valueToEncode = context.Request["code"];
            //context.Request["code"];
        QRCoder.QRCodeGenerator qrGenerator = new QRCoder.QRCodeGenerator();

        QRCoder.QRCodeGenerator.QRCode qrCode = qrGenerator.CreateQrCode(valueToEncode, QRCoder.QRCodeGenerator.ECCLevel.Q);
            
        using (System.Drawing.Bitmap bitMap = qrCode.GetGraphic(3))
        {
            using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
            {
                bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                byte[] byteImage = ms.ToArray();
                     context.Response.ContentType = "image/gif";
                     context.Response.BinaryWrite(byteImage);

            }
        
        }
             
      }
 
    public bool IsReusable {
        get {
            return false;
        }
    }
}

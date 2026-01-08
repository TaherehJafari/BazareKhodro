<%@ WebHandler Language="C#" Class="BarcodeGen" %>

using System;
using System.Web;
using Neodynamic.SDK.Barcode;

public class BarcodeGen : IHttpHandler {

    public void ProcessRequest (HttpContext context) {

        //Get value to encode from querystring
        string valueToEncode = context.Request["code"];

        //Create BarcodeProfessional object        
        Neodynamic.SDK.Barcode.BarcodeProfessional bc = new Neodynamic.SDK.Barcode.BarcodeProfessional();

        //Set barcode standard
        bc.Symbology = Neodynamic.SDK.Barcode.Symbology.Code128;
        //Set value to encode
        bc.Code = valueToEncode;
        bc.DisplayCode = false;
        bc.BarHeight = 0.4;
        //Generate barcode        
        context.Response.ContentType = "image/gif";
        context.Response.BinaryWrite(bc.GetBarcodeImage(System.Drawing.Imaging.ImageFormat.Gif));
    }

    public bool IsReusable {
        get {
            return false;
        }
    }
}

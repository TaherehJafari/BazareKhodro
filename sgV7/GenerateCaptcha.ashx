<%@ WebHandler Language="C#" Class="GenerateCaptcha" %>


using System;
using System.Web;
using System.IO;
using System.Web.SessionState;
using System.Drawing;
using System.Drawing.Imaging;
using  System.Drawing.Drawing2D;

public class GenerateCaptcha : IHttpHandler,IRequiresSessionState  {


    public void ProcessRequest(HttpContext context)
    {
        //var GuID = Guid.NewGuid().ToString().Substring(0, 6);

        //while (GuID == Guid.Empty.ToString())
        //    GuID = Guid.NewGuid().ToString().Substring(0, 6);

        //HttpContext.Current.Session["captcha"] = GuID;

        int width = 200;
        int height = 60;

        var captchaCode = CSCaptchaCodeASPNETCore.Captcha.GenerateCaptchaNumberCode();
        var result = CSCaptchaCodeASPNETCore.Captcha.GenerateCaptchaImage(width, height, captchaCode);

        HttpContext.Current.Session["captcha"] = result.CaptchaCode;
        HttpContext.Current.Session["captchaReserveHall"] = result.CaptchaCode;
        //    Stream memStream = new MemoryStream(result.CaptchaByteData);




        //Write the image as response, so it can be displayed
        //  context.Response.ContentType = "image/jpeg";
        context.Response.BinaryWrite(result.CaptchaByteData);

    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

    public Bitmap GenerateImage(int Width, int Height, string Phrase)
    {
        Bitmap CaptchaImg = new Bitmap(Width, Height);
        Random Randomizer = new Random();
        Graphics Graphic = Graphics.FromImage(CaptchaImg);
        Graphic.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
        Graphic.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
        //Set height and width of captcha image
        Graphic.FillRectangle(new SolidBrush(Color.Black), 0, 0, Width, Height);
        //Rotate text a little bit
        Graphic.RotateTransform(-3);
        Graphic.DrawString(Phrase, new Font("Verdana", 30),
            new SolidBrush(Color.White), 15, 15);
        Graphic.Flush();
        return CaptchaImg;
    }

}
<%@ WebHandler Language="C#" Class="Captcha" %>

using System;
using System.Web;
using System.Drawing;
using System.IO;

public class Captcha : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) 
    {
        
        MemoryStream memStream = new MemoryStream();
       // string phrase = Convert.ToString(HttpContext.Current.Session["Captcha"]);
        string phrase = Convert.ToString(HttpContext.Current.Request["Captcha"]);

        //Generate an image from the text stored in session
        Bitmap imgCapthca = GenerateImage(160, 55, phrase);
        imgCapthca.Save(memStream, System.Drawing.Imaging.ImageFormat.Jpeg);
        byte[] imgBytes = memStream.GetBuffer();

        imgCapthca.Dispose();
        memStream.Close();

        //Write the image as response, so it can be displayed
        context.Response.ContentType = "image/jpeg";
        context.Response.BinaryWrite(imgBytes);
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
        Bitmap bmp = new Bitmap(HttpContext.Current.Server.MapPath("~\\captchaback.jpg")); //background image
        Bitmap CaptchaImg = new Bitmap(bmp, new Size(Width, Height));


        //Bitmap CaptchaImg = new Bitmap(Width, Height);بدون تصویر پس زمینه
        
        Random Randomizer = new Random();
        Graphics Graphic = Graphics.FromImage(CaptchaImg);
        Graphic.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
        Graphic.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
        //Set height and width of captcha image
       // Graphic.FillRectangle(new SolidBrush(Color.DarkSlateGray), 0, 0, Width, Height);// LightSlateGray-->backgroundColor
        //Rotate text a little bit
        Graphic.RotateTransform(-6);
        
        Graphic.DrawString(Phrase, new Font("Verdana", 22, FontStyle.Bold), new SolidBrush(Color.OrangeRed), 10, 10);
        Graphic.Flush();
        return CaptchaImg;
    } 
   
}
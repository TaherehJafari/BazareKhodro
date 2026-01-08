using Svg;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for ImgeFixSize
/// </summary>
public class ImgeFixSize
{
    public static ImageCodecInfo GetEncoder(ImageFormat format)
    {
        ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();

        foreach (ImageCodecInfo codec in codecs)
        {
            if (codec.FormatID == format.Guid)
            {
                return codec;
            }
        }
        return null;
    }

    public static int SaveImage(ref string Name, FileUpload Fileupload, String Adress, int? Width, int? Height, string color, bool Check = true, bool CheckFile = true, bool isBanner = false)
    {
        string extension = null;
        extension = System.IO.Path.GetExtension(Fileupload.FileName).ToLower();

        if (CheckFile == true)
        {
            if (Fileupload.PostedFile.ContentLength > 2002400 && !isBanner) 
            {
                return -1;
            }

            if ((extension != ".jpg") && (extension != ".gif") && (extension != ".png") && (extension != ".jpeg") && (extension != ".ico") && (extension != ".bmp") && (extension != ".svg"))
            {
                return -2;
            }
        }


        ImageCodecInfo PngEncoder = GetEncoder(ImageFormat.Jpeg);
        switch (extension)
        {
            case ".gif":
                PngEncoder = GetEncoder(ImageFormat.Gif);
                break;
            case ".png":
                PngEncoder = GetEncoder(ImageFormat.Png);
                break;

        }
        if (Name == null)
        {
            //Guid gu = Guid.NewGuid();
            Name = DateTime.Now.Ticks + extension;
        }
        else
        {
            if (System.IO.Path.GetExtension(Name) == "")
                Name = Name + extension;
        }

        System.Drawing.Imaging.Encoder myEncoder = System.Drawing.Imaging.Encoder.Quality;
        EncoderParameters myEncoderParameters = new EncoderParameters(1);
        EncoderParameter myEncoderParameter;
        if (isBanner)
            myEncoderParameter = new EncoderParameter(myEncoder, 100L);
        else
            myEncoderParameter = new EncoderParameter(myEncoder, 75L);
        myEncoderParameters.Param[0] = myEncoderParameter;


        // Svg.SvgDocument svgDocument = Svg.SvgDocument.Open(Fileupload.PostedFile.InputStream);
        //Bitmap bmp = svgDocument.Draw(12, 12);						
        //bmp.Save(@"c:\temp\sample.png", ImageFormat.Png);

        if (extension == ".svg")
        {
            Fileupload.SaveAs(Adress + Name);

            Svg.SvgDocument svgDocument = Svg.SvgDocument.Open(Adress + Name);
            // SvgUnit ss=svgDocument.Height;
            //     Bitmap bmp = svgDocument.Draw(4000, 4000);
            //   bmp.Save(Adress + Name);
            svgDocument.Height = 500;
            svgDocument.Width = 500;
            svgDocument.X = 10;
            svgDocument.X = 50;
            return 0;
        }

        System.Drawing.Image imgPhoto = System.Drawing.Image.FromStream(Fileupload.PostedFile.InputStream);

        int sourceWidth = imgPhoto.Width;
        int sourceHeight = imgPhoto.Height;
        if (Width == null)
            Width = sourceWidth;

        if (Height == null)
            Height = sourceHeight;

        int sourceX = 0;
        int sourceY = 0;
        int destX = 0;
        int destY = 0;

        float nPercent = 0;
        float nPercentW = 0;
        float nPercentH = 0;

        nPercentW = ((float)Width / (float)sourceWidth);
        nPercentH = ((float)Height / (float)sourceHeight);
        if (nPercentH < nPercentW)
        {
            nPercent = nPercentH;
            destX = System.Convert.ToInt16((Width -
                          (sourceWidth * nPercent)) / 2);
        }
        else
        {
            nPercent = nPercentW;
            destY = System.Convert.ToInt16((Height -
                          (sourceHeight * nPercent)) / 2);
        }

        int destWidth = (int)(sourceWidth * nPercent);
        int destHeight = (int)(sourceHeight * nPercent);

        //System.Drawing.Imaging.Encoder myEncoder = System.Drawing.Imaging.Encoder.Quality;
        //EncoderParameters myEncoderParameters = new EncoderParameters(1);
        //EncoderParameter myEncoderParameter = new EncoderParameter(myEncoder, 100L);
        //myEncoderParameters.Param[0] = myEncoderParameter;

        Bitmap bmPhoto = null;
        if (Check == true && sourceWidth != Width && sourceHeight != Height)
        {
            bmPhoto = new Bitmap((int)Width, (int)Height,
                            PixelFormat.Format24bppRgb);
            bmPhoto.SetResolution(imgPhoto.HorizontalResolution,
                             imgPhoto.VerticalResolution);

            Graphics grPhoto = Graphics.FromImage(bmPhoto);
            // grPhoto.Clear(Color.White);

            System.Drawing.Color myColor = System.Drawing.ColorTranslator.FromHtml(color);
            grPhoto.Clear(myColor);

            //grPhoto.InterpolationMode = InterpolationMode.HighQualityBicubic;

            grPhoto.DrawImage(imgPhoto,
                new Rectangle(destX, destY, destWidth, destHeight),
                new Rectangle(sourceX, sourceY, sourceWidth, sourceHeight),
                GraphicsUnit.Pixel);

            grPhoto.Dispose();
        }
        else
        {
            bmPhoto = new Bitmap(imgPhoto, (int)Width, (int)Height);
            Graphics oGraphicsS = Graphics.FromImage(bmPhoto);
            oGraphicsS.SmoothingMode = SmoothingMode.AntiAlias;
            oGraphicsS.InterpolationMode = InterpolationMode.Default;
            oGraphicsS.DrawImage(bmPhoto, 0, 0, (int)Width, (int)Height);
        }
        
        bmPhoto.Save(Adress + Name, PngEncoder, myEncoderParameters);
        return 0;
    }
    public  static System.Drawing.Image FixedSize(System.Drawing.Image imgPhoto, int Width, int Height,string color,bool Check=true)
    {
        int sourceWidth = imgPhoto.Width;
        int sourceHeight = imgPhoto.Height;
        int sourceX = 0;
        int sourceY = 0;
        int destX = 0;
        int destY = 0;

        float nPercent = 0;
        float nPercentW = 0;
        float nPercentH = 0;

        nPercentW = ((float)Width / (float)sourceWidth);
        nPercentH = ((float)Height / (float)sourceHeight);
        if (nPercentH < nPercentW)
        {
            nPercent = nPercentH;
            destX = System.Convert.ToInt16((Width -
                          (sourceWidth * nPercent)) / 2);
        }
        else
        {
            nPercent = nPercentW;
            destY = System.Convert.ToInt16((Height -
                          (sourceHeight * nPercent)) / 2);
        }

        int destWidth = (int)(sourceWidth * nPercent);
        int destHeight = (int)(sourceHeight * nPercent);


        //System.Drawing.Imaging.Encoder myEncoder = System.Drawing.Imaging.Encoder.Quality;
        //EncoderParameters myEncoderParameters = new EncoderParameters(1);
        //EncoderParameter myEncoderParameter = new EncoderParameter(myEncoder, 100L);
        //myEncoderParameters.Param[0] = myEncoderParameter;

        Bitmap bmPhoto = null;
        if (Check == true)
        {
          bmPhoto=  new Bitmap(Width, Height,
                          PixelFormat.Format24bppRgb);
            bmPhoto.SetResolution(imgPhoto.HorizontalResolution,
                             imgPhoto.VerticalResolution);

            Graphics grPhoto = Graphics.FromImage(bmPhoto);
            // grPhoto.Clear(Color.White);

            System.Drawing.Color myColor = System.Drawing.ColorTranslator.FromHtml(color);
            grPhoto.Clear(myColor);

            grPhoto.InterpolationMode = InterpolationMode.HighQualityBicubic;

            grPhoto.DrawImage(imgPhoto,
                new Rectangle(destX, destY, destWidth, destHeight),
                new Rectangle(sourceX, sourceY, sourceWidth, sourceHeight),
                GraphicsUnit.Pixel);

            grPhoto.Dispose();

        }
        else

        {
     
            bmPhoto = new Bitmap(imgPhoto, Width, Height);
            Graphics oGraphicsS = Graphics.FromImage(bmPhoto);
            oGraphicsS.SmoothingMode = SmoothingMode.AntiAlias;
            oGraphicsS.InterpolationMode = InterpolationMode.Default;
            oGraphicsS.DrawImage(bmPhoto, 0, 0, Width, Height);
        
        }

        return bmPhoto;
    }
}
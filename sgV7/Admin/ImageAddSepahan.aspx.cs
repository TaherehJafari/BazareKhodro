using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_ImageAddSepahan : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        if (!IsPostBack)
        {
            if (Request.QueryString["Id"] != "")
                BindData();
            else
                GetSizeImage();
        }
    }
      
    public void BindData()
    {
        DataTable Dt_Image = Portal.ImageSepahan.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Image.Rows.Count > 0)
        {
            if (Dt_Image.Rows[0]["Image"] != DBNull.Value)
            {
                hfImagename.Value = Dt_Image.Rows[0]["Image"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/ImageSepahan/Small/" + Dt_Image.Rows[0]["Image"].ToString();
                ProductImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                ProductImage.Visible = false;
            }

            txtAdress.Text = Function.GetNullString(Dt_Image.Rows[0]["Adress"]);
            txttitle.Text = Function.GetNullString(Dt_Image.Rows[0]["Title"]);
            chbShow.Checked = Function.GetNotNullBooleanValue(Dt_Image.Rows[0]["IsShow"]);
            txtStartDate.Text = Function.GetNullString(Dt_Image.Rows[0]["StartDate"]);
            txtEndDate.Text = Function.GetNullString(Dt_Image.Rows[0]["EndDate"]);

            GetSizeImage();
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            DateTime NowDate = DateTime.Now;

            PersianCalendar _PersianCalendar = new PersianCalendar();
            string Now = string.Format("{0}/{1}/{2}", _PersianCalendar.GetYear(NowDate).ToString("0000"), _PersianCalendar.GetMonth(NowDate).ToString("00"), _PersianCalendar.GetDayOfMonth(NowDate).ToString("00"));

            if (txtEndDate.Text.CompareTo(Now) < 0)
            {
                lblMsg.Text = "زمان وارد شده غیرمجاز است";
                return;
            }           

            string name = hfImagename.Value;
            string Url = null;
            if (hfFileUploadImage.Value != "")
            {
                name = hfFileUploadImage.Value;
            }

            if (FileUpload.HasFile || hfFileUploadImage.Value != "")
            {
                if (FileUpload.PostedFile.ContentLength > 1002400)
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "فایل ارسالی باید به یکی از فرمت های jpg,png,jpeg,ico باشد"), true);
                    return;
                }
                string extension = null;
                extension = System.IO.Path.GetExtension(FileUpload.FileName).ToLower();
                if (hfFileUploadImage.Value != "")
                {
                    extension = System.IO.Path.GetExtension(hfFileUploadImage.Value).ToLower();
                }
                if ((extension != ".jpg") && (extension != ".gif") && (extension != ".png") && (extension != ".jpeg") && (extension != ".ico") && (extension != ".bmp"))
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "فایل ارسالی باید به یکی از فرمت های jpg,png,jpeg,ico باشد"), true);
                    return;
                }

                Guid gu = Guid.NewGuid();


                if (hfImagename.Value == "")
                    name = gu.ToString() + extension;

                System.Drawing.Image imgFile = System.Drawing.Image.FromStream(FileUpload.PostedFile.InputStream);
                int ThisImageWidth = Convert.ToInt32(imgFile.PhysicalDimension.Width);
                int ThisImageHeight = Convert.ToInt32(imgFile.PhysicalDimension.Height);

                int newWidth = 50;
                int newHeight = 50;//newWidth / sngRatio;
                int LargWidth = 0;
                int LargHeight = 0;
                if (lblSizeImageSmall.Text != "")
                {
                    newWidth = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[0]);
                    newHeight = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[1]);
                }
                if (lblSizeImageW.Text != "")
                {
                    LargWidth = Convert.ToInt32(lblSizeImageW.Text);
                    LargHeight = Convert.ToInt32(lblSizeImageH.Text);
                }
                else
                {
                    LargWidth = ThisImageWidth;
                    LargHeight = ThisImageHeight;
                }

               
                Bitmap bmp1 = new Bitmap(FileUpload.FileContent);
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
                System.Drawing.Imaging.Encoder myEncoder = System.Drawing.Imaging.Encoder.Quality;
                EncoderParameters myEncoderParameters = new EncoderParameters(1);
                EncoderParameter myEncoderParameter = new EncoderParameter(myEncoder, 95L);
                myEncoderParameters.Param[0] = myEncoderParameter;

                #region small

                string directory = Server.MapPath(@"~\Upload\ImageSepahan\Small\\");

                //Bitmap lBMPS = new Bitmap(bmp1, newWidth, newHeight);
                //Graphics oGraphicsS = Graphics.FromImage(lBMPS);
                //oGraphicsS.SmoothingMode = SmoothingMode.HighQuality;
                //oGraphicsS.InterpolationMode = InterpolationMode.High;
                //oGraphicsS.DrawImage(bmp1, 0, 0, newWidth, newHeight);

                //ImageConverter small = new ImageConverter();
                //byte[] byS = (byte[])small.ConvertTo(lBMPS, typeof(byte[]));
                //{
                //    lBMPS.Save(directory + name, PngEncoder, myEncoderParameters);
                //}

                System.Drawing.Image SmallImage = ImgeFixSize.FixedSize(bmp1, newWidth, newHeight, hfColor.Value);
                SmallImage.Save(directory + name, PngEncoder, myEncoderParameters);

                #endregion small

                #region Large

                string directoryNortmal = Server.MapPath(@"~\Upload\ImageSepahan\Large\\");
                if (bmp1.Size.Height == LargHeight && bmp1.Size.Width == LargWidth)
                {
                    FileUpload.SaveAs(directoryNortmal + name);
                }
                else
                {
                    //Bitmap lBMP = new Bitmap(bmp1, LargWidth, LargHeight);
                    //Graphics oGraphicsl = Graphics.FromImage(lBMP);
                    //oGraphicsl.SmoothingMode = SmoothingMode.HighQuality;
                    //oGraphicsl.InterpolationMode = InterpolationMode.High;
                    //oGraphicsl.DrawImage(bmp1, 0, 0, LargWidth, LargHeight);
                    //ImageConverter ss = new ImageConverter();
                    //byte[] by = (byte[])ss.ConvertTo(lBMP, typeof(byte[]));
                    //lBMP.Save(directoryNortmal + name, PngEncoder, myEncoderParameters);
                    System.Drawing.Image LargImage = ImgeFixSize.FixedSize(bmp1, LargWidth, LargHeight, hfColor.Value);
                    LargImage.Save(directoryNortmal + name, PngEncoder, myEncoderParameters);
                }

                #endregion

            }

            if (Function.GetNullString(txtAdress.Text) != null)
                if (txtAdress.Text.ToString().StartsWith("http"))
                    Url = txtAdress.Text;
                else
                    Url = "http://" + txtAdress.Text;


            DataRow Dr_Save = Portal.ImageSepahan.InsertRow(Function.GetNullString(name), Url, txttitle.Text, Function.GetNotNullIntegerValue(Session["Admin"]), DateTime.Now, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "IsShow", chbShow.Checked , "StartDate" ,Function.ConvertToMiladi(txtStartDate.Text) , "EndDate", Function.ConvertToMiladi(txtEndDate.Text) });

            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))

                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

        }
    }
    private static Size GetNewImageSize(int width, int height, int maxSize)
    {
        double multiplier;
        if (width > maxSize)
        {
            if (width > height)
            {
                // Landscape
                multiplier = (double)maxSize / (double)width;
            }
            else
            {
                // Portrait
                multiplier = (double)maxSize / (double)height;
            }
            return new Size(Convert.ToInt32(multiplier * width), Convert.ToInt32(multiplier * height));
        }
        else
            return new Size(Convert.ToInt32(width), Convert.ToInt32(height));
    }

    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {

        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\ImageSepahan\\Small\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\ImageSepahan\\Small\" + hfImagename.Value));
        }
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\ImageSepahan\\Large\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\ImageSepahan\\Large\" + hfImagename.Value));
        }
        hfImagename.Value = "";
        Portal.ImageSepahan.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ProductImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDeleteImage.Visible = false;

    }

    private ImageCodecInfo GetEncoder(ImageFormat format)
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


    protected void drpPublic_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetSizeImage();
    }

    public void GetSizeImage()
    {
        DataTable dt = Portal.Setting.SelectRow(200, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {

            lblSizeImageW.Text = dt.Rows[0]["ImageLargeW"].ToString();
            lblSizeImageH.Text = dt.Rows[0]["ImageLargeH"].ToString();
            lblSizeImageSmall.Text = dt.Rows[0]["ImageSmallW"].ToString() + "*" + dt.Rows[0]["ImageSmallH"].ToString();
            if (!string.IsNullOrEmpty(dt.Rows[0]["Color"].ToString()))
                hfColor.Value = dt.Rows[0]["Color"].ToString();

            SizeImage.Visible = true;
        }
        else
        {
            SizeImage.Visible = false;
            lblSizeImageW.Text = "";
            lblSizeImageH.Text = "";
            lblSizeImageSmall.Text = "";
        }
    }
}
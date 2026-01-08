using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Configuration;
using System.Drawing.Imaging;

public partial class Admin_NewsCategory : System.Web.UI.Page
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
        if (Request.QueryString["Id"] != "0")
                BindData();
            GetSizeImage();
        }
    }

    public void BindData()
    {
        DataTable Dt_NewsCategory = NewsCategory.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_NewsCategory.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_NewsCategory.Rows[0]["Title"]);
   
           
            txtDescription.Text = Function.GetNullString(Dt_NewsCategory.Rows[0]["Description"]);
if (Dt_NewsCategory.Rows[0]["Image"] != "")
            {
                hfImagename.Value = Dt_NewsCategory.Rows[0]["Image"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/NewsCategory/" + Dt_NewsCategory.Rows[0]["Image"].ToString();
                ProductImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                ProductImage.Visible = false;
            }
        }
    }
    public void GetSizeImage()
    {
        DataTable dt = Portal.Setting.SelectRow(28, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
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
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string name = hfImagename.Value;

        if (FileUpload.HasFile)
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

            if (lblSizeImageSmall.Text != "")
            {
                newWidth = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[0]);
                newHeight = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[1]);
            }
      
   

            //}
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

            string directory = Server.MapPath(@"~\Upload\NewsCategory\");

  
            System.Drawing.Image SmallImage = ImgeFixSize.FixedSize(bmp1, newWidth, newHeight, hfColor.Value,true);
            SmallImage.Save(directory + name, PngEncoder, myEncoderParameters);
            //}

            #endregion small



        }

        DataRow Dr_Save = NewsCategory.InsertRow(txtTitle.Text, Convert.ToInt32(Request.QueryString["IdParent"]), DateTime.Now, Convert.ToInt32(Session["Admin"]), txtDescription.Text, name, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]) });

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

    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\NewsCategory\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\NewsCategory\" + hfImagename.Value));
        }
   
        hfImagename.Value = "";
        NewsCategory.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ProductImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDeleteImage.Visible = false;
    }
}
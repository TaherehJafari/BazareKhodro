using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Drawing.Imaging;
using System.Configuration;

public partial class Admin_GalleryImage : System.Web.UI.Page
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
            {
                BindData();

            }
            else
                GetSizeImage();

            if (Request.QueryString["IsImage"] == "0")
            {
                Password.Visible = true;
            }
        }
    }

    public void BindData()
    {
        DataTable Dt_GalleryImage = GalleryImage.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_GalleryImage.Rows.Count > 0)
        {


            txtPass.Text =Function.GetNullString(Dt_GalleryImage.Rows[0]["Password"]);
if (Dt_GalleryImage.Rows[0]["Image"] != DBNull.Value)
            {
                hfImagename.Value = Dt_GalleryImage.Rows[0]["Image"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/Image/Small/" + Dt_GalleryImage.Rows[0]["Image"].ToString();
                ProductImage.Visible = true;
           
            }
            else
            {
                btnDeleteImage.Visible = false;
                ProductImage.Visible = false;
            }
hfImagename.Value = Dt_GalleryImage.Rows[0]["Image"].ToString();

            txtTitle.Text = Function.GetNullString(Dt_GalleryImage.Rows[0]["Title"]);
            txtDescription.Text = Function.GetNullString(Dt_GalleryImage.Rows[0]["Description"]);
            GetSizeImage();

            chbSpecial.Checked = Function.GetNotNullBooleanValue(Dt_GalleryImage.Rows[0]["Special"]);
        }
    }

    public void GetSizeImage()
    {
        DataTable dt = Portal.Setting.SelectRow(Convert.ToInt32(6), ConfigurationManager.AppSettings["Master"].ToString(), "Image");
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

        try
        {
            if (Session["Admin"] != null)
            {
                string Name = null;

                if (FileUpload.HasFile || hfFileUploadImage.Value != "")
                {
                    if (hfImagename.Value != "")
                        Name = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);
                    int Save = 0;

                    #region SmallImage
                    int? Width = null;
                    int? Height = null;
                    if (lblSizeImageSmall.Text != "")
                    {
                        Width = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[0]);
                        Height = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[1]);
                    }
                    string directory = Server.MapPath(@"~\Upload\Image\Small\\");
                    Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directory, Width, Height, hfColor.Value, ChekRsize.Checked);
                    if (Save != 0)
                        throw (new Exception(Save.ToString()));
                    #endregion SmallImage

                    #region LargeImage
                    int? WidthLarge = null;
                    int? HeightLarge = null;
                    if (lblSizeImageW.Text != "")
                        WidthLarge = Convert.ToInt32(lblSizeImageW.Text);
                    if (lblSizeImageH.Text != "")
                        HeightLarge = Convert.ToInt32(lblSizeImageH.Text);

                    string directoryLarge = Server.MapPath(@"~\Upload\Image\Large\\");
                    Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directoryLarge, WidthLarge, HeightLarge, hfColor.Value, ChekRsize.Checked, false);
                    if (Save != 0)
                        throw (new Exception(Save.ToString()));
                    #endregion LargeImage


                }
                else
                {
                    if (hfImagename.Value != "")
                        Name = hfImagename.Value;
                    else
                        throw (new Exception("-3"));

                }

                DataRow Dr_Save = GalleryImage.InsertRow(Convert.ToInt32(Request.QueryString["IdParent"]), Function.GetNullString(Name), txtTitle.Text, txtDescription.Text, Convert.ToInt32(Session["Admin"]), DateTime.Now, new object[] { "Id", (Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]), "IsImage", Request.QueryString["IsImage"], "Password", Function.GetNullString(txtPass.Text), "Special", chbSpecial.Checked });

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
        catch (Exception ex)
        {
            if (ex.Message.ToString() == "-1")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "حجم  عکس زیاد می باشد"), true);
            if (ex.Message.ToString() == "-2")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "فایل ارسالی باید به یکی از فرمت های jpg,png,jpeg,ico باشد"), true);
           
            if (ex.Message.ToString() == "-3")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "عکس را انتخاب کنید"), true);
          
            
            return;
        }
    }
    
    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Admin\Upload\GalleryImage\\Small\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Admin\Upload\GalleryImage\\Small\" + hfImagename.Value));
        }
        if (System.IO.File.Exists(Server.MapPath(@"~\Admin\Upload\GalleryImage\\Large\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Admin\Upload\GalleryImage\\Large\" + hfImagename.Value));
        }
        hfImagename.Value = "";
        GalleryImage.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ProductImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDeleteImage.Visible = false;
    }
}
using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Configuration;

public partial class Admin_SiteInfo : System.Web.UI.Page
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
        }
    }

    public void GetSizeImage()
    {
        DataTable dt = Portal.Setting.SelectRow(54, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {
 
            lblSizeImageSmall.Text = dt.Rows[0]["ImageSmallW"].ToString() + "*" + dt.Rows[0]["ImageSmallH"].ToString();

            if (!string.IsNullOrEmpty(dt.Rows[0]["Color"].ToString()))
                hfColor.Value = dt.Rows[0]["Color"].ToString();

            SizeImage.Visible = true;
        }
        else
        {
            SizeImage.Visible = false;
    
            lblSizeImageSmall.Text = "";
        }
    }

    public void BindData()
    {
        DataTable Dt_SiteInfo = SiteInfo.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_SiteInfo.Rows.Count > 0)
        {
            txtName.Text = Function.GetNullString(Dt_SiteInfo.Rows[0]["Name"]);
            if (Dt_SiteInfo.Rows[0]["Icon"] != DBNull.Value)
            {
                hfImagename.Value = Dt_SiteInfo.Rows[0]["Icon"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/Image/Small/" + Dt_SiteInfo.Rows[0]["Icon"].ToString();
                ProductImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                ProductImage.Visible = false;
            }
            txtInfo.Text = Function.GetNullString(Dt_SiteInfo.Rows[0]["Info"]);
        }
        UpdatePanel.Update();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string name = hfImagename.Value;


        if (FileUpload.HasFile)
        {
            string extension = null;
            extension = System.IO.Path.GetExtension(FileUpload.FileName).ToLower();
            if ((extension != ".jpg") && (extension != ".gif") && (extension != ".bmp") && (extension != ".png") && (extension != ".dib") && (extension != ".jpeg") && (extension != ".jpe") && (extension != ".jfif") && (extension !=".tif") && (extension != ".tiff"))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("ShowAlert('{0}')", "فایل ارسالی باید تصویر باشد"), true);
                return;
            }
            else
            {
                if (hfImagename.Value == "")
                    name = DateTime.Now.Ticks + extension;


                #region SmallImage
                int Save = 0;
                int? Width = 30;
                int? Height = 30;
                if (lblSizeImageSmall.Text != "")
                {
                    Width = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[0]);
                    Height = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[1]);
                }
                string directory = Server.MapPath(@"~\Upload\Image\Small\\");
                Save = ImgeFixSize.SaveImage(ref name, FileUpload, directory, Width, Height, hfColor.Value, true);
                if (Save != 0)
                    throw (new Exception(Save.ToString()));
                #endregion SmallImage

            }
        }

        DataRow Dr_Save = SiteInfo.InsertRow(txtName.Text, name, txtInfo.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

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
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\SiteInfo\\Small\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\SiteInfo\\Small\" + hfImagename.Value));
        }
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\SiteInfo\\Large\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\SiteInfo\\Large\" + hfImagename.Value));
        }
        hfImagename.Value = "";
        SiteInfo.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ProductImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDeleteImage.Visible = false;
    }
}
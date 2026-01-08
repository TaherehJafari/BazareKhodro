using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Configuration;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_BlogPostCategoryAdd : System.Web.UI.Page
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
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 9))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 9);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
        if (Request.QueryString["Id"] != "0")
                BindData();
            GetSizeImage();
        }
    }
    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
    public void BindData()
    {
        DataTable Dt_BlogPostCategory = BlogPostCategory.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_BlogPostCategory.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_BlogPostCategory.Rows[0]["Title"]);
   
           
            txtDescription.Text = Function.GetNullString(Dt_BlogPostCategory.Rows[0]["Description"]);
if (Dt_BlogPostCategory.Rows[0]["Image"] != "")
            {
                hfImagename.Value = Dt_BlogPostCategory.Rows[0]["Image"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/BlogPostCategory/" + Dt_BlogPostCategory.Rows[0]["Image"].ToString();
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
        DataTable dt = Portal.Setting.SelectRow(33, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {
            lblSizeImageW.Text = dt.Rows[0]["ImageLargeW"].ToString();
            lblSizeImageH.Text = dt.Rows[0]["ImageLargeH"].ToString();
            lblSizeImageSmall.Text = (dt.Rows[0]["ImageSmallW"].ToString() == "" ? "50" : dt.Rows[0]["ImageSmallW"].ToString()) + "*" + (dt.Rows[0]["ImageSmallH"].ToString() == "" ? "50" : dt.Rows[0]["ImageSmallH"].ToString());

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


            string Name = null;
            if (FileUpload.HasFile)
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
                string directory = Server.MapPath(@"~\Upload\BlogPostCategory\");
                Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directory, Width, Height, null, false);
                if (Save != 0)
                    throw (new Exception(Save.ToString()));
                #endregion SmallImage

            }
            else
            {
                if (hfImagename.Value != "")
                    Name = hfImagename.Value;
            }



        DataRow Dr_Save = BlogPostCategory.InsertRow(txtTitle.Text, Convert.ToInt32(Request.QueryString["IdParent"]), DateTime.Now, Convert.ToInt32(Session["Admin"]), txtDescription.Text, Name, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]) });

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
       catch (Exception ex)
       {
           if (ex.Message.ToString() == "-1")
               ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "حجم  عکس زیاد می باشد"), true);
           if (ex.Message.ToString() == "-2")
               ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "فایل ارسالی باید به یکی از فرمت های jpg,png,jpeg,ico باشد"), true);
           return;
       }
    }

    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\BlogPostCategory\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\BlogPostCategory\" + hfImagename.Value));
        }
   
        hfImagename.Value = "";
        BlogPostCategory.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ProductImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDeleteImage.Visible = false;
    }
}
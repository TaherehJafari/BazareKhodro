using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Drawing.Imaging;
using System.Text;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_Links : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 8))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 8);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");


                }
            }
            
            if (Request.QueryString["Id"] != "")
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
        DataTable Dt_Links = Links.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Links.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_Links.Rows[0]["Title"]);
            txtLink.Text = Function.GetNullString(Dt_Links.Rows[0]["Link"]);
          if (Dt_Links.Rows[0]["Image"] != DBNull.Value)
            {
                hfImagename.Value = Dt_Links.Rows[0]["Image"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/Links/Small/" + Dt_Links.Rows[0]["Image"].ToString();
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
        DataTable dt = Portal.Setting.SelectRow(31, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {
            lblSizeImageSmall.Text =( dt.Rows[0]["ImageSmallW"].ToString() == "" ? "50" : dt.Rows[0]["ImageSmallW"].ToString()) + "*" + (dt.Rows[0]["ImageSmallH"].ToString() == "" ? "50" : dt.Rows[0]["ImageSmallH"].ToString());
        }
    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["Admin"] != null)
            {

                string Name = null;

                if (FileUpload.HasFile)
                {
          
                    int Save = 0;
                    #region SmallImage

                 if(hfImagename.Value != "")
                        Name = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);

                    int? Width = 50;
                    int? Height = 50;
                    if (lblSizeImageSmall.Text != "")
                    {
                        Width = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[0]);
                        Height = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[1]);
                    }
                    string directory = Server.MapPath(@"~\Upload\Links\Small\\");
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

                DataRow Dr_Save = Links.InsertRow(txtTitle.Text, txtLink.Text, Function.GetNullString(Name), Function.GetNotNullIntegerValue(Session["Admin"]), DateTime.Now, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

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
            return;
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

    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Links\\Small\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Links\\Small\" + hfImagename.Value));
        }
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Links\\Large\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Links\\Large\" + hfImagename.Value));
        }
        hfImagename.Value = "";
        Links.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ProductImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDeleteImage.Visible = false;
    }
}
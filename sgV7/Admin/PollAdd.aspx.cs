using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Text;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;


public partial class Admin_Poll : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {


            StringBuilder sb = new StringBuilder();
            sb.Append("<script language='javascript'>window.parent.location='Login.aspx'</script>");
            if (!Page.ClientScript.IsClientScriptBlockRegistered(Page.GetType(), "redirect"))
                ClientScript.RegisterClientScriptBlock(Page.GetType(), "redirect", sb.ToString());
            return;
        }

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 3))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 3);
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
    public void GetSizeImage()
    {
        DataTable dt = Portal.Setting.SelectRow(32, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {
            lblSizeImageSmall.Text = (dt.Rows[0]["ImageSmallW"].ToString() == "" ? "50" : dt.Rows[0]["ImageSmallW"].ToString()) + "*" + (dt.Rows[0]["ImageSmallH"].ToString() == "" ? "50" : dt.Rows[0]["ImageSmallH"].ToString());

        }
    }

    public void BindData()
    {
        DataTable Dt_Poll = Poll.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Poll.Rows.Count > 0)
        {
            txtName.Text = Function.GetNullString(Dt_Poll.Rows[0]["Name"]);
            if (Dt_Poll.Rows[0]["Picture"] != DBNull.Value)
            {
                hfImagename.Value = Dt_Poll.Rows[0]["Picture"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/Poll/Small/" + Dt_Poll.Rows[0]["Picture"].ToString();
                ProductImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                ProductImage.Visible = false;
            }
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
                    if (hfImagename.Value != "")
                        Name = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);
                    int Save = 0;
                    #region SmallImage
                    int? Width = 50;
                    int? Height = 50;
                    if (lblSizeImageSmall.Text != "")
                    {
                        Width = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[0]);
                        Height = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[1]);
                    }
                    string directory = Server.MapPath(@"~\Upload\Poll\Small\\");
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

                DataRow Dr_Save = Poll.InsertRow(txtName.Text, Function.GetNullString(Name), Convert.ToInt32(Session["Admin"]), true, DateTime.Now, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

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

    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Poll\\Small\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Poll\\Small\" + hfImagename.Value));
        }

        hfImagename.Value = "";
        Poll.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ProductImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDeleteImage.Visible = false;
    }
}
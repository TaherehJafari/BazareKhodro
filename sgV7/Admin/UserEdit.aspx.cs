using System;
using System.Web.UI;
using System.Data;
using System.Text;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using Portal;
using System.Drawing;
using System.Web;

public partial class Admin_UserEdit : System.Web.UI.Page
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
            ddlUserType.DataSource = UserType.SelectAll();
            ddlUserType.DataValueField = "Id";
            ddlUserType.DataTextField = "Name";
            ddlUserType.DataBind();
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                txtDescription.SettingsHtmlEditing.AllowFormElements = true;
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 55))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 55);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(2))
                        Response.Redirect("NoAccess.aspx");
                }
                txtUser.Enabled = false;
            }
            else
                txtUser.Enabled = true;

            string Type = ConfigurationManager.AppSettings["Type"].ToString();
            if (Type == "4")
            {
                divTypeUser.Visible = false;
                rfvUserType.Enabled = false;
            }
            else
            {
                divTypeUser.Visible = true;
                rfvUserType.Enabled = true;
            }
            if (Request.QueryString["Id"] != "0")
            {
                BindData();
                GetSizeImage();
            }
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
    protected void txtDescription_HtmlCorrecting(object sender, DevExpress.Web.ASPxHtmlEditor.HtmlCorrectingEventArgs e)
    {
        e.Handled = false;
    }
    public void GetSizeImage()
    {
        DataTable dt = Portal.Setting.SelectRow(50, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {
            lblSizeImageW.Text = dt.Rows[0]["ImageLargeW"].ToString();
            lblSizeImageH.Text = dt.Rows[0]["ImageLargeH"].ToString();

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
    public void BindData()
    {
        DataTable Dt_Menu = Portal.User.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Menu.Rows.Count > 0)
        {
            ChbActive.Checked = Convert.ToBoolean(Dt_Menu.Rows[0]["Active"]);
            txtLastName.Text = Dt_Menu.Rows[0]["LastName"].ToString();
            txtName.Text = Dt_Menu.Rows[0]["Name"].ToString();
            txtUser.Text = Dt_Menu.Rows[0]["UserName"].ToString();
            txtTell.Text = Dt_Menu.Rows[0]["Mobile"].ToString();
            txtMarketerCode.Text = Dt_Menu.Rows[0]["MarketerCode"].ToString();
            txtCompanyName.Text = Dt_Menu.Rows[0]["CompanyName"].ToString();
            ddlUserType.SelectedValue = Dt_Menu.Rows[0]["UserTypeId"].ToString();
            rbMan.SelectedValue = bool.Parse(Dt_Menu.Rows[0]["IsMan"].ToString()) ? "0" : "1";
            txtDescription.Html = Function.GetNullString(Dt_Menu.Rows[0]["Description"]);
            
            if (Dt_Menu.Rows[0]["CompanyLogo"].ToString() != "")
            {
                hfImagename.Value = Dt_Menu.Rows[0]["CompanyLogo"].ToString();
                LogoImage.ImageUrl = "~/Upload/Concert/Manager/" + Dt_Menu.Rows[0]["CompanyLogo"].ToString();
                LogoImage.Visible = true;
            }
            else
            {
                LogoImage.Visible = false;
            }
            if (Convert.ToBoolean(Dt_Menu.Rows[0]["IsMarketer"]))
            {
                divMarketer.Style.Remove("display");
                divLink.Style.Remove("display");
                Uri url = new Uri(Request.Url.ToString());
                lblLink.Text = Request.Url.Host + "/Register.aspx?mc=" + Dt_Menu.Rows[0]["MarketerCode"].ToString();
            }
        }
    }
    protected void btnChangePssword_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = Portal.User.UpdatePassword( txtNPassword.Text, new object[] { "Id", Request.QueryString["Id"] });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1]), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')","  ثبت رکورد با مشکل مواجه شده است" ), true);
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string Name = null;
        if (FileUploadLogo.HasFile)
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
            string directory = Server.MapPath(@"~\Upload\Concert\Manager\");
            Save = ImgeFixSize.SaveImage(ref Name, FileUploadLogo, directory, Width, Height, null, false);
            if (Save != 0)
                throw (new Exception(Save.ToString()));
            System.Drawing.Image upImage = System.Drawing.Image.FromStream(FileUploadLogo.PostedFile.InputStream);
            ScaleImage(upImage, 70, Name);
            #endregion SmallImage
        }
        else
        {
            if (hfImagename.Value != "")
                Name = hfImagename.Value;
        }

        string MarketerCode = string.Empty;
        if (divMarketer.Style.Value.Contains("display: none") || !divMarketer.Style.Value.Contains("display"))
            MarketerCode = txtMarketerCode.Text;

        DataRow Dr_Save = Portal.User.InsertRow(txtUser.Text, txtNPassword.Text, txtName.Text, txtLastName.Text, Convert.ToBoolean(ChbActive.Checked),
            Convert.ToInt32(Request.QueryString["IdParent"]), txtTell.Text, txtCompanyName.Text, Name, ddlUserType.SelectedItem == null ? null : ddlUserType.SelectedItem.Value, rbMan.SelectedValue.ToString() == "0" ? true : false, new object[] { "Id",
            (Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]) , "Description", txtDescription.Html, "MarketerCode", MarketerCode});

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1]), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
    public static void ScaleImage(System.Drawing.Image image, int maxHeight, string Name)
    {
        var ratio = (double)maxHeight / image.Height;
        var newWidth = (int)(image.Width * ratio);
        var newHeight = (int)(image.Height * ratio);
        var newImage = new Bitmap(newWidth, newHeight);
        using (var g = Graphics.FromImage(newImage))
        {
            g.DrawImage(image, 0, 0, newWidth, newHeight);
        }

        newImage.Save(System.IO.Path.Combine(HttpContext.Current.Server.MapPath(@"~\Upload\"), Name));
    }
}



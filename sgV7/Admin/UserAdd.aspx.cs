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

public partial class Admin_UserAdd : System.Web.UI.Page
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
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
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
            GetSizeImage();
        }
    }
    protected void txtDescription_HtmlCorrecting(object sender, DevExpress.Web.ASPxHtmlEditor.HtmlCorrectingEventArgs e)
    {
        e.Handled = false;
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

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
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

            DataRow Dr_Save = Portal.User.InsertRow(txtUser.Text, txtPassword.Text, txtName.Text, txtLastName.Text, Convert.ToBoolean(ChbActive.Checked),
                Convert.ToInt32(Request.QueryString["IdParent"]), txtTell.Text, txtCompanyName.Text, Name, ddlUserType.SelectedItem == null?null: ddlUserType.SelectedItem.Value, rbMan.SelectedValue.ToString() == "0" ? true : false, new object[] { "Id",
                (Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]), "Description", txtDescription.Html.Replace("&#39;", "'"),
                "MarketerCode", hfMarketerCode.Value});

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



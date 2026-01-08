using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;

using System.Web;
using System.Configuration;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using DevExpress.Web.ASPxHtmlEditor;

public partial class Admin_MenuAdd : System.Web.UI.Page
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
            PageLoad();
            txtDescription.SettingsHtmlEditing.AllowFormElements = true;

            if (Request.QueryString["Id"] != "0")
            {
                BindData();
            }
            else
                GetSizeImage();

            if (Request.QueryString["PositionId"] != null)
            {
                rdPosition.SelectedValue = Request.QueryString["PositionId"];
            }
        }
    }

    protected void txtDescription_HtmlCorrecting(object sender, DevExpress.Web.ASPxHtmlEditor.HtmlCorrectingEventArgs e)
    {
        e.Handled = true;
    }

    public void PageLoad()
    {
        DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "Page", null);
        drpPage.DataSource = dt;
        drpPage.DataTextField = "Name";
        drpPage.DataValueField = "Value1";
        drpPage.DataBind();

        DataTable dtPosition = Portal.TbPublic.SelectAll(null, null, null, null, "Position", true);
        rdPosition.DataSource = dtPosition;
        rdPosition.DataTextField = "Name";
        rdPosition.DataValueField = "Value";
        rdPosition.DataBind();

        DataTable dtKind = Portal.TbPublic.SelectAll(null, null, null, null, "TypePage", true);
        rdKind.DataSource = dtKind;
        rdKind.DataTextField = "Name";
        rdKind.DataValueField = "Value";
        rdKind.DataBind();
        rdKind.SelectedValue = "1";

        ddlMenuType.DataSource = EnumHelper.EnumToDataTableByResource(typeof(EnumHelper.MenuType));
        ddlMenuType.DataTextField = "Desc";
        ddlMenuType.DataValueField = "Id";
        ddlMenuType.DataBind();
    }

    public void BindData()
    {
        DataTable Dt_Menu = Portal.Menu.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Menu.Rows.Count > 0)
        {
            chbShowIndex.Checked = Convert.ToBoolean(Dt_Menu.Rows[0]["ShowIndex"]);
            rdKind.SelectedValue = Dt_Menu.Rows[0]["Type"].ToString();
            ShowKind(rdKind.SelectedValue);
            rdKind.Enabled = false;
            ShowKind(Dt_Menu.Rows[0]["Type"].ToString());
            txtTitle.Text = Function.GetNullString(Dt_Menu.Rows[0]["Title"]);
            hfTitle.Value = Function.GetNullString(Dt_Menu.Rows[0]["Title"]);
            txtDescription.Html = Function.GetNullString(Dt_Menu.Rows[0]["Description"]);

            chOpenIframe.Checked = Convert.ToBoolean(Dt_Menu.Rows[0]["OpenIframe"]);
            rdPosition.SelectedValue = Function.GetNullString(Dt_Menu.Rows[0]["PositionId"]);
            chbShow.Checked = Function.GetNotNullBooleanValue(Dt_Menu.Rows[0]["IsShow"]);
            ChbTab.Checked = Convert.ToBoolean(Dt_Menu.Rows[0]["NewTab"]);
            chbAccess.Checked = Convert.ToBoolean(Dt_Menu.Rows[0]["Access"]);
            chShowSubMenu.Checked = Convert.ToBoolean(Dt_Menu.Rows[0]["ShowSubMenu"]);
            if (Dt_Menu.Rows[0]["Image"] != DBNull.Value)
            {
                hfImagename.Value = Dt_Menu.Rows[0]["Image"].ToString();
                btnDeleteImage.Visible = true;
                MenuImage.ImageUrl = "~/Upload/Menu/Small/" + Dt_Menu.Rows[0]["Image"].ToString();
                MenuImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                MenuImage.Visible = false;
            }
            drpPage.SelectedValue = Function.GetNullString(Dt_Menu.Rows[0]["PageId"]);
            if (Dt_Menu.Rows[0]["Type"].ToString() == "2")
            {
                drpPage.SelectedValue = Function.GetNullString(Dt_Menu.Rows[0]["PageId"].ToString().Split('/')[Dt_Menu.Rows[0]["PageId"].ToString().Split('/').Length - 1]);
                hfTitle.Value = Dt_Menu.Rows[0]["PageId"].ToString();
            }
            if (Dt_Menu.Rows[0]["Type"].ToString() == "3")
            {
                txtLink.Text = Function.GetNullString(Dt_Menu.Rows[0]["PageId"]);

            }
            txtkeyword.Text = Function.GetNullString(Dt_Menu.Rows[0]["Keyword"]);
            txtDescriptionMeta.Text = Function.GetNullString(Dt_Menu.Rows[0]["MetaDescription"]);
            ddlMenuType.SelectedValue = (Dt_Menu.Rows[0]["MenuType"].ToString() != string.Empty ? Dt_Menu.Rows[0]["MenuType"].ToString() : "0");
            GetSizeImage();

        }
    }



    private static string GetSubDomain(Uri url)
    {

        if (url.HostNameType == UriHostNameType.Dns)
        {

            string host = url.Host;

            if (host.Split('.').Length > 2)
            {

                int lastIndex = host.LastIndexOf(".");

                int index = host.LastIndexOf(".", lastIndex - 1);

                return host.Substring(0, index);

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
                    string directory = Server.MapPath(@"~\Upload\Menu\Small\\");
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

                string Sumery = null;
                if (rdKind.SelectedValue == "1")
                {

                    Sumery = getText(txtDescription.Html);
                    if (Sumery.Length > 50)
                        Sumery = Sumery.Substring(0, 50) + ".....";
                }

                string Url = null;
                if (rdKind.SelectedValue == "2")
                {
                    Sumery = " لینک به صفحه ی  داخلی " + drpPage.SelectedItem.Text;
                    Url = "http://" + Request.Url.Host + (drpPage.SelectedValue.Contains(".aspx") ? ("/" + drpPage.SelectedValue) : GetRouteUrl(drpPage.SelectedValue, null));

                }
                if (rdKind.SelectedValue == "3")
                {
                    Sumery = "  لینک به صفحه ی  " + txtLink.Text;
                    Url = txtLink.Text.TrimStart().TrimEnd().ToLower().StartsWith("http") ? txtLink.Text : (txtLink.Text.StartsWith("/") ? txtLink.Text : "http://" + txtLink.Text.ToString());
                }

                if (rdKind.SelectedValue == "4")
                {
                    Sumery = "  لیست گروه محصولات  " + txtLink.Text;
                    Url = "http://" + Request.Url.Host + "ListCategory.aspx";
                }

                if (rdKind.SelectedValue == "5")
                {
                    Sumery = " عنوان خبر " + txtLink.Text;
                    Url = "http://" + Request.Url.Host + "ListNews";
                }

                if (rdKind.SelectedValue == "6")
                {
                    Sumery = " عنوان پست مطالب " + txtLink.Text;
                    Url = "http://" + Request.Url.Host + "Post";
                }

                if (rdKind.SelectedValue == "7")
                {
                    Sumery = txtLink.Text;
                  //  Sumery = " عنوان بدون لینک " + txtLink.Text;
                    Url ="http://" + Request.Url.Host + "Post";
                }

                DataRow Dr_Save = Portal.Menu.InsertRow(Convert.ToInt32(Request.QueryString["IdParent"]), txtTitle.Text, txtDescription.Html.Replace("&#39;", "'"), 
                    Convert.ToInt16(rdPosition.SelectedValue), Convert.ToBoolean(chbShow.Checked), Function.GetNullString(Name), Url, 
                    txtkeyword.Text != "" ? txtkeyword.Text.Replace('،', ',') : null, txtDescriptionMeta.Text, Convert.ToInt32(Session["Admin"]), 
                    Convert.ToInt16(rdKind.SelectedValue), ChbTab.Checked, chbShowIndex.Checked, chbAccess.Checked, 
                    Function.GetIntegerValue(Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]), Sumery, chOpenIframe.Checked,
                    Convert.ToInt32(ddlMenuType.SelectedItem.Value),chShowSubMenu.Checked);

                if (Dr_Save != null)
                {


                    if (Convert.ToBoolean(Dr_Save[0]))
                    {

                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);

                    }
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

    public string getText(string html)
    {
 
            Regex r = new Regex("<(.|\n)*?>", RegexOptions.IgnoreCase);
        return r.Replace(html, "");


    }

    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Admin\Upload\Menu\\Small\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Admin\Upload\Menu\\Small\" + hfImagename.Value));
        }
    
        hfImagename.Value = "";
        Portal.Menu.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        MenuImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDeleteImage.Visible = false;
    }


    public void Clear()
    {
        txtDescription.Html = "";
        txtLink.Text = "";
        txtkeyword.Text = "";
        txtDescriptionMeta.Text = "";
    }

    public void ShowKind(string Id)
    {
        Clear();
        if (Convert.ToInt32(Id) == 2)
        {
            pnlLink.Style.Add("display", "none");
            plcNew.Style.Add("display", "none");
            plcPage.Style.Add("display", "inline");
            Shop.Style.Add("display", "Inline");
            MenuOpeningProp.Style.Add("display", "Inline");
        }
        if (Convert.ToInt32(Id) == 1)
        {
            pnlLink.Style.Add("display", "none");
            plcNew.Style.Add("display", "inline");
            plcPage.Style.Add("display", "none");
            Shop.Style.Add("display", "Inline");
            MenuOpeningProp.Style.Add("display", "Inline");
        }
        if (Convert.ToInt32(Id) == 3)
        {
            pnlLink.Style.Add("display", "inline");
            plcNew.Style.Add("display", "none");
            plcPage.Style.Add("display", "none");
            Shop.Style.Add("display", "Inline");
            MenuOpeningProp.Style.Add("display", "Inline");

            txtTitle.Text = "";
            txtTitle.Enabled = true;
        }
        if (Convert.ToInt32(Id) == 4)
        {
            txtTitle.Text = "لیست گروه محصولات";
            txtTitle.Enabled = false;

            Shop.Style.Add("display", "none");
            MenuOpeningProp.Style.Add("display", "Inline");
        }
        if (Convert.ToInt32(Id) == 5)
        {
            txtTitle.Text = "لیست عنوان خبر";
            txtTitle.Enabled = false;

            Shop.Style.Add("display", "none");
            MenuOpeningProp.Style.Add("display", "Inline");
        }
        if (Convert.ToInt32(Id) == 6)
        {
            txtTitle.Text = "لیست عنوان پست مطالب";
            txtTitle.Enabled = false;

            Shop.Style.Add("display", "none");
            MenuOpeningProp.Style.Add("display", "Inline");
        }
        if (Convert.ToInt32(Id) == 7)
        {
            txtTitle.Text = "";
            txtTitle.Enabled = true;

            Shop.Style.Add("display", "none");
            MenuOpeningProp.Style.Add("display", "none");
        }
    }

    protected void rdKind_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowKind(rdKind.SelectedValue);
    }

    public void GetSizeImage()
    {
        DataTable dt = Portal.Setting.SelectRow(18, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {
            //lblSizeImageW.Text = dt.Rows[0]["ImageLargeW"].ToString();
            //lblSizeImageH.Text = dt.Rows[0]["ImageLargeH"].ToString();
            lblSizeImageSmall.Text = dt.Rows[0]["ImageSmallW"].ToString() + "*" + dt.Rows[0]["ImageSmallH"].ToString();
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
}
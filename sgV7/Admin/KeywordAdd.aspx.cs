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
using System.Xml.Linq;
using System.Xml;

public partial class Admin_KeywordAdd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
            //StringBuilder sb = new StringBuilder();
            //sb.Append("<script language='javascript'>window.parent.location='Login.aspx'</script>");
            //if (!Page.ClientScript.IsClientScriptBlockRegistered(Page.GetType(), "redirect"))
            //    ClientScript.RegisterClientScriptBlock(Page.GetType(), "redirect", sb.ToString());
            //return;
        }
 
        if (!IsPostBack)
        {


            txtDescription.SettingsHtmlEditing.AllowFormElements = true;

            PageLoad();

            ShowKind(rdKind.SelectedValue);

            if (Request.QueryString["Id"] != "0")
            {
                BindData();

            }
    
      

        }


    }






    public void PageLoad()
    {
        DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "PageKeyword", true);
       chbPage.DataSource = dt;
       chbPage.DataTextField = "Name";
       chbPage.DataValueField = "Value";
       chbPage.DataBind();


       DataTable dtKind = Portal.TbPublic.SelectAll(null, null, null, null, "KewordPage", true);
        rdKind.DataSource = dtKind;
        rdKind.DataTextField = "Name";
        rdKind.DataValueField = "Value";
        rdKind.DataBind();
        rdKind.SelectedValue = "1";

    }


    public void BindData()
    {

        DataTable Dt_Keyword = Portal.Keyword.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));

        if (Dt_Keyword.Rows.Count > 0)
        {

            rdKind.SelectedValue = Dt_Keyword.Rows[0]["Type"].ToString();
            rdKind.Enabled = false;
            ShowKind(Dt_Keyword.Rows[0]["Type"].ToString());
            txtTitle.Text = Function.GetNullString(Dt_Keyword.Rows[0]["Title"]);
            txtkeyword.Text = Function.GetNullString(Dt_Keyword.Rows[0]["Keyword"]);
            hfTitle.Value = Function.GetNullString(Dt_Keyword.Rows[0]["Title"]);
            txtDescription.Html = Function.GetNullString(Dt_Keyword.Rows[0]["Description"]);
            chbShow.Checked = Function.GetNotNullBooleanValue(Dt_Keyword.Rows[0]["IsShow"]);
            if (Dt_Keyword.Rows[0]["Type"].ToString() == "3")
            {
                txtLink.Text = Function.GetNullString(Dt_Keyword.Rows[0]["PageId"]);
            }
            txtDescriptionMeta.Text = Function.GetNullString(Dt_Keyword.Rows[0]["MetaDescription"]);
            // GetSizeImage();
            if (Dt_Keyword.Rows[0]["PageShow"].ToString() != "")
            {

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Dt_Keyword.Rows[0]["PageShow"].ToString());

                XmlNodeList itemNodes = doc.SelectNodes("//root/it");
                foreach (XmlNode itemNode in itemNodes)
                {
                    XmlNode IdeNode = itemNode.SelectSingleNode("id");

                    for (int i = 0; i < chbPage.Items.Count; i++)
                    {
                        if (chbPage.Items[i].Value == IdeNode.FirstChild.Value)
                            chbPage.Items[i].Selected = true;
                    }


                }
            }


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
  

 
                string Url = null;
        
                if (rdKind.SelectedValue == "3")
                {

                    Url = txtLink.Text.TrimStart().TrimEnd().ToLower().StartsWith("http") ? txtLink.Text : (txtLink.Text.StartsWith("/") ? txtLink.Text : "http://" + txtLink.Text.ToString());
                }

                string Xml = "";

                if (Convert.ToInt32(rdKind.SelectedValue) == 2)
                {
                    foreach (ListItem li in chbPage.Items)
                    {
                        if (li.Selected)
                            Xml += "<it><id>" + li.Value + "</id></it>";
                    }
                    if (Xml != "")
                        Xml = "<root>" + Xml + "</root>";

                }

                DataRow Dr_Save = Portal.Keyword.InsertRow(Convert.ToInt32(Request.QueryString["IdParent"]), txtTitle.Text, txtDescription.Html, Convert.ToBoolean(chbShow.Checked), Url, txtkeyword.Text, txtDescriptionMeta.Text, Convert.ToInt32(Session["Admin"]), Convert.ToInt16(rdKind.SelectedValue), Function.GetIntegerValue(Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]), Xml, Function.GetIntegerValue(Request.QueryString["Idfk"]), Function.GetInteger16Value(Request.QueryString["Type"]));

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


    public void Clear()
    {
        txtDescription.Html = "";
        txtLink.Text = "";

        txtDescriptionMeta.Text = "";
    }

    public void ShowKind(string Id)
    {
        Clear();

        if (Convert.ToInt32(Id) == 3)
        {
            pnlLink.Style.Add("display", "inline");
            plcNew.Style.Add("display", "none");
            plcPage.Style.Add("display", "none");
            Shop.Style.Add("display", "Inline");
            plcKeyword.Visible = false;
            txtTitle.Text = "";
            txtTitle.Enabled = true;

        }



        if (Convert.ToInt32(Id) == 1)
        {
            txtTitle.Text = "";
            txtTitle.Enabled = true;
            plcKeyword.Visible = false;
            Shop.Style.Add("display", "none");
        }
        if (Convert.ToInt32(Id) == 2)
        {

            plcKeyword.Visible = true;
            pnlLink.Style.Add("display", "none");
            plcNew.Style.Add("display", "inline");
            plcPage.Style.Add("display", "inline");
            Shop.Style.Add("display", "Inline");
        }

    }


    protected void rdKind_SelectedIndexChanged(object sender, EventArgs e)
    {

        ShowKind(rdKind.SelectedValue);


    }






}
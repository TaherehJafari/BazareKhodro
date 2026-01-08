using System;
using System.Web.UI;
using System.Data;
using System.Text;
using System.Net;
using System.Threading;
using System.Collections;
using System.Net.Mail;
using System.Web;
using Portal;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Web.UI.WebControls;
using System.Xml;
using System.IO;
using System.Collections.Specialized;
using System.Linq;

public partial class Admin_SendEmailAdd : System.Web.UI.Page
{
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            return false;
        }
        else
            return true;
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 30))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 30);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            txtDescription.SettingsHtmlEditing.AllowFormElements = true;
            // BindData();
            BindCombo();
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
    public void BindCombo()
    {
        drpSms.DataSource = SettingsPost.SelectRow(2);
        drpSms.DataTextField = "UserName";
        drpSms.DataValueField = "Id";
        drpSms.DataBind();
        drpSms.Visible = false;

        DataTable dtTypeModule = Portal.TbPublic.SelectAll(null, null, new object[] { "Keyword", "EmailUserType" });
        if (dtTypeModule.Rows.Count > 0)
        {
            rdUser.DataSource = dtTypeModule;
            rdUser.DataTextField = "Name";
            rdUser.DataValueField = "Value";
            rdUser.DataBind();
            // rdUser.SelectedIndex = 0;
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        UpdateViewState();
        DataRow Dr_Save = Send.InsertRow(txtTitle.Text, txtDescription.Html, (rdSendType.SelectedValue == "1" ? true : false), true , drpSms.SelectedValue, DateTime.Now, Convert.ToInt32(Session["Admin"]), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                DataTable dt = SettingsPost.SelectRow(2);
                ViewState["Upload"] = 0;
                ArrayList ar = new ArrayList();
                ar.Add(dt.Rows[0]["UserName"]);
                ar.Add(dt.Rows[0]["Password"]);

                StringBuilder sp = new StringBuilder();
                sp.Append("<root>");
                ar.Add(sp);
                ar.Add(Dr_Save[2]);
                ar.Add(dt.Rows[0]["Adress"]);

                Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                string MySite = "http://" + url.Authority;

                ar.Add(MySite);

                // getDirectory(ar);
                // getCount();
                System.Threading.Thread objThread = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(DoAllTask));
                objThread.IsBackground = true;
                 objThread.Start(ar);

            }
        }
        ViewState.Remove("Count");
        ViewState.Remove("SelectedUser");
        HttpContext.Current.Response.Redirect("~/Admin/SendEmail.aspx");

    }

    private void SendEmail(object ob)
    {
        if (ViewState["SelectedUser"] != null)
        {
            try
            {
                XmlDocument xmldoc = new XmlDocument();

                if (ViewState["SelectedUser"] == "")
                    return;

                string[] arr = new string[] { };
                //List<string> numbers = new List<string>();
                //List<string> UserId = new List<string>();

                ArrayList input = (ArrayList)ob;
                StringBuilder _Sb = (StringBuilder)input[2];
                int sendId = (int)input[3];

                xmldoc.LoadXml(ViewState["SelectedUser"].ToString());

                XmlNodeList nodes = xmldoc.SelectNodes("root/Item");

                foreach (XmlNode node in nodes)
                {
                    XmlNode nodeEmail = node.SelectSingleNode("Email");
                    XmlNode nodeUser = node.SelectSingleNode("Id");

                    ViewState["Upload"] = Convert.ToInt32(ViewState["Upload"]) + 1;
                    //numbers.Add(nodeEmail.InnerText);
                    //UserId.Add(nodeUser.InnerText);

                    string SiteName = "";

                    if (txtDescription.Html.Contains("{1}"))
                    {
                        DataTable dtsetting = SiteSetting.SelectRow();
                        SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                    }
                   
                    string pass = "";
                    string usernam = "";
                    if ((txtDescription.Html.Contains("{2}") || txtDescription.Html.Contains("{3}")) && rdUser.SelectedValue == "1") //کاربران عضو سایت کاربری و رمز عبور دارند فقط 
                    {
                        DataTable dtShopUser = ShopUser.SelectRow(Convert.ToInt32(nodeUser.InnerText));
                        pass = dtShopUser.Rows[0]["Password"].ToString();
                        usernam = dtShopUser.Rows[0]["Email"].ToString();
                    }

                    string DESC = txtDescription.Html.Replace("{0}", input[5].ToString()).Replace("{3}", pass).Replace("{2}", usernam).Replace("{1}", SiteName);

                    bool statues = SendMail(txtTitle.Text, nodeEmail.InnerText, DESC, input[0].ToString(), input[1].ToString(), input[4].ToString());

                    _Sb.Append("<item><IdUser>" + nodeUser.InnerText + "</IdUser><SmsId></SmsId><S>" + Convert.ToInt32(statues) + "</S></item>");

                }

                _Sb.Append("</root>");

                Send.InsertUser(_Sb.ToString(), sendId, Convert.ToInt16(rdUser.SelectedValue));

            }
            catch (Exception ex)
            {
            }
        }
    }
    private bool SendMail(string MailSubject, string ToMailAddress, string Body, string MailAddressName, string MailPassword, string SMTP)
    {
        string Subj = MailSubject;
        SmtpClient smtp = new SmtpClient();
        MailMessage mal = new MailMessage();

        mal.To.Add(ToMailAddress);
        mal.Subject = MailSubject;
        mal.SubjectEncoding = Encoding.UTF8;
        mal.IsBodyHtml = true;
        mal.From = new MailAddress(MailAddressName, MailSubject);
        mal.BodyEncoding = Encoding.UTF8;
        mal.IsBodyHtml = true;

        mal.Body = Body;
        mal.Headers.Add("X-Subscribe-Email", MailAddressName);
        mal.Headers.Add("X-Abuse-Reports-To", MailAddressName);
        mal.Headers.Add("Errors-To", MailAddressName);
        mal.Headers.Add("List-Owner", MailAddressName);
        // mailMessage.Headers.Add("signed-by", "abbaskash@gmail.com");
        //mal.Headers.Add("List-Unsubscribe", "<mailto:" + MailAddressName + "?subject=unsubscribe>");
        mal.Headers.Add("List-Help", "<mailto:" + MailAddressName + "(only enquiries only)");

        mal.DeliveryNotificationOptions = DeliveryNotificationOptions.None;
        mal.Priority = MailPriority.High;

        smtp.UseDefaultCredentials = false;
        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

        NetworkCredential net = new NetworkCredential(MailAddressName, MailPassword);
        smtp.Credentials = net;
        smtp.Host = SMTP.ToString();//"Smtp.gmail.com";

        if (SMTP.ToLower().Contains("gmail.com") || SMTP.ToLower().Contains("yahoo.com"))
        {
            smtp.Port = 587;
            smtp.EnableSsl = true;
        }
        else
        {
            if (MailAddressName.ToString().ToLower().Contains("gmail.com"))
            {
                try
                {
                    smtp.EnableSsl = true;
                    smtp.Port = 587;
                }
                catch { }
            }
            else
            {
                try
                {
                    smtp.EnableSsl = false;
                    smtp.Port = 25;

                }
                catch { }
            }
        }

        try
        {
            smtp.Send(mal);
            return true;
        }
        catch (SmtpException ex)
        {
            return false;
        }
    }

    private void DoAllTask(object ob)
    {
        if (rdSendType.SelectedValue == "1")//اگر ارسال برای تمامی کاربران است
            CreateViewStateAllUser();
        else
            UpdateViewState();

        SendEmail(ob);

        //HttpContext.Current.Response.Redirect("SendEmail.aspx", true);
        ViewState["Upload"] = 100;
        Thread.CurrentThread.Abort();
    }
       

    protected void btnshow_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < grdSmsInfo.Rows.Count; i++)
        {
            CheckBox ch = (CheckBox)grdSmsInfo.Rows[i].FindControl("chbDelete");
            if (ch.Checked)
            {
                Literal lblMainContent = (Literal)grdSmsInfo.Rows[i].FindControl("hfMainContent");
                txtDescription.Html = txtDescription.Html + " " + lblMainContent.Text;
            }
        }
    }

    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }

    protected void rdUser_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdSendType.SelectedValue == "2")//انتخاب کاربر
        {
            ViewState["Count"] = "0";
            ViewState.Remove("SelectedUser");

            pnlUser.Visible = true;
            BindGridUser();
        }
        else
            pnlUser.Visible = false;
    }

    private void BindGridUser(bool Paging = true)
    {
        UpdateViewState();
        int totalPages = SmsInfo.GetUserCount(new object[] { "TypeUser", rdUser.SelectedValue, "Active", true  });

        int Start = ((grdUser.PageIndex == 0 ? 1 : grdUser.PageIndex) * grdUser.PageSize) - grdUser.PageSize;
        int End = ((grdUser.PageIndex == 0 ? 1 : grdUser.PageIndex) * grdUser.PageSize);
        int Pages = totalPages % grdUser.PageSize == 0 ? totalPages / grdUser.PageSize : totalPages / grdUser.PageSize + 1;
        custPagerUser.TotalPages = Pages;
        grdUser.DataSource = SmsInfo.SelectAllUser(Start + 1, End, new object[] { "TypeUser", rdUser.SelectedValue, "Active", true  });
        grdUser.DataBind();
        if (Paging)
        {
            Pager p = (Pager)PgUser.FindControl("custPagerUser");
            p.BindPaging(Pages);
        }

      //  UpdatePanel.Update();
    }
    protected void chPreDefineText_CheckedChanged(object sender, EventArgs e)
    {
        if (chPreDefineText.Checked)
        {
            BindGrid();
            btnshow.Visible = true;
            pnlTextGrid.Visible = true;
        }
        else
        {
            btnshow.Visible = false;
            pnlTextGrid.Visible = false;
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdSmsInfo.PageSize = e.CurrentPageSize;
        grdSmsInfo.PageIndex = e.CurrentPageNumber;
        BindGrid(false);
    }

    public void BindGrid(bool Paging = true)
    {
        int totalPages = SmsInfo.GetCount(new object[] { "IsEmail", true });

        int Start = ((grdSmsInfo.PageIndex == 0 ? 1 : grdSmsInfo.PageIndex) * grdSmsInfo.PageSize) - grdSmsInfo.PageSize;
        int End = ((grdSmsInfo.PageIndex == 0 ? 1 : grdSmsInfo.PageIndex) * grdSmsInfo.PageSize);
        int Pages = totalPages % grdSmsInfo.PageSize == 0 ? totalPages / grdSmsInfo.PageSize : totalPages / grdSmsInfo.PageSize + 1;
        custPager.TotalPages = Pages;
        grdSmsInfo.DataSource = SmsInfo.SelectAll(Start + 1, End, new object[] { "IsEmail", true });
        grdSmsInfo.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

      //  UpdatePanel.Update();
    }

    protected void grdSmsInfo_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdSmsInfo.PageIndex = e.NewPageIndex;
        BindGrid();
    }

    protected void grdSmsInfo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lb = (Label)e.Row.FindControl("lblMainContent");
            string text = StripHTML(lb.Text);
            if (text.Length > 10)
            {
                text = (StripHTML(lb.Text)).ToString().Substring(0, 10);
                lb.Text = text + " .... ";
            }
            else
                lb.Text = text;
        }
    }

    public static string StripHTML(string HTMLText)
    {
        Regex reg = new Regex("<[^>]+>", RegexOptions.IgnoreCase);
        return reg.Replace(HTMLText, "");
    }

    protected void grdUser_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        UpdateViewState();
        grdUser.PageIndex = e.NewPageIndex;
        BindGridUser();
    }
    protected void custPagerUser_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdUser.PageSize = e.CurrentPageSize;
        grdUser.PageIndex = e.CurrentPageNumber;
        BindGridUser(false);
    }
    protected void rdSendType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdSendType.SelectedValue == "2")//انتخاب کاربر
        {
            ViewState["Count"] = "0";
            ViewState.Remove("SelectedUser");

            pnlUser.Visible = true;
            BindGridUser();
        }
        else
        {
            ViewState["Count"] = "0";
            ViewState.Remove("SelectedUser");
            pnlUser.Visible = false;
        }
    }

    private void UpdateViewState()
    {
        StringBuilder st = new StringBuilder();
        XmlDocument xmldoc = new XmlDocument();
        for (int i = 0; i < grdUser.Rows.Count; i++)
        {
            CheckBox ch = (CheckBox)grdUser.Rows[i].FindControl("chbDelete");
            HiddenField hfEmail = (HiddenField)grdUser.Rows[i].FindControl("hfEmail");
            HiddenField hfId = (HiddenField)grdUser.Rows[i].FindControl("hfId");

            if (ch.Checked)
            {
                if (ViewState["SelectedUser"] == null)
                {
                    st.Append("<root>");
                    string strTemp = "";
                    // strTemp += "<Item><Id>" + grdUser.DataKeys[i].Values[0].ToString() + "</Id></Item>";
                    strTemp += "<Item><Email>" + hfEmail.Value + "</Email><Id>" + hfId.Value + "</Id></Item>";
                    st.Append(strTemp);
                    st.Append("</root>");
                    ViewState["SelectedUser"] = st;
                    ViewState["Count"] = Convert.ToInt32(ViewState["Count"]) + 1;

                }
                else
                {
                    xmldoc.LoadXml(ViewState["SelectedUser"].ToString());
                    //XmlNode node = xmldoc.SelectSingleNode("root/Item/Id[text()='" + grdUser.DataKeys[i].Values[0].ToString() + "']");
                    XmlNode node = xmldoc.SelectSingleNode("root/Item/Id[text()='" + hfId.Value + "']");

                    if (node == null)//اگر قبلا در لیست نبوده و باید اضافه شود
                    {

                        XmlNode newItemnode = xmldoc.CreateElement("Item");
                        XmlNode newnodeId = xmldoc.CreateElement("Id");
                        XmlNode newnodeEmail = xmldoc.CreateElement("Email");

                        newnodeEmail.InnerText = hfEmail.Value;
                        newItemnode.AppendChild(newnodeEmail);

                        newnodeId.InnerText = hfId.Value;
                        newItemnode.AppendChild(newnodeId);


                        xmldoc.DocumentElement.AppendChild(newItemnode);

                        ViewState["SelectedUser"] = xmldoc.InnerXml;
                        ViewState["Count"] = Convert.ToInt32(ViewState["Count"]) + 1;

                    }
                }
            }
            else if (!ch.Checked)
            {
                if (ViewState["SelectedUser"] != null && ViewState["SelectedUser"] != "")
                {
                    xmldoc.LoadXml(ViewState["SelectedUser"].ToString());

                    // XmlNode node = xmldoc.SelectSingleNode("root/Item/Id[text()='" + grdUser.DataKeys[i].Values[0].ToString() + "']");
                    XmlNode node = xmldoc.SelectSingleNode("root/Item/Id[text()='" + hfId.Value + "']");

                    if (node != null)
                    {
                        xmldoc.DocumentElement.RemoveChild(node.ParentNode);//اگر قبلا در لیست بوده و باید حذف شود
                        ViewState["SelectedUser"] = xmldoc.InnerXml;
                        ViewState["Count"] = Convert.ToInt32(ViewState["Count"]) - 1;
                    }
                }
            }
        }
    }

    private void CreateViewStateAllUser()
    {
        ViewState["Count"] = "0";
        ViewState.Remove("SelectedUser");
        DataTable dt = SmsInfo.SelectAllUser(null, null, new object[] { "TypeUser", rdUser.SelectedValue, "Active", true });
        StringBuilder st = new StringBuilder();
        XmlDocument xmldoc = new XmlDocument();
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (ViewState["Count"] == "0")
            {
                st.Append("<root>");
                string strTemp = "";
                // strTemp += "<Item><Id>" + grdUser.DataKeys[i].Values[0].ToString() + "</Id></Item>";
                strTemp += "<Item><Email>" + dt.Rows[i]["Email"] + "</Email><Id>" + dt.Rows[i]["Id"] + "</Id></Item>";
                st.Append(strTemp);
                st.Append("</root>");
                xmldoc.LoadXml(st.ToString());
                ViewState["Count"] = Convert.ToInt32(ViewState["Count"]) + 1;
            }
            else
            {
                XmlNode newItemnode = xmldoc.CreateElement("Item");
                XmlNode newnodeId = xmldoc.CreateElement("Id");
                XmlNode newnodeEmail = xmldoc.CreateElement("Email");

                newnodeEmail.InnerText = dt.Rows[i]["Email"].ToString();
                newItemnode.AppendChild(newnodeEmail);

                newnodeId.InnerText = dt.Rows[i]["Id"].ToString();
                newItemnode.AppendChild(newnodeId);

                xmldoc.DocumentElement.AppendChild(newItemnode);


                ViewState["Count"] = Convert.ToInt32(ViewState["Count"]) + 1;
            }
        }
        ViewState["SelectedUser"] = xmldoc.InnerXml;

    }

}
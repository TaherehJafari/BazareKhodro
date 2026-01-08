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
        ChecKUser();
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 34))
                    Response.Redirect("NoAccess.aspx");
            }
            // BindData();
            BindCombo();
        }              

    }

    public void BindCombo()
    {
        drpSms.DataSource = SettingsPost.SelectRow(1);
        drpSms.DataTextField = "Number";
        drpSms.DataValueField = "Id";
        drpSms.DataBind();
        drpSms.Visible = false;

        DataTable dtTypeModule = Portal.TbPublic.SelectAll(null, null, new object[] { "Keyword", "SmsUserType" });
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
        DataRow Dr_Save = Send.InsertRow(null, txtDescription.Text, (rdSendType.SelectedValue == "1" ? true : false), false, drpSms.SelectedValue, DateTime.Now, Convert.ToInt32(Session["Admin"]), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                DataTable dt = SettingsPost.SelectRow(1);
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

                System.Threading.Thread objThread = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(DoAllTask));
                objThread.IsBackground = true;
               objThread.Start(ar);

            }
        }
        ViewState.Remove("Count");
        ViewState.Remove("SelectedUser");
        HttpContext.Current.Response.Redirect("~/Admin/SendSms.aspx");

    }
           
    private void SendSms(object ob)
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
                    XmlNode nodeMob = node.SelectSingleNode("Mob");
                    XmlNode nodeUser = node.SelectSingleNode("Id");

                    ViewState["Upload"] = Convert.ToInt32(ViewState["Upload"]) + 1;
                    //numbers.Add(nodeMob.InnerText);
                    //UserId.Add(nodeUser.InnerText);

                    string SiteName = "";

                    if (txtDescription.Text.Contains("{1}"))
                    {
                        DataTable dtsetting = SiteSetting.SelectRow();
                        SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                    }
                    
                    DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });

                    string pass = "";
                    string usernam = "";
                    if ((txtDescription.Text.Contains("{2}") || txtDescription.Text.Contains("{3}")) && rdUser.SelectedValue == "1") //کاربران عضو سایت کاربری و رمز عبور دارند فقط 
                    {
                        DataTable dtShopUser = ShopUser.SelectRow(Convert.ToInt32(nodeUser.InnerText));
                        pass = dtShopUser.Rows[0]["Password"].ToString();
                        usernam = dtShopUser.Rows[0]["Email"].ToString();
                    }

                    string DESC = txtDescription.Text.Replace("{0}", input[5].ToString()).Replace("{3}", pass).Replace("{2}", usernam).Replace("{1}", SiteName);
                   
                    if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                    {
                        string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                        NameValueCollection _NameValueCollection = new NameValueCollection();

                        _NameValueCollection.Add(Array[0], input[0].ToString());
                        _NameValueCollection.Add(Array[1], input[1].ToString());
                        _NameValueCollection.Add(Array[2], drpSms.SelectedItem.Text);
                        _NameValueCollection.Add(Array[3], nodeMob.InnerText);
                        _NameValueCollection.Add(Array[4], DESC);

                        WebClient _CLIENT = new WebClient();
                        byte[] response = _CLIENT.UploadValues(input[4].ToString(), _NameValueCollection);
                        string result = System.Text.Encoding.UTF8.GetString(response);

                        _Sb.Append("<item><IdUser>" + nodeUser.InnerText + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item>");

                    }
                }
                
                _Sb.Append("</root>");

                Send.InsertUser(_Sb.ToString(), sendId,Convert.ToInt16(rdUser.SelectedValue));
                
            }
            catch (Exception ex)
            {
            }
        }
    }
      
    private void DoAllTask(object ob)
    {
        if (rdSendType.SelectedValue == "1")//اگر ارسال برای تمامی کاربران است
            CreateViewStateAllUser();
        else
            UpdateViewState();

        SendSms(ob);

        //   HttpContext.Current.Response.Redirect("SendEmail.aspx", true);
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
                HiddenField lblMainContent = (HiddenField)grdSmsInfo.Rows[i].FindControl("hfMainContent");
                txtDescription.Text = txtDescription.Text +" "+ lblMainContent.Value;               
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
        int totalPages = SmsInfo.GetUserCount(new object[] { "TypeUser", rdUser.SelectedValue, "Active" ,true});

        int Start = ((grdUser.PageIndex == 0 ? 1 : grdUser.PageIndex) * grdUser.PageSize) - grdUser.PageSize;
        int End = ((grdUser.PageIndex == 0 ? 1 : grdUser.PageIndex) * grdUser.PageSize);
        int Pages = totalPages % grdUser.PageSize == 0 ? totalPages / grdUser.PageSize : totalPages / grdUser.PageSize + 1;
        custPagerUser.TotalPages = Pages;
        grdUser.DataSource = SmsInfo.SelectAllUser(Start + 1, End, new object[] { "TypeUser", rdUser.SelectedValue, "Active", true });
        grdUser.DataBind();
        if (Paging)
        {
            Pager p = (Pager)PgUser.FindControl("custPagerUser");
            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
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
        int totalPages = SmsInfo.GetCount(new object[] { "IsEmail", false });

        int Start = ((grdSmsInfo.PageIndex == 0 ? 1 : grdSmsInfo.PageIndex) * grdSmsInfo.PageSize) - grdSmsInfo.PageSize;
        int End = ((grdSmsInfo.PageIndex == 0 ? 1 : grdSmsInfo.PageIndex) * grdSmsInfo.PageSize);
        int Pages = totalPages % grdSmsInfo.PageSize == 0 ? totalPages / grdSmsInfo.PageSize : totalPages / grdSmsInfo.PageSize + 1;
        custPager.TotalPages = Pages;
        grdSmsInfo.DataSource = SmsInfo.SelectAll(Start + 1, End, new object[] { "IsEmail", false });
        grdSmsInfo.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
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
            if (text.Length > 20)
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
            HiddenField hfMobile = (HiddenField)grdUser.Rows[i].FindControl("hfMobile");
            HiddenField hfId = (HiddenField)grdUser.Rows[i].FindControl("hfId");

            if (ch.Checked)
            {
                if (ViewState["SelectedUser"] == null)
                {
                    st.Append("<root>");
                    string strTemp = "";
                   // strTemp += "<Item><Id>" + grdUser.DataKeys[i].Values[0].ToString() + "</Id></Item>";
                    strTemp += "<Item><Mob>" + hfMobile.Value + "</Mob><Id>" + hfId.Value + "</Id></Item>";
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
                            XmlNode newnodeMob = xmldoc.CreateElement("Mob");
                           
                            newnodeMob.InnerText = hfMobile.Value;
                            newItemnode.AppendChild(newnodeMob);

                            newnodeId.InnerText = hfId.Value;
                            newItemnode.AppendChild(newnodeId);


                            xmldoc.DocumentElement.AppendChild(newItemnode);

                            ViewState["SelectedUser"] = xmldoc.InnerXml;
                            ViewState["Count"] = Convert.ToInt32(ViewState["Count"])+1;
                       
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
                strTemp += "<Item><Mob>" + dt.Rows[i]["Mobile"] + "</Mob><Id>" + dt.Rows[i]["Id"] + "</Id></Item>";
                st.Append(strTemp);
                st.Append("</root>");
                xmldoc.LoadXml(st.ToString());
                ViewState["Count"] = Convert.ToInt32(ViewState["Count"]) + 1;
            }
            else
            {
                XmlNode newItemnode = xmldoc.CreateElement("Item");
                XmlNode newnodeId = xmldoc.CreateElement("Id");
                XmlNode newnodeMob = xmldoc.CreateElement("Mob");
                
                newnodeMob.InnerText = dt.Rows[i]["Mobile"].ToString();
                newItemnode.AppendChild(newnodeMob);

                newnodeId.InnerText = dt.Rows[i]["Id"].ToString();
                newItemnode.AppendChild(newnodeId);
                               
                xmldoc.DocumentElement.AppendChild(newItemnode);


                ViewState["Count"] = Convert.ToInt32(ViewState["Count"]) + 1;
            }
        }
        ViewState["SelectedUser"] = xmldoc.InnerXml;

    }
    
}
         
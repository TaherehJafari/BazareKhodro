using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class Admin_Concert_AddSmsReport : System.Web.UI.Page
{
    public void ChecKUser()
    {

        if (Session["Admin"] == null)
            Response.Redirect("../Login.aspx", true);

    }
    protected void Page_Load(object sender, EventArgs e)
    {

        ChecKUser();
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 102))
                    Response.Redirect("../NoAccess.aspx");

            }

            BindDrp();
            if (Request.QueryString["Id"] != null)//ویرایش اطلاعات 
            {

                BindData();

            }
        }
       
       

    }
    public void BindData()
    {
        DataTable Dt_sms = SmsReport.SelectAll(null, null, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
        if (Dt_sms.Rows.Count > 0)
        {
            txtKeyword.Text = Function.GetNullString(Dt_sms.Rows[0]["Keyword"]);
            drpCategory.Value = Function.GetNullString(Dt_sms.Rows[0]["EventId"]);
          
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(Dt_sms.Rows[0]["MobieItemXml"].ToString());
            XmlNodeList itemNodes = doc.SelectNodes("//root/item");
            txtListMobile.Text = "";
            foreach (XmlNode itemNode in itemNodes)
            {
                XmlNode MobileNode = itemNode.SelectSingleNode("Mobile");
                txtListMobile.Text += MobileNode.FirstChild.Value.ToString();


            }

            doc.LoadXml(Dt_sms.Rows[0]["ReportItemXml"].ToString());
            XmlNodeList itemNodesReport = doc.SelectNodes("//root/item");
            foreach (XmlNode itemNode in itemNodesReport)
            {
                XmlNode ReportNode = itemNode.SelectSingleNode("Report");
                foreach (ListItem item in chReport.Items)
                {
                    if (item.Value == ReportNode.FirstChild.Value.ToString())
                        item.Selected = true;

                }

            }
            if (drpCategory.SelectedItem != null)
                BindDrpSans(Int32.Parse(drpCategory.SelectedItem.Value.ToString()));

            drpSans.Value =Dt_sms.Rows[0]["EventDayId"].ToString().Length>0? Dt_sms.Rows[0]["EventDayId"].ToString() :"-1";
          
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string XmlMobileList = "<root>";
        string XmlReportList = "<root>";
        foreach (ListItem item in chReport.Items)
        {
            if (item.Selected)
                XmlReportList += "<item><Report>" + item.Value + "</Report></item>";

        }
        XmlReportList += "</root>";
        string[] mlist = txtListMobile.Text.Split('\n');
        foreach (string m in txtListMobile.Text.Split('\n'))
        {
            if (m != "" && m!=null)
            XmlMobileList += "<item><Mobile>" + m + "</Mobile></item>";

        }
        XmlMobileList += "</root>";
        DataRow Dr_Save = SmsReport.InsertRow(txtKeyword.Text, Int32.Parse(drpCategory.Value.ToString()), Function.GetIntegerValue(drpSans.Value==null?null: Int32.Parse(drpSans.Value.ToString()) == -1 ? null : drpSans.Value), new object[] { "ReportItemXml", XmlReportList, "MobieItemXml", XmlMobileList, "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت رکورد با موفقیت انجام شد"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);

        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }

    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpCategory.Value != null)
            BindDrpSans(Int32.Parse(drpCategory.Value.ToString()));

    }
    private void BindDrp()
    {
        DataTable Dt_Category = Event.SelectAll_custom (null, null);
        drpCategory.DataSource = Dt_Category;
        drpCategory.TextField = "EventName";
        drpCategory.ValueField = "EventId";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        //drpCategory.Items.Insert(1, new ListEditItem("همه گروه ها", -1));


    }
    private void BindDrpSans(Int32? EventId=null)
    {
        DataTable Dt_sans = EventDay.SelectAllCustom(new object[] { "EventId", Function.GetIntegerValue(EventId) });
        drpSans.DataSource = Dt_sans;
        drpSans.TextField = "EventDayName";
        drpSans.ValueField = "EventDayId";
        drpSans.DataBind();
        drpSans.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        drpSans.Items.Insert(1, new ListEditItem("همه سانس ها", -1));

    }

}
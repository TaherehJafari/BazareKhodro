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

public partial class Admin_Concert_SmsReport : System.Web.UI.Page
{
    private static int pageindex = 0;
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
      
            Response.Redirect("~/Admin/Login.aspx");
      
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile ="../"+ Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
      

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 102))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 102);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }



            Bindgrid(true);
            BindDrp();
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
    protected void btnAdd_Click(object sender, ImageClickEventArgs e)
    {

    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdSmsReport.PageSize = e.CurrentPageSize;
        grdSmsReport.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);

    }
    public void Bindgrid(bool Paging = true)
    {

        int totalPages = SmsReport.GetCount(new object[] { "Keyword", Function.GetNullString(txtKeyword.Text), "EventId", Function.GetIntegerValue(drpCategory.Value), "EventDayId", Function.GetIntegerValue(drpSans.Value) });
        int Start = ((grdSmsReport.PageIndex == 0 ? 1 : grdSmsReport.PageIndex) * grdSmsReport.PageSize) - grdSmsReport.PageSize;
        int End = ((grdSmsReport.PageIndex == 0 ? 1 : grdSmsReport.PageIndex) * grdSmsReport.PageSize);
        int Pages = totalPages % grdSmsReport.PageSize == 0 ? totalPages / grdSmsReport.PageSize : totalPages / grdSmsReport.PageSize + 1;
        custPager.TotalPages = Pages;
        grdSmsReport.DataSource = SmsReport.SelectAll(Start, End, new object[] { "Keyword", Function.GetNullString(txtKeyword.Text), "EventId", Function.GetIntegerValue(drpCategory.Value), "EventDayId", Function.GetIntegerValue(drpSans.Value) });
        grdSmsReport.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }

        UpdatePanel.Update();
    }
    protected string GetRequestReport(string item)
    {
        string report="";
        XmlDocument doc = new XmlDocument();
        doc.LoadXml(item);
        XmlNodeList itemNodes = doc.SelectNodes("//root/item");
        foreach (XmlNode itemNode in itemNodes)
        {
            XmlNode ReportItem = itemNode.SelectSingleNode("Report");
           switch(ReportItem.FirstChild.Value.ToString())
            {
               case "1":
                     report+="جمع فروش کاربران,";
                     break;
               case "2":
                    report += "جمع فروش مدیران,";
                    break;
              case "3":
                    report += "تعداد صندلی فروخته شده,";
                    break;
              case "4":
                     report += "تعداد صندلی آزاد,";
                     break;
              case "5":
                    report += "جمع کل فروش,";
                    break;
            } 
          


        }
     return report.Substring(0,report.Length-1);
       
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtKeyword.Text = "";
        drpCategory.Value = drpSans.Value = null;
        Bindgrid(true);
    }
    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpCategory.Value != null)
            BindDrpSans(Int32.Parse(drpCategory.Value.ToString()));
        pnlSearch.Style.Add("display", "visible");
    }
    private void BindDrp()
    {
        DataTable Dt_Category = Event.SelectAll_custom(null, null);
        drpCategory.DataSource = Dt_Category;
        drpCategory.TextField = "EventName";
        drpCategory.ValueField = "EventId";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        drpCategory.Items.Insert(1, new ListEditItem("همه گروه ها", -1));

    }
    private void BindDrpSans(Int32 EventId)
    {
        DataTable Dt_sans = EventDay.SelectAllCustom(new object[] { "EventId", Function.GetIntegerValue(EventId) });
        drpSans.DataSource = Dt_sans;
        drpSans.TextField = "EventDayName";
        drpSans.ValueField = "EventDayId";
        drpSans.DataBind();
        drpSans.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        drpSans.Items.Insert(1, new ListEditItem("همه گروه ها", -1));

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid(true);
    }

    protected void grdSmsReport_RowCommand(object sender, GridViewCommandEventArgs e)
    {
       if (e.CommandName == "EditRow")
        {
              string Id = e.CommandArgument.ToString();
              ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", Id, "AddSmsReport.aspx"), true);
       
        }
       else if (e.CommandName == "DeleteRow")
       {
           GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
           string Message = "";
           DataRow Dr_Delete = SmsReport.DeleteRow(Convert.ToInt32(grdSmsReport.DataKeys[row.RowIndex].Values[0]));
           if (Dr_Delete != null)
           {
               Message = Dr_Delete[1].ToString();
               Bindgrid();
           }
           else
               Message = "خطا : حذف انجام نشد";
           ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);

       }
            
           
    }
}
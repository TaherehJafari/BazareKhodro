using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_SalesMarketingManage : System.Web.UI.Page
{
    private static int pageindex = 0;

    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../"+Session["Theme"].ToString();
    }
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
             Response.Redirect("~/Admin/Login.aspx");
          
       
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);

        if (!IsPostBack)
        {
           
           
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))

            {
                
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 134))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 134);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }
           
          
            Bindgrid();

           
        }

    }

   
    private void CreateTreeViewNodesRecursive(DataTable table, TreeViewNodeCollection nodesCollection, string parentID)
    {

        for (int i = 0; i < table.Rows.Count; i++)
        {

            if (table.Rows[i]["IdParent"].ToString() == parentID)
            {
                TreeViewNode node = new TreeViewNode(table.Rows[i]["Name"].ToString(), table.Rows[i]["HallId"].ToString());
                nodesCollection.Add(node);
                CreateTreeViewNodesRecursive(table, node.Nodes, node.Name);
            }
        }
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
       
        Bindgrid();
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
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEvent.PageSize = e.CurrentPageSize;
        grdEvent.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        totalPages = SalesMarketing.GetCount(new object[] {  });
        int Start = ((grdEvent.PageIndex == 0 ? 1 : grdEvent.PageIndex) * grdEvent.PageSize) - grdEvent.PageSize;
        int End =  grdEvent.PageSize;
        int Pages = totalPages % grdEvent.PageSize == 0 ? totalPages / grdEvent.PageSize : totalPages / grdEvent.PageSize + 1;
        custPager.TotalPages = Pages;
        grdEvent.DataSource = SalesMarketing.SelectAll(Start, End, new object[] { });
        grdEvent.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }

       
        UpdatePanel.Update();
    }


  
    public string IngorText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }

    #region Opretion
    protected void grdEvent_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string Message = "";
        if (e.CommandName == "EditRow")
        {
          ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenSaleMarketAdd('{0}')", e.CommandArgument), true);
          
        }
        else if (e.CommandName == "ShowInList")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            int Id = Int32.Parse(info[0]);
            bool show = false, showInList = false;
            show = (bool.Parse(info[1]) ? true : false);
            showInList = !show;
            SalesMarketing.updateStatus(Id, showInList);
            Bindgrid();


        }

        else if (e.CommandName == "DeleteRow")
        {
               DataRow Dr_Delete = SalesMarketing.DeleteRow(Convert.ToInt32(e.CommandArgument.ToString()));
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
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdEvent_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEvent.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected string GetConcertTime(DateTime date)
    {                  
        string d = date.ToString("yyyy-MM-dd");
        string t= date.ToString("HH:mm:ss");

        //string ti = (t.Substring(0, 2) == "00") ? "24:" + t.Substring(3, 2) : t;
        string context = Function.ConvertToShamsi(DateTime.Parse(d)) + "   ساعت: " +( (t.Substring(0, 2) == "00") ? "24:" + t.Substring(3, 2) : t);

        return context;

    }
    
    [WebMethod]
    public static bool CheckHasChairType(int EventId,int type)
    {
        bool haschairType = false;
        haschairType = Event.checkForExistChairType(new object[] { "EventId", EventId, "Type", type });
        if (haschairType)
            return true;
        else
            return false;
           


    }
    [WebMethod]
    public static bool CheckHasEventDay(int EventId)
    {
        bool hasEventDay = false;
        hasEventDay = Event.checkForExistChairType(new object[] { "EventId", EventId });
        if (hasEventDay)
            return true;
        else
            return false;



    }
    
   
   
    protected string FindCssClass(object ShowInList)
    {
        string css = "";
        bool showInList = (bool)ShowInList;
        if (showInList)
        {
            css = "NoshowInList";
        }
        else
        {
            css = "showInList";
        }
        return css;
    }
    protected void grdEvent_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    LinkButton btnShowInList = (e.Row.FindControl("btnShowInList") as LinkButton);
        //    if (Check(75))
        //        grdEvent.Columns[5].Visible = true;
        //    else
        //        grdEvent.Columns[5].Visible = false;
        //    if(Check(10))
        //        grdEvent.Columns[1].Visible = true;
        //    else
        //        grdEvent.Columns[1].Visible = false;

        //    grdEvent.Columns[7].Visible = Check(86);
        //    // e.Row.Cells[7].Visible = Check(86);
        //    grdEvent.Columns[8].Visible = Check(87);
        //    grdEvent.Columns[9].Visible = Check(88);
        //    HyperLink imgbtndownload = (e.Row.FindControl("imgbtndownload") as HyperLink);
        //    DataTable dt= Portal.TbPublic.GetPrintWay("TicketPrintSetting",null,null,"", true);
        //    imgbtndownload.NavigateUrl = "~/" + dt.Rows[0]["Value1"].ToString() + "?EventId=" + grdEvent.DataKeys[e.Row.RowIndex].Values[0].ToString();


        //}
    }

    
   
}
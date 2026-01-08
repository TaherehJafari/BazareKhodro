using Portal;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using System.Reflection;
using System.IO;
using System.Text;
using DevExpress.Web;


public partial class Admin_Concert_EventReportFreeChair : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static DataTable dt = null;
    private static DataTable dtDetail = null;
    public void ChecKUser()
    {
        if (Session["Admin"] == null)

            Response.Redirect("~/Admin/Login.aspx", true);

    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        btnBack.PostBackUrl = "~/Admin/Concert/EventDayManage.aspx?EventId=" + Request.QueryString["EventId"];

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 179))
                    Response.Redirect("../NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 179);
                    ViewState.Add("Permission", dtpermisson);



                }

            }

            Bindgrid();
           

        }

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    
    public void Bindgrid(bool Paging = true)
    {

        int totalPages = 0;

        totalPages = ConcertTicket.GetCountFreeChairReport(new object[] { "EventDayId", Function.GetIntegerValue(Request.QueryString["edId"]) });
        int Start = ((grdReport.PageIndex == 0 ? 1 : grdReport.PageIndex) * grdReport.PageSize) - grdReport.PageSize;
        int End = grdReport.PageSize;

        int Pages = totalPages % grdReport.PageSize == 0 ? totalPages / grdReport.PageSize : totalPages / grdReport.PageSize + 1;
        custPager.TotalPages = Pages;
        dt = ConcertTicket.ReportFreeChair(Start, End, new object[] { "EventDayId", Function.GetIntegerValue(Request.QueryString["edId"]) });
        grdReport.DataSource = dt;
        grdReport.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }

        UpdatePanel.Update();
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }
   
    protected void imgbtnExport_Click(object sender, ImageClickEventArgs e)
    {

        ExportGridToExcel(grdReport);

    }
    protected void btndetailxls_Click(object sender, ImageClickEventArgs e)
    {

        ExportToExcelDetail(dtDetail);
        
    }
    protected void grdReport_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdReport.PageIndex = e.NewPageIndex;
        Bindgrid();
        UpdatePanel.Update();
    }
   

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdReport.PageSize = e.CurrentPageSize;
        grdReport.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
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



    public void ExportToExcel(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataView view = new DataView(dt);
            DataTable dtQueryTable = view.ToTable(false, new string[] { "RowNumber", "Name", "Date", "CountTrans", "Price" });


            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = dtQueryTable;
            dgGrid.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            dgGrid.GridLines = GridLines.Both;
            dgGrid.HeaderStyle.Font.Bold = true;
            dgGrid.RenderControl(htmltextwrtter);
            Response.Write("<style> TABLE { Direction:rtl;border:dotted 1px #999; } " +
                   "TD { border:dotted 1px #D5D5D5; text-align:center } </style>");

            Response.Write(strwritter.ToString());
            Response.End();

        }
    }

    public void ExportToExcelDetail(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataView view = new DataView(dt);
            DataTable dtQueryTable = view.ToTable(false, new string[] {"TicketId", "EventName", "CustomerName","Mobile","CountTicket","PriceAll","DiscountAmount","Price","tax","PriceWithDiscountAndTax", "TrackingBank", "ShamsiDateBuy", "time" });
            dtQueryTable.Columns["TicketId"].ColumnName = "فاکتور ";
            dtQueryTable.Columns["EventName"].ColumnName = "عنوان برنامه ";
            dtQueryTable.Columns["CustomerName"].ColumnName = "خریدار ";
            dtQueryTable.Columns["Mobile"].ColumnName = "شماره موبایل";
            dtQueryTable.Columns["CountTicket"].ColumnName = "تعداد بلیت ";
            dtQueryTable.Columns["PriceAll"].ColumnName = "قیمت کل";
            dtQueryTable.Columns["DiscountAmount"].ColumnName = "تخفیف ";
            dtQueryTable.Columns["Price"].ColumnName = "قیمت کل با احتساب تخفیف";
            dtQueryTable.Columns["tax"].ColumnName = "مالیات ";
            dtQueryTable.Columns["PriceWithDiscountAndTax"].ColumnName = "قیمت کل با احتساب تخفیف و مالیات";
            dtQueryTable.Columns["TrackingBank"].ColumnName = "شماره تراکنش بانک";
            dtQueryTable.Columns["ShamsiDateBuy"].ColumnName = "تاریخ خرید";
            dtQueryTable.Columns["time"].ColumnName = "ساعت خرید";

            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = dtQueryTable;
            dgGrid.DataBind();
            DataTable dtSiteSetting = Portal.SiteSetting.SelectRow();
            string siteName = dtSiteSetting.Rows[0]["SiteName"].ToString();
            dgGrid.Caption = " گزارش خرید کاربران از " + siteName;
            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            dgGrid.GridLines = GridLines.Both;
            dgGrid.HeaderStyle.Font.Bold = true;
            dgGrid.RenderControl(htmltextwrtter);
            Response.Write("<style> TABLE { Direction:rtl;border:dotted 1px #999; } " +
                   "TD { border:dotted 1px #D5D5D5; text-align:center } </style>");

            Response.Write(strwritter.ToString());
            Response.End();

        }
    }

    private void ExportGridToExcel(GridView grvReport)
    {


        string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
        StringWriter strwritter = new StringWriter();
        HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
        Response.ContentType = "application/vnd.ms-excel";
        Response.ContentEncoding = System.Text.Encoding.Unicode;
        Response.BinaryWrite(System.Text.Encoding.Unicode.GetPreamble());
        Response.AppendHeader("Content-Disposition", "attachment; filename=" + FileName);
        grvReport.RenderControl(htmltextwrtter);


        Response.Write(strwritter.ToString());
        Response.End();

    }






}
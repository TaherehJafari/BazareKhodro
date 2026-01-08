using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_HallReportFactorForEachCustomer : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static DataTable dt = null;
    private static bool SelectedEvent = false;
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
      
            Response.Redirect("~/Admin/Login.aspx");
      
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
   
   

    protected void Page_Load(object sender, EventArgs e)
    {
       
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 168))
                    Response.Redirect("../NoAccess.aspx");

            }
            BindgridDetail();
            BindDrp();
            GridViewReportDetail.Caption = " لیست خریدران براساس سانس های انتخابی";

        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }
    public void BindgridDetail(bool Paging = true)
    {
        int totalPages = 0;
        totalPages = Hall.GetHallReportFactorByCustomer_Count(new object[] { "HallId", Function.GetIntegerValue(drpCategory.Value)});
              
        int Start = (GridViewReportDetail.PageIndex == 0 ? 0 : GridViewReportDetail.PageIndex - 1) * GridViewReportDetail.PageSize;//شروع شمارش 
        int End = GridViewReportDetail.PageSize;//انتهای شمارش
        int Pages = totalPages % GridViewReportDetail.PageSize == 0 ? totalPages / GridViewReportDetail.PageSize : totalPages / GridViewReportDetail.PageSize + 1;
        PagerDetail.TotalPages = Pages;
        dt = Hall.GetHallReportFactorByCustomer(Start, End, new object[] { "HallId", Function.GetIntegerValue(drpCategory.Value) });
        GridViewReportDetail.DataSource = dt;
        GridViewReportDetail.DataBind();
               
        if (Paging)
        {
            Pager p = (Pager)PgDetail.FindControl("PagerDetail"); p.BindPaging2(Pages, pageindex);
        }
        UpdatePanel.Update();
    }
    private void BindDrp()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()), 5,new object[] { "ReceiveCustomerInfoSeparately", true });//5 place
        drpCategory.DataSource = Dt_Category;
        drpCategory.TextField = "Name";
        drpCategory.ValueField = "HallId";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        


    }
    protected void imgbtnExport_Click(object sender, ImageClickEventArgs e)
    {
        if (((drpCategory.Value == null) || (Int32.Parse(drpCategory.Value.ToString()) == -1)) || ((SelectedEvent == false) && (Int32.Parse(drpCategory.Value.ToString()) != -1)))

       
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " برای گرفتن خروجی،برنامه مورد نظر را فیلتر کنید. "), true);
            drpCategory.Focus();
        }
        else
        {
            string[] arrayList = { "~/Themes/Admintheme/Styles/ReportCss.css", "Themes/Public/bootstrap/css/bootstrap.rtl.min.css" };

            dt.Columns["TicketId"].ColumnName = "شماره فاکتور ";
            dt.Columns["FullName"].ColumnName = "نام و نام خانوادگی ";
            dt.Columns["Mobile"].ColumnName = "موبایل";
            dt.Columns["NationalCode"].ColumnName = "کد ملی";
            dt.Columns["SansName"].ColumnName = "سانس ";
            dt.Columns["DateReserve"].ColumnName = "تاریخ رزرو";

            DataGrid dgGrid = new DataGrid();
            //dgGrid.Caption = dt.Rows[0]["EventName"].ToString();
            //dt.Columns.Remove("EventName");
            dgGrid.DataSource = dt;
            dgGrid.DataBind();
            Helper.ConvertToPdf(dgGrid, arrayList);
        }
    }
    protected void imgbtnReportXls_Click(object sender, ImageClickEventArgs e)
    {
        //ExportGridToExcel(GridViewReportDetail);
        
        if (((drpCategory.Value == null) || (Int32.Parse(drpCategory.Value.ToString()) == -1))||((SelectedEvent==false) && (Int32.Parse(drpCategory.Value.ToString()) != -1)))

        //if (((drpCategory.Value == null) || (Int32.Parse(drpCategory.Value.ToString()) == -1))||(SelectedEvent && Int32.Parse(drpCategory.Value.ToString())!=-1))
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " برای گرفتن خروجی،برنامه مورد نظر را فیلتر کنید. "), true);
            drpCategory.Focus();
        }
        else
        {
            //ExportToExcelAll(dt);
            ExportToExcel2(dt);
        }
    }
    public void ExportToExcel2(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataView view = new DataView(dt);
            //DataTable dtQueryTable = view.ToTable(false, new string[] { "CustomerName", "Mobile", "Nationalcode" });
            //dtQueryTable.Columns["CustomerName"].ColumnName = "خریدار ";
            //dtQueryTable.Columns["Mobile"].ColumnName = "شماره موبایل";
            //dtQueryTable.Columns["Nationalcode"].ColumnName = "کد ملی";


            DataTable dtQueryTable = view.ToTable(false, new string[] { "TicketId", "Name", "LastName", "Mobile", "NationalCode", /*"SansName", "DateReserve"*/ });
            dtQueryTable.Columns["TicketId"].ColumnName = "شماره فاکتور ";
            dtQueryTable.Columns["Name"].ColumnName = "نام";
            dtQueryTable.Columns["LastName"].ColumnName = "نام خانوادگی";
            dtQueryTable.Columns["Mobile"].ColumnName = "موبایل ";
            //dtQueryTable.Columns["NationalCode"].ColumnName = "کد ملی";
            //dtQueryTable.Columns["SansName"].ColumnName = "عنوان سانس";
            //dtQueryTable.Columns["DateReserve"].ColumnName = "تاریخ رزرو ";



            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = dtQueryTable;
            dgGrid.DataBind();
            DataTable dtSiteSetting = Portal.SiteSetting.SelectRow();
            string siteName = dtSiteSetting.Rows[0]["SiteName"].ToString();
            dgGrid.Caption = " گزارش خرید از " + drpCategory.Text;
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
        grvReport.GridLines = GridLines.Both;
        grvReport.HeaderStyle.Font.Bold = true;
        grvReport.RenderControl(htmltextwrtter);
        Response.Write("<style> TABLE { Direction:rtl;border:dotted 1px #999; } " +
               "TD { border:dotted 1px #D5D5D5; text-align:center } </style>");

        Response.Write(strwritter.ToString());
        Response.End();

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        SelectedEvent = true;
        BindgridDetail();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
       
        drpCategory.Value = null;
        BindgridDetail();
    }
    protected void btnBack_Click(object sender, ImageClickEventArgs e)
    {

    }
    protected void PagerDetail_PageChanged(object sender, CustomPageChangeArgs e)
    {
        GridViewReportDetail.PageSize = e.CurrentPageSize;
        GridViewReportDetail.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        BindgridDetail();
    }
   
    protected void GridViewReportDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridViewReportDetail.PageIndex = e.NewPageIndex;
        BindgridDetail();
    }
   

    

    public void ExportToExcel(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataView view = new DataView(dt);
            DataTable dtQueryTable = view.ToTable(false, new string[] { "FullName", "Mobile"});
            dtQueryTable.Columns["FullName"].ColumnName = "خریدار ";
            dtQueryTable.Columns["Mobile"].ColumnName = "شماره موبایل";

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
    public void ExportToExcelAll(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataView view = new DataView(dt);
            DataTable dtQueryTable = view.ToTable(false, new string[] { "TicketId",  "Name","LastName", "Mobile", "NationalCode", "SansName", "DateReserve"});
            dtQueryTable.Columns["TicketId"].ColumnName = "شماره فاکتور ";
            dtQueryTable.Columns["Name"].ColumnName = "نام";
            dtQueryTable.Columns["LastName"].ColumnName = "نام خانوادگی";
            dtQueryTable.Columns["Mobile"].ColumnName = "موبایل ";
            dtQueryTable.Columns["NationalCode"].ColumnName = "کد ملی";
            dtQueryTable.Columns["SansName"].ColumnName = "عنوان سانس";
            dtQueryTable.Columns["DateReserve"].ColumnName = "تاریخ رزرو ";
           
          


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

   
}
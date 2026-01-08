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


public partial class Admin_Concert_WalletTopUpReport : System.Web.UI.Page
{
    private static int pageindex = 0;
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

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 180))
                    Response.Redirect("../NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 180);
                    ViewState.Add("Permission", dtpermisson);



                }

            }

            Bindgrid();
         

        }

    }
    protected void btnFilter_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    
    public void Bindgrid(bool Paging = true)
    {

      //  int pageSize = 20; // تعداد ردیف در هر صفحه
        //int pageIndex = 1; // صفحه جاری، می‌تونی از QueryString یا کنترل Pager بگیری

        // تبدیل تاریخ‌ها به میلادی
        DateTime? startDate = null;
        DateTime? endDate = null;
        if (txtFromDate.Text.Length > 0)
            startDate = DateTime.Parse(Function.ConvertToMiladi(txtFromDate.Text).ToString()).Date;
        
        if (txtToDate.Text.Length > 0)
            endDate = DateTime.Parse(Function.ConvertToMiladi(txtToDate.Text).ToString()).Date;
        int Start = ((grvWalletTopUp.PageIndex == 0 ? 1 : grvWalletTopUp.PageIndex) * grvWalletTopUp.PageSize) - grvWalletTopUp.PageSize;
        int End = grvWalletTopUp.PageSize;

        // گرفتن داده از SP با پارامتر صفحه‌بندی
        DataSet ds = WalletOp.GetTopUpTransactions(new object[]
        {
        "FromDate", startDate,
        "ToDate", endDate,
        "Start", Start,
        "End", End
        });

        // چک کردن DataSet و اتصال به GridView
        if (ds != null && ds.Tables.Count > 0)
        {
            grvWalletTopUp.DataSource = ds.Tables[0]; // جدول صفحه جاری
            grvWalletTopUp.DataBind();
        }

        // صفحه‌بندی
        if (Paging && ds != null && ds.Tables.Count > 1)
        {
            int totalRows =Int32.Parse(ds.Tables[1].Rows[0]["TotalRows"].ToString()); // جدول دوم: تعداد کل ردیف‌ها
           
            int Pages = totalRows % grvWalletTopUp.PageSize == 0 ? totalRows / grvWalletTopUp.PageSize : totalRows / grvWalletTopUp.PageSize + 1;
            custPager.TotalPages = Pages;
            Pager p = (Pager)Pg.FindControl("custPager");
            if (p != null)
                p.BindPaging2(Pages, pageindex);
        }
        UpdatePanel.Update();

    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtFromDate.Text = txtToDate.Text = "";
        Bindgrid();
    }
    protected void imgbtnExport_Click(object sender, ImageClickEventArgs e)
    {



        ExportGridToExcel(grvWalletTopUp);



        // ExportToExcel(dt);
    }
    protected void btndetailxls_Click(object sender, ImageClickEventArgs e)
    {

        //ExportToExcelDetail(dtDetail);
        
    }
    protected void grvWalletTopUp_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grvWalletTopUp.PageIndex = e.NewPageIndex;
        Bindgrid();
        UpdatePanel.Update();
    }
   

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grvWalletTopUp.PageSize = e.CurrentPageSize;
        grvWalletTopUp.PageIndex = e.CurrentPageNumber;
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
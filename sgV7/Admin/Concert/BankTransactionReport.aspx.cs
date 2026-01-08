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


public partial class Admin_Concert_BankTransactionReport : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static int totalAdmin = 0;
    private static int totalUser = 0;
    private static int totalExistChair = 0;
    private static int totalChair = 0;
    private static DataSet dsreport = null;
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

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 114))
                    Response.Redirect("../NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 114);
                    ViewState.Add("Permission", dtpermisson);



                }

            }

            Bindgrid();
            BindDrp();

        }

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    private void BindDrp()
    {
        DataTable Dt_Category = null;
        Dt_Category = ConcertTicket.GetBankInfo();

        drpCategory.DataSource = Dt_Category;
        drpCategory.TextField = "Name";
        drpCategory.ValueField = "BankId";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListEditItem("انتخاب کنید", null));


    }
    public void Bindgrid(bool Paging = true)
    {

        int totalPages = 0;

        totalPages = ConcertTicket.GetCountTransactionBank(new object[] { "BankId", Function.GetIntegerValue(drpCategory.Value), "Date", Function.GetNullString(TransactionDate.Text) });
        int Start = ((grdBankTransaction.PageIndex == 0 ? 1 : grdBankTransaction.PageIndex) * grdBankTransaction.PageSize) - grdBankTransaction.PageSize;
        int End = grdBankTransaction.PageSize;

        int Pages = totalPages % grdBankTransaction.PageSize == 0 ? totalPages / grdBankTransaction.PageSize : totalPages / grdBankTransaction.PageSize + 1;
        custPager.TotalPages = Pages;
        dt = ConcertTicket.GetTransactionBank(Start, End, new object[] { "BankId", Function.GetIntegerValue(drpCategory.Value), "Date", Function.GetNullString(TransactionDate.Text) });
        grdBankTransaction.DataSource = dt;
        if (dt.Rows.Count > 0)
            grdBankTransaction.Columns[4].HeaderText = "مبلغ تراکنش (" + dt.Rows[0]["priceType"].ToString() + ")";
        grdBankTransaction.DataBind();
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
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        drpCategory.Value = null;
        TransactionDate.Text = "";
        Bindgrid();
    }
    protected void imgbtnExport_Click(object sender, ImageClickEventArgs e)
    {



        ExportGridToExcel(grdBankTransaction);



        // ExportToExcel(dt);
    }
    protected void btndetailxls_Click(object sender, ImageClickEventArgs e)
    {

        ExportToExcelDetail(dtDetail);
        
    }
    protected void grdBankTransaction_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdBankTransaction.PageIndex = e.NewPageIndex;
        Bindgrid();
        UpdatePanel.Update();
    }
    protected void grdDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        //DataSet ds = ConcertTicket.GetTransactionBank_Detail(new object[] { "BankId", hfbankId.Value, "Date", hfdate.Value });
        //dtDetail = ds.Tables[0];
        //grdDetail.DataSource = dtDetail;
        //grdDetail.DataBind();
        grdDetail.PageIndex = e.NewPageIndex;
        BinDetail(hfdate.Value, hfbankId.Value);
       
        //lblTotal.Text = Int64.Parse(ds.Tables[1].Rows[0][0].ToString()).ToString("N0") + "  " + ds.Tables[1].Rows[0][4].ToString();
        //lblDiscount.Text = Int64.Parse(ds.Tables[1].Rows[0][1].ToString()).ToString("N0") + "  " + ds.Tables[1].Rows[0][4].ToString();
        //lblTax.Text = Int64.Parse(ds.Tables[1].Rows[0][2].ToString()).ToString("N0") + "  " + ds.Tables[1].Rows[0][4].ToString();
        //lblTotalWithTaxAndDiscount.Text = Int64.Parse(ds.Tables[1].Rows[0][3].ToString()).ToString("N0") + "  " + ds.Tables[1].Rows[0][4].ToString();
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdBankTransaction.PageSize = e.CurrentPageSize;
        grdBankTransaction.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }

    protected void grdBankTransaction_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ShowDetail")
        {
            pnlDetail.Visible = true;
            string[] info = e.CommandArgument.ToString().Split('~');
            hfdate.Value = info[0];
            hfbankId.Value = info[1];
            BinDetail(info[0], info[1]);

        }
    }

    private void BinDetail(string date,string bankId)
    {
        DataSet ds = ConcertTicket.GetTransactionBank_Detail(new object[] { "BankId", bankId, "Date", date });
        dtDetail = ds.Tables[0];
        grdDetail.DataSource = dtDetail;
        grdDetail.DataBind();
        lblTotal.Text = Int64.Parse(ds.Tables[1].Rows[0][0].ToString()).ToString("N0") + "  " + ds.Tables[1].Rows[0][4].ToString();
        lblDiscount.Text = Int64.Parse(ds.Tables[1].Rows[0][1].ToString()).ToString("N0") + "  " + ds.Tables[1].Rows[0][4].ToString();
        lblTax.Text = Int64.Parse(ds.Tables[1].Rows[0][2].ToString()).ToString("N0") + "  " + ds.Tables[1].Rows[0][4].ToString();
        lblTotalWithTaxAndDiscount.Text = Int64.Parse(ds.Tables[1].Rows[0][3].ToString()).ToString("N0") + "  " + ds.Tables[1].Rows[0][4].ToString();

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
using DevExpress.Web;
using DevExpress.Web.ASPxTreeList;
using Portal;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Specialized;
using System.Net;
using System.Text;
using System.Web;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.IO;

public partial class Admin_Concert_PlaceReport : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static DataSet dsReport = null;

    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    public void ChecKUser()
    {
        if (Session["Admin"] == null)

            Response.Redirect("~/Admin/Login.aspx");

    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }
    protected void Page_Load(object sender, EventArgs e)
    {


        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 165))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 165);
                    ViewState.Add("Permission", dtpermisson);



                }
            }

            BindDrpHall();

            Bindgrid();

        }



    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {

        Bindgrid();
       
    }

    public bool CheckDate(string Date)
    {
        bool result = true;
        DateTime EndDate = DateTime.Parse(Date);
        if (EndDate.Date < DateTime.Now.Date)
            result = false;

        return result;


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
    private void BindDrpHall()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()),5);//5 place
        drpHallSport.DataSource = Dt_Category;
        drpHallSport.TextField = "Name";
        drpHallSport.ValueField = "HallId";
        drpHallSport.DataBind();
        drpHallSport.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

    }
    private void BindDrpHallSans(int HallId)
    {
        DataTable Dt_sans = Hall.HallSans_SelectByHallId(new object[] { "HallId", HallId });
        drpHallSans.DataSource = Dt_sans;
        drpHallSans.TextField = "SansName";
        drpHallSans.ValueField = "HallSansId";
        drpHallSans.DataBind();
        drpHallSans.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
       

    }

    protected void drpHallSport_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpHallSport.Value != null)
        {
            trHallSans.Visible = true;
            BindDrpHallSans(Int32.Parse(drpHallSport.Value.ToString()));
        }

    }
    protected void grdHallReportbyPayment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdHallReportbyPayment.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        totalPages = Hall.PlaceReport_Count(new object[] { "TicketId ", Function.GetIntegerValue(txtTicket.Text), "HallId", Function.GetIntegerValue(drpHallSport.Value), "HallSansId", Function.GetIntegerValue(drpHallSans.Value), "StartDate", Function.ConvertToMiladi(StartDate.Text), "EndDate", Function.ConvertToMiladi(EndDate.Text), "Mobile", txtMobile.Text, "NationCode",txtNationCode.Text,"HallType",5,"UserId",Session["Admin"].ToString() });
        int Start = ((grdHallReportbyPayment.PageIndex == 0 ? 1 : grdHallReportbyPayment.PageIndex) * grdHallReportbyPayment.PageSize) - grdHallReportbyPayment.PageSize;
        int End = grdHallReportbyPayment.PageSize;

        int Pages = totalPages % grdHallReportbyPayment.PageSize == 0 ? totalPages / grdHallReportbyPayment.PageSize : totalPages / grdHallReportbyPayment.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dt = Hall.PlaceReport(new object[] { "Start", Start, "End", End, "TicketId ", Function.GetIntegerValue(txtTicket.Text), "HallId", Function.GetIntegerValue(drpHallSport.Value), "HallSansId", Function.GetIntegerValue(drpHallSans.Value), "StartDate", Function.ConvertToMiladi(StartDate.Text), "EndDate", Function.ConvertToMiladi(EndDate.Text), "Mobile", txtMobile.Text, "NationCode", txtNationCode.Text,"HallType", 5, "UserId", Session["Admin"].ToString() });
        grdHallReportbyPayment.DataSource = dt;
        grdHallReportbyPayment.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }
        DataTable dtTotal = Hall.PlaceHall_GetTotalAmountAndPrice(new object[] { "TicketId ", Function.GetIntegerValue(txtTicket.Text), "HallId", Function.GetIntegerValue(drpHallSport.Value), "HallSansId", Function.GetIntegerValue(drpHallSans.Value), "StartDate", Function.ConvertToMiladi(StartDate.Text), "EndDate", Function.ConvertToMiladi(EndDate.Text), "Mobile", txtMobile.Text, "NationCode", txtNationCode.Text , "HallType", 5, "UserId", Session["Admin"].ToString() });
        if (dtTotal != null && dtTotal.Rows.Count > 0 && dtTotal.Rows[0]["Price"].ToString().Length>0)
        {
            lblPrice.Text = Int64.Parse(dtTotal.Rows[0]["Price"].ToString()).ToString("N0");
            lblTotla.Text = dtTotal.Rows[0]["CountTicket"].ToString();
        }
        else
        {
            lblPrice.Text = "0";
            lblTotla.Text = "0";
        }
        UpdatePanel.Update();

    }
    protected void grdHallReportbyPayment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hfFactorId = (e.Row.FindControl("hfFactorId") as HiddenField);
            HiddenField hfTrackingCode = (e.Row.FindControl("hfTrackingCode") as HiddenField);
            HiddenField hfPaymentWay = (e.Row.FindControl("hfPaymentWay") as HiddenField);

            Repeater RpPrint = (e.Row.FindControl("RpPrint") as Repeater);
            DataTable dt = null;
            if (hfPaymentWay.Value.ToString() != "1")
                dt = Portal.TbPublic.GetPrintWay("TicketPrintForPlace", Int32.Parse(Session["Admin"].ToString()), Int32.Parse(hfFactorId.Value), hfTrackingCode.Value, null);

            RpPrint.DataSource = dt;
            RpPrint.DataBind();

        }
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdHallReportbyPayment.PageSize = e.CurrentPageSize;
        grdHallReportbyPayment.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }
       protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
       

    }

       

    protected void imgbtnExport_Click(object sender, ImageClickEventArgs e)
    {

        ExportGridToExcel(grdHallReportbyPayment);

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

    protected void imgbtAllInfoExort_Click(object sender, EventArgs e)
    {
       
        
        DataTable dt = Hall.PlaceReport(new object[] { "HallId", Function.GetIntegerValue(drpHallSport.Value),  "Mobile", txtMobile.Text, "NationCode", txtNationCode.Text, "ReportType",2, "HallType", 5});
        ExportToExcel(dt);
        
    }
    public void ExportToExcel(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataView view = new DataView(dt);
            DataTable dtQueryTable = view.ToTable(false, new string[] { "CustomerName", "Mobile","Nationalcode" });
            dtQueryTable.Columns["CustomerName"].ColumnName = "خریدار ";
            dtQueryTable.Columns["Mobile"].ColumnName = "شماره موبایل";
            dtQueryTable.Columns["Nationalcode"].ColumnName = "کد ملی";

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
}
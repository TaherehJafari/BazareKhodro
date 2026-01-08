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

public partial class Admin_Concert_HallSportReportbyPaymentWay : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 163))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 163);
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
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()),1);//1 SportHall
        drpCategoryHall.DataSource = Dt_Category;
        drpCategoryHall.TextField = "Name";
        drpCategoryHall.ValueField = "HallId";
        drpCategoryHall.DataBind();
        drpCategoryHall.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

    }

    protected void grdHallReportbyPayment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdHallReportbyPayment.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        totalPages = Hall.HallSportReportForAllPayment_Count(new object[] { "TicketId ", Function.GetIntegerValue(txtTicket.Text), "HallId", Function.GetIntegerValue(drpCategoryHall.Value), "StartDate", Function.ConvertToMiladi(StartDate.Text), "EndDate", Function.ConvertToMiladi(EndDate.Text), "PaymentWayId",Function.GetIntegerValue(Int32.Parse(drpPaymentWay.SelectedValue)==-1?null: drpPaymentWay.SelectedValue), "AdminId", Int32.Parse(Session["Admin"].ToString()) });
        int Start = ((grdHallReportbyPayment.PageIndex == 0 ? 1 : grdHallReportbyPayment.PageIndex) * grdHallReportbyPayment.PageSize) - grdHallReportbyPayment.PageSize;
        int End = grdHallReportbyPayment.PageSize;

        int Pages = totalPages % grdHallReportbyPayment.PageSize == 0 ? totalPages / grdHallReportbyPayment.PageSize : totalPages / grdHallReportbyPayment.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dt = Hall.HallSportReportForAllPayment(new object[] { "Start", Start, "End", End, "TicketId ", Function.GetIntegerValue(txtTicket.Text), "HallId", Function.GetIntegerValue(drpCategoryHall.Value), "StartDate", Function.ConvertToMiladi(StartDate.Text), "EndDate", Function.ConvertToMiladi(EndDate.Text), "PaymentWayId", Function.GetIntegerValue(Int32.Parse(drpPaymentWay.SelectedValue) == -1 ? null : drpPaymentWay.SelectedValue), "AdminId", Int32.Parse(Session["Admin"].ToString()) });
        grdHallReportbyPayment.DataSource = dt;
        grdHallReportbyPayment.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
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
                dt = Portal.TbPublic.GetPrintWay("TicketPrintHallReserve", Int32.Parse(Session["Admin"].ToString()), Int32.Parse(hfFactorId.Value), hfTrackingCode.Value, null);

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

        
   
}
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

public partial class Admin_Concert_HallReportStatus : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static int pageindex2 = 0;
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
            if (rbType.SelectedValue == "0" || rbType.SelectedValue == "1")
            {
                PanelReportTicket.Visible = true;
                PanelReportActive.Visible = false;
            }
            else
            {
                PanelReportTicket.Visible = false;
                PanelReportActive.Visible = true;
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
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()), 1);//1 SportHall
        drpCategoryHall.DataSource = Dt_Category;
        drpCategoryHall.TextField = "Name";
        drpCategoryHall.ValueField = "HallId";
        drpCategoryHall.DataBind();
        drpCategoryHall.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

    }

    protected void grdHallReportStatus_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdHallReportStatus.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void grdHallReportStatusByTicket_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdHallReportStatusByTicket.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        int Start = 0;
        int End = 0;
        int Pages = 0;
        DataTable dt = null;

        if (rbType.SelectedValue == "2" || rbType.SelectedValue == "3")
        {
            totalPages = Hall.HallReportStatus_Count(new object[] { "ReportType", rbType.SelectedValue, "HallId", Function.GetIntegerValue(drpCategoryHall.Value), "StartDate",StartDate.Text, "EndDate",EndDate.Text });
            Start = ((grdHallReportStatus.PageIndex == 0 ? 1 : grdHallReportStatus.PageIndex) * grdHallReportStatus.PageSize) - grdHallReportStatus.PageSize;
            End = grdHallReportStatus.PageSize;

            Pages = totalPages % grdHallReportStatus.PageSize == 0 ? totalPages / grdHallReportStatus.PageSize : totalPages / grdHallReportStatus.PageSize + 1;
            custPager.TotalPages = Pages;
            dt = Hall.HallReportStatus(new object[] { "ReportType", rbType.SelectedValue, "Start", Start, "End", End, "HallId", Function.GetIntegerValue(drpCategoryHall.Value), "StartDate", StartDate.Text, "EndDate", EndDate.Text });
            grdHallReportStatus.DataSource = dt;
            grdHallReportStatus.DataBind();
            if (Paging)
            {

                Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
            }
        }
        else
        {
           totalPages = Hall.HallReportStatus_Count(new object[] { "ReportType", rbType.SelectedValue, "HallId", Function.GetIntegerValue(drpCategoryHall.Value), "StartDate", StartDate.Text, "EndDate", EndDate.Text });
           
            Start = ((grdHallReportStatusByTicket.PageIndex == 0 ? 1 : grdHallReportStatusByTicket.PageIndex) * grdHallReportStatusByTicket.PageSize) - grdHallReportStatusByTicket.PageSize;
            End = grdHallReportStatusByTicket.PageSize;

            Pages = totalPages % grdHallReportStatusByTicket.PageSize == 0 ? totalPages / grdHallReportStatusByTicket.PageSize : totalPages / grdHallReportStatusByTicket.PageSize + 1;
            pgReportByTicket.TotalPages = Pages;
            dt = Hall.HallReportStatus(new object[] { "ReportType", rbType.SelectedValue, "Start", Start, "End", End, "HallId", Function.GetIntegerValue(drpCategoryHall.Value), "StartDate", StartDate.Text, "EndDate", EndDate.Text });
            grdHallReportStatusByTicket.DataSource = dt;
            grdHallReportStatusByTicket.DataBind();
            if (Paging)
            {

                Pager p = (Pager)PgTicket.FindControl("pgReportByTicket"); p.BindPaging2(Pages, pageindex);
            }
        }

        UpdatePanel.Update();

    }

    protected void grdHallReportStatus_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //HiddenField hfFactorId = (e.Row.FindControl("hfFactorId") as HiddenField);
            //HiddenField hfTrackingCode = (e.Row.FindControl("hfTrackingCode") as HiddenField);
            //HiddenField hfPaymentWay = (e.Row.FindControl("hfPaymentWay") as HiddenField);

            //Repeater RpPrint = (e.Row.FindControl("RpPrint") as Repeater);
            //DataTable dt = null;
            //if (hfPaymentWay.Value.ToString() != "1")
            //    dt = Portal.TbPublic.GetPrintWay("TicketPrintHallReserve", Int32.Parse(Session["Admin"].ToString()), Int32.Parse(hfFactorId.Value), hfTrackingCode.Value, null);

            //RpPrint.DataSource = dt;
            //RpPrint.DataBind();

        }
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdHallReportStatus.PageSize = e.CurrentPageSize;
        grdHallReportStatus.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }
    protected void pgReportByTicket_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdHallReportStatusByTicket.PageSize = e.CurrentPageSize;
        grdHallReportStatusByTicket.PageIndex = e.CurrentPageNumber;
        pageindex2 = e.CurrentPageNumber;
        Bindgrid(true);
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (rbType.SelectedValue == "0" || rbType.SelectedValue == "1")
        {
            PanelReportTicket.Visible = true;
            PanelReportActive.Visible = false;
        }
        else
        {
            PanelReportTicket.Visible = false;
            PanelReportActive.Visible = true;
        }
        Bindgrid();

    }



    protected void imgbtnExport_Click(object sender, ImageClickEventArgs e)
    {

        ExportGridToExcel(grdHallReportStatus);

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
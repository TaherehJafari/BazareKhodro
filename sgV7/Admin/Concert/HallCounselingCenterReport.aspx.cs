using DevExpress.Web;
using DevExpress.Web.ASPxTreeList;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_HallCounselingCenterReport : System.Web.UI.Page
{
    public static int pageindex = 0;
    private static DataSet dsReport = null;
    private static int totalAdmin = 0;
    private static int totalUser = 0;
    private static int totalExistChair = 0;
    private static int totalChair = 0;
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 161))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 161);
                    ViewState.Add("Permission", dtpermisson);



                }
            }

            BindDrpHall();
            if (Request.QueryString["CenterId"] != null)
            {
                lblTitle.Text = " گزارش وضعیت سانس های "+Request.QueryString["Name"].Replace("'","");
                hfName.Value = Request.QueryString["Name"].Replace("'", "");
                for (int i = 0; i < drpCategoryHall.Items.Count; i++)
                {
                    if (drpCategoryHall.Items[i].Value.ToString() == Request.QueryString["CenterId"])
                        drpCategoryHall.Items[i].Selected = true;

                }
                Bindgrid();
                pnlinfo.Visible = true;
                pnlReportbyEvent.Visible = true;
                totalAdmin = totalUser = totalExistChair = totalChair = 0;
                hfHallId.Value = Request.QueryString["HallId"];
                hfHallSportId.Value = Request.QueryString["hsportId"];
                hfcenterId.Value= Request.QueryString["CenterId"];
                DataTable dtinfo = dsReport.Tables[2];
                if (dtinfo.Rows.Count > 0)
                {
                    string expression;
                    expression = "HallId=" + hfHallId.Value + "AND HallSportInfoId=" + hfHallSportId.Value;
                    DataRow[] foundRows;
                    foundRows = dtinfo.Select(expression);
                    GridViewReport.DataSource = foundRows.CopyToDataTable();
                    GridViewReport.DataBind();

                }
            }
        }
    }


    public void Bindgrid()
    {
        int totalPages = 0;
        int hallId = Int32.Parse(drpCategoryHall.Value.ToString());
        dsReport = Hall.HallCounselingCentersReport(Int32.Parse(drpCategoryHall.Value.ToString()));
        DataTable dtHall = dsReport.Tables[0];
        totalPages = dtHall.Rows.Count;



        int Start = ((grdHallReport.PageIndex == 0 ? 1 : grdHallReport.PageIndex) * grdHallReport.PageSize) - grdHallReport.PageSize;
        int End = grdHallReport.PageSize;
        int Pages = totalPages % grdHallReport.PageSize == 0 ? totalPages / grdHallReport.PageSize : totalPages / grdHallReport.PageSize + 1;
        custPager.TotalPages = Pages;
        if (dtHall.Rows.Count > 0)
            grdHallReport.DataSource = dtHall.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();
        else
            grdHallReport.DataSource = dtHall;
        grdHallReport.DataBind();
        Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);


        UpdatePanel.Update();

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
        hfcenterId.Value = drpCategoryHall.Value.ToString();
        pnlinfo.Visible = true;
        totalAdmin = totalUser = totalExistChair = totalChair = 0;
        pnlReportbyEvent.Visible = false;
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
        DataTable Dt_Category = Hall.SelectAll_HallCounselingCenter(Int32.Parse(Session["Admin"].ToString()),0);
        drpCategoryHall.DataSource = Dt_Category;
        drpCategoryHall.TextField = "Name";
        drpCategoryHall.ValueField = "HallId";
        drpCategoryHall.DataBind();
        drpCategoryHall.Items[0].Selected = true;


    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdHallReport.PageSize = e.CurrentPageSize;
        grdHallReport.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid();
    }
    protected void grdHallSport_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ShowReport")
        {
            pnlReportbyEvent.Visible = true;
            totalAdmin = totalUser = totalExistChair = totalChair = 0;
            string[] info = e.CommandArgument.ToString().Split('~');
            hfHallId.Value = info[0];
            hfHallSportId.Value = info[1];
            hfName.Value= info[2];
            lblTitle.Text = " گزارش وضعیت سانس های "+ info[2];
            DataTable dtinfo = dsReport.Tables[2];
            if (dtinfo.Rows.Count > 0)
            {
                string expression;
                expression = "HallId=" + info[0] + "AND HallSportInfoId=" + info[1];
                DataRow[] foundRows;
                foundRows = dtinfo.Select(expression);
                if (foundRows.Count() > 0)
                    GridViewReport.DataSource = foundRows.CopyToDataTable();
                else
                    GridViewReport.DataSource = null;
                GridViewReport.DataBind();

            }
        }


    }
    protected void grdHallReport_DataBound(object sender, EventArgs e)
    {
        for (int i = 0; i < grdHallReport.Rows.Count; i++)
        {
            Label lblHallId = (Label)(grdHallReport.Rows[i].FindControl("lblhId"));
            DataTable dtinfo = dsReport.Tables[1];
            if (dtinfo.Rows.Count > 0)
            {
                string expression;
                expression = "HallId=" + lblHallId.Text;
                DataRow[] foundRows;
                foundRows = dtinfo.Select(expression);
                GridView grvHallSport = (GridView)(grdHallReport.Rows[i].FindControl("grdHallSport"));
                grvHallSport.DataSource = foundRows.CopyToDataTable();
                grvHallSport.DataBind();

            }




        }
    }
    protected void grdHallReport_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdHallReport.PageIndex = e.NewPageIndex;
        Bindgrid();

    }
    protected void GridViewReport_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            totalAdmin += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CountTicketAdmin"));
            totalUser += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CountSellUser"));
            totalExistChair += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CountTicket")) - (Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CountSellUser")) + Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CountTicketAdmin")));
            totalChair += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CountTicket"));

        }
        else if (e.Row.RowType == DataControlRowType.Footer)
        {
            e.Row.Cells[1].Text = String.Format("{0:N0}", totalChair);
            e.Row.Cells[2].Text = String.Format("{0:N0}", totalAdmin);
            e.Row.Cells[3].Text = String.Format("{0:N0}", totalUser);
            e.Row.Cells[4].Text = String.Format("{0:N0}", totalExistChair);
        }
    }
    protected void GridViewReport_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdHallReport.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void GridViewReport_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ShowDetail")
        {

            string[] info = e.CommandArgument.ToString().Split('~');
            string caption = "گزارش رزرو " + hfInfoReport.Value + " - " + info[1];
            if (Check(82) && info[2]!="0")
                Response.Redirect("HallReportSans_Detail.aspx?hId=" + hfHallId.Value + "&hsportId=" + hfHallSportId.Value + "&hSansId=" + info[0]+"&CenterId="+hfcenterId.Value + "&type=0"+"&Name='" + hfName.Value.ToString()+"'");//user



        }
        else if (e.CommandName == "ShowDetailAdmin")
        {

            string[] info = e.CommandArgument.ToString().Split('~');
            string caption = "گزارش رزرو " + hfInfoReport.Value + " - " + info[1];
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (Check(83) && info[2]!="0")
                {
                    string AdminId = Helper.Encode(Session["Admin"].ToString());
                    Response.Redirect("HallReportSans_Detail.aspx?hId=" + hfHallId.Value + "&hsportId=" + hfHallSportId.Value + "&hSansId=" + info[0] + "&CenterId=" + hfcenterId.Value + "&type=1&AdminId=" + AdminId + "&Name='" + hfName.Value.ToString() + "'");//admin
                }
            }
            else if(info[2]!="0")
                Response.Redirect("HallReportSans_Detail.aspx?hId=" + hfHallId.Value + "&hsportId=" + hfHallSportId.Value + "&hSansId=" + info[0] + "&CenterId=" + hfcenterId.Value + "&type=1" + "&Name='" + hfName.Value.ToString() + "'");//admin


        }
    }
    protected void imgbtnReportXls_Click(object sender, ImageClickEventArgs e)
    {
        ExportGridToExcel(GridViewReport);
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
    protected void btnConvert_Click(object sender, EventArgs e)
    {
        string[] arrayList = { "Themes/Admintheme/Styles/ReportCss.css", "Themes/Public/bootstrap/css/bootstrap.rtl.min.css" };
        Helper.ConvertToPdf(pnlReportbyEventinside, arrayList);

    }
}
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

public partial class Admin_Concert_PlaceReportDetail : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static int totalAdmin = 0;
    private static int totalUser = 0;
    private static int totalExistChair = 0;
    private static int totalChair = 0;
    private static DataSet dsreport = null;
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 166))
                    Response.Redirect("../NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 166);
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
        Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()), 5);//5 place
        drpCategory.DataSource = Dt_Category;
        drpCategory.TextField = "Name";
        drpCategory.ValueField = "HallId";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListEditItem("انتخاب کنید", null));


    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            totalPages = Hall.SelectAllForAdmin_Count(new object[] { "HallId", Function.GetIntegerValue(drpCategory.Value), "HallType", "5", "UserId", Int32.Parse(Session["Admin"].ToString()) });
        else
            totalPages = Hall.SelectAllForAdmin_Count(new object[] { "HallId", Function.GetIntegerValue(drpCategory.Value), "HallType", "5" });
        int Start = ((grdPlace.PageIndex == 0 ? 1 : grdPlace.PageIndex) * grdPlace.PageSize) - grdPlace.PageSize;
        int End = grdPlace.PageSize;

        int Pages = totalPages % grdPlace.PageSize == 0 ? totalPages / grdPlace.PageSize : totalPages / grdPlace.PageSize + 1;
        custPager.TotalPages = Pages;
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            grdPlace.DataSource = Hall.SelectAllForAdmin(Start, End, new object[] { "HallId", Function.GetIntegerValue(drpCategory.Value), "UserId", Int32.Parse(Session["Admin"].ToString()), "HallType", "5" });
        else
            grdPlace.DataSource = Hall.SelectAllForAdmin(Start, End, new object[] { "HallId", Function.GetIntegerValue(drpCategory.Value), "HallType", "5" });
        grdPlace.DataBind();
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
        Bindgrid();
    }
    protected void grdPlace_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdPlace.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void grdPlace_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "selectEvent")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            hfHallId.Value = info[0];
            hfInfoReport.Value = info[1];
            pnlReportbyEvent.Visible = true;
            foreach (GridViewRow row in grdPlace.Rows)
            {
                Label lbl = (Label)row.FindControl("lblHallId");
                if (lbl.Text == info[0])
                {
                    row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                }
                else
                {
                    row.BackColor = ColorTranslator.FromHtml("#FFFFFF");

                }
            }

            BindgridReportEvent();
            DataTable dt = dsreport.Tables[1];
            var dateSans = dt.DefaultView.ToTable(true, "DateSans").AsEnumerable().Distinct(System.Data.DataRowComparer.Default).ToList().CopyToDataTable();


            var TimeSans = dt.DefaultView.ToTable(true, "SansTime", "HallSansId").AsEnumerable().Distinct(System.Data.DataRowComparer.Default).ToList().CopyToDataTable();


            drpSansDate.DataTextField = "DateSans";
            drpSansDate.DataValueField = "DateSans";
            drpSansDate.DataSource = dateSans;
            drpSansDate.DataBind();
            drpSansDate.Items.Insert(0, new ListItem("انتخاب کنید", "0"));

            drpSansTime.DataTextField = "SansTime";
            drpSansTime.DataValueField = "HallSansId";
            drpSansTime.DataSource = TimeSans;
            drpSansTime.DataBind();
            drpSansTime.Items.Insert(0, new ListItem("انتخاب کنید", "0"));


            DataTable dtSiteSetting = Portal.SiteSetting.SelectRow();
            string siteName = dtSiteSetting.Rows[0]["SiteName"].ToString();
            pnlReportbyEvent.Visible = true;



        }
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdPlace.PageSize = e.CurrentPageSize;
        grdPlace.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }
    protected void pagereport_PageChanged(object sender, CustomPageChangeArgs e)
    {
        GridViewReport.PageSize = e.CurrentPageSize;
        GridViewReport.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        BindgridReportEvent(true);
    }


    public void BindgridReportEvent(bool search = false, DataTable dtsearch = null)
    {


        if ((!search) || (drpCategory.Value == null || (drpCategory.Value == null && drpCategory.Value.ToString() == "0")))
        {
            int totalPages = 0;
            totalPages = Hall.GetReportForHallStatus_Count(Int32.Parse(hfHallId.Value));
            int Start = ((GridViewReport.PageIndex == 0 ? 1 : GridViewReport.PageIndex) * GridViewReport.PageSize) - GridViewReport.PageSize;
            int End = GridViewReport.PageSize;

            int Pages = totalPages % GridViewReport.PageSize == 0 ? totalPages / GridViewReport.PageSize : totalPages / GridViewReport.PageSize + 1;
            pagereport.TotalPages = Pages;
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))

                dsreport = Hall.GetReportForHallStatus(Start, End, Int32.Parse(hfHallId.Value), Int32.Parse(Session["Admin"].ToString()));
            else
                dsreport = Hall.GetReportForHallStatus(Start, End, Int32.Parse(hfHallId.Value));
            DataTable dt = dsreport.Tables[0];
            if (dt.Rows.Count > 0)
            {
              
                totalAdmin = 0;
                totalUser = 0;
                totalExistChair = 0;
                totalChair = 0;
                GridViewReport.DataSource = dt;
                Pager p = (Pager)plcReport.FindControl("pagereport"); p.BindPaging2(Pages, pageindex);
            }
            else
            {
                GridViewReport.DataSource = null;
                GridViewReport.DataBind();
                divOperation.Visible = false;
            }
        }
        else
        {
            totalAdmin = 0;
            totalUser = 0;
            totalExistChair = 0;
            totalChair = 0;
            GridViewReport.DataSource = dtsearch;

        }
        GridViewReport.DataBind();
        divOperation.Visible = true;
        ShowingGroupingDataInGridView(GridViewReport.Rows, 0, 2);
        GridViewReport.FooterRow.Cells[0].Text = "جمع کل";
        GridViewReport.FooterRow.Cells[0].HorizontalAlign = HorizontalAlign.Center;
        GridViewReport.FooterRow.Cells[0].ForeColor = System.Drawing.Color.Red;
        GridViewReport.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Center;
        GridViewReport.FooterRow.Cells[2].ForeColor = System.Drawing.Color.Red;
        GridViewReport.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Center;
        GridViewReport.FooterRow.Cells[2].ForeColor = System.Drawing.Color.Red;
        GridViewReport.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Center;
        GridViewReport.FooterRow.Cells[3].ForeColor = System.Drawing.Color.Red;
        GridViewReport.FooterRow.Cells[4].HorizontalAlign = HorizontalAlign.Center;
        GridViewReport.FooterRow.Cells[4].ForeColor = System.Drawing.Color.Red;

    
    }
    
    void ShowingGroupingDataInGridView(GridViewRowCollection gridViewRows, int startIndex, int totalColumns)
    {
        if (gridViewRows.Count > 0)
        {
            if (totalColumns == 0) return;
            int i, count = 1;
            ArrayList lst = new ArrayList();
            lst.Add(gridViewRows[0]);
            var ctrl = gridViewRows[0].Cells[startIndex];
            for (i = 1; i < gridViewRows.Count; i++)
            {
                TableCell nextTbCell = gridViewRows[i].Cells[startIndex];
                if (ctrl.Text == nextTbCell.Text)
                {
                    count++;
                    nextTbCell.Visible = false;
                    lst.Add(gridViewRows[i]);
                }
                else
                {
                    if (count > 1)
                    {
                        ctrl.RowSpan = count;
                        ShowingGroupingDataInGridView(new GridViewRowCollection(lst), startIndex + 1, totalColumns - 1);
                    }
                    count = 1;
                    lst.Clear();
                    ctrl = gridViewRows[i].Cells[startIndex];
                    lst.Add(gridViewRows[i]);
                }
            }
            if (count > 1)
            {
                ctrl.RowSpan = count;
                ShowingGroupingDataInGridView(new GridViewRowCollection(lst), startIndex + 1, totalColumns - 1);
            }
            count = 1;
            lst.Clear();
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

    protected void GridViewReport_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "ShowDetail")
        {

            string[] info = e.CommandArgument.ToString().Split('~');
            string caption = "گزارش فروش " + hfInfoReport.Value + " - " + info[2] + " - " + info[3];
            if (Check(82))
                Response.Redirect("EventReportBlock_Detail.aspx?eId=" + hfHallId.Value + "&edId=" + info[0] + "&bId=" + info[1] + "&type=0");//user



        }
        else if (e.CommandName == "ShowDetailAdmin")
        {

            string[] info = e.CommandArgument.ToString().Split('~');
            string caption = "گزارش فروش " + hfInfoReport.Value + " - " + info[1];
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (Check(83))
                {
                    string AdminId = Helper.Encode(Session["Admin"].ToString());
                    Response.Redirect("EventReportBlock_Detail.aspx?eId=" + hfHallId.Value + "&edId=" + info[0] + "&bId=" + info[1] + "&type=1&AdminId=" + AdminId);//admin
                }
            }
            else
                Response.Redirect("EventReportBlock_Detail.aspx?eId=" + hfHallId.Value + "&edId=" + info[0] + "&bId=" + info[1] + "&type=1");//admin


        }
    }
    protected void GridViewReport_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridViewReport.PageIndex = e.NewPageIndex;
        BindgridReportEvent();
        // UpdatePanel4.Update();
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
        //GridToPdf.Download(GridViewReport, "grid.pdf");
    }


    protected void btnConvert_Click(object sender, ImageClickEventArgs e)
    {

        string[] arrayList = { "Themes/Admintheme/Styles/ReportCss.css", "Themes/Public/bootstrap/css/bootstrap.rtl.min.css" };
        Helper.ConvertToPdf(pnlReportbyEventinside, arrayList);
    }
    protected void GridViewReport_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            totalAdmin += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CountTicketAdmin"));
            totalUser += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CountTicketUser"));
            totalExistChair += Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "CountExist"));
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
    protected void imgbtnSearchReportEvent_Click(object sender, ImageClickEventArgs e)
    {
        if (drpSansTime.SelectedValue != "0" && drpSansDate.SelectedValue != "0")
        {
            totalAdmin = 0;
            totalUser = 0;
            totalExistChair = 0;
            totalChair = 0;
            DataSet ds = Hall.GetReportForHallStatus(0, null, Int32.Parse(hfHallId.Value), null, new object[] { "HallSansId", Function.GetNullString(drpSansTime.SelectedValue), "HallSansDate", Function.GetNullString(drpSansDate.SelectedValue) });
            GridViewReport.DataSource = ds.Tables[0];
            GridViewReport.DataBind();
            ShowingGroupingDataInGridView(GridViewReport.Rows, 0, 2);
            GridViewReport.FooterRow.Cells[0].Text = "جمع کل";
            GridViewReport.FooterRow.Cells[0].HorizontalAlign = HorizontalAlign.Center;
            GridViewReport.FooterRow.Cells[0].ForeColor = System.Drawing.Color.Red;
            GridViewReport.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Center;
            GridViewReport.FooterRow.Cells[2].ForeColor = System.Drawing.Color.Red;
            GridViewReport.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Center;
            GridViewReport.FooterRow.Cells[2].ForeColor = System.Drawing.Color.Red;
            GridViewReport.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Center;
            GridViewReport.FooterRow.Cells[3].ForeColor = System.Drawing.Color.Red;
            GridViewReport.FooterRow.Cells[4].HorizontalAlign = HorizontalAlign.Center;
            GridViewReport.FooterRow.Cells[4].ForeColor = System.Drawing.Color.Red;
        }

    }
    protected void imgbtnClearReportEvent_Click(object sender, ImageClickEventArgs e)
    {
        drpCategory.Value = null;
        BindgridReportEvent();

    }
}
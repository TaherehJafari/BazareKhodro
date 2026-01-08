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

public partial class Admin_Concert_HallReportHallSans : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static int totalAdmin = 0;
    private static int totalUser = 0;
    private static int totalExistChair = 0;
    private static int totalChair = 0;
    private static DataTable dtreport = null;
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 141))
                    Response.Redirect("../NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 141);
                    ViewState.Add("Permission", dtpermisson);



                }

            }
            bool EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(141, 123, true).Rows[0][0];

            rbSelectType.Items[0].Enabled = Check(123, EnableForAdmin);
            if (rbSelectType.Items[0].Enabled)
            {
               
                rbSelectType.Items[0].Selected = true;

            }
            else
                rbSelectType.Items[0].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(141, 124, true).Rows[0][0];
            rbSelectType.Items[1].Enabled = Check(124, EnableForAdmin);
            if (rbSelectType.Items[1].Enabled)
            {

                if (!rbSelectType.Items[0].Enabled)
                {
                    rbSelectType.Items[1].Selected = true;
                   


                }


            }
            else
                rbSelectType.Items[1].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");
            Bindgrid();
            BindDrp();
        }
      
       

    }
    protected bool Check(int ButtonId, bool CheckForSysAdmin = true)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
        {
            if (CheckForSysAdmin)
                return true;
            else
                return false;
        }
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;

    }
    protected void rbSelectType_SelectedIndexChanged(object sender, EventArgs e)
    {
        Bindgrid();
        BindDrp();


    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    private void BindDrp()
    {
        DataTable Dt_Category = null;
        Dt_Category = Hall.SelectAll_Hall((Int32)Function.GetIntegerValue(Session["Admin"].ToString()), Int32.Parse(rbSelectType.SelectedValue));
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
            totalPages = Hall.GetCount(new object[] { "UserId", Int32.Parse(Session["Admin"].ToString()), "HallType", rbSelectType.SelectedValue });
        else
            totalPages = Hall.GetCount(new object[] { "HallType", rbSelectType.SelectedValue });//HallTypt=1 is HalllSport
        int Start = ((grdHallReport.PageIndex == 0 ? 1 : grdHallReport.PageIndex) * grdHallReport.PageSize) - grdHallReport.PageSize;
        int End = grdHallReport.PageSize;

        int Pages = totalPages % grdHallReport.PageSize == 0 ? totalPages / grdHallReport.PageSize : totalPages / grdHallReport.PageSize + 1;
        custPager.TotalPages = Pages;
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            grdHallReport.DataSource = Hall.SelectAll(new object[] { "Start", Start, "End", End, "UserId", Int32.Parse(Session["Admin"].ToString()), "HallType", rbSelectType.SelectedValue });
        else
            grdHallReport.DataSource = Hall.SelectAll(new object[] { "Start", Start, "End", End, "HallId", Function.GetIntegerValue(drpCategory.Value), "HallType", rbSelectType.SelectedValue });
        grdHallReport.DataBind();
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
    protected void grdHallReport_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdHallReport.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdHallReport.PageSize = e.CurrentPageSize;
        grdHallReport.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }


    public void BindgridReportEvent(bool search = false, DataTable dtsearch = null)
    {


        if (!search)
        {
            DataTable dt = dtreport;
            if (dt.Rows.Count > 0)
            {

                var result =
                    dt.AsEnumerable().Select(p => new
                    {
                        SansName = p.Field<String>("SansName"),
                        HallSansId = p.Field<Int32>("HallSansId"),
                        CountAllTicket = p.Field<Int32>("CountTicket"),
                        CountSellUser = p.Field<Int32>("CountSellUser"),
                        CountTicketAdmin = p.Field<Int32>("CountTicketAdmin"),


                    })

                        .GroupBy(p => new { p.HallSansId, p.SansName })
                        .Select(p => new { SansName = p.Key.SansName, HallSansId = p.Key.HallSansId, CountTicket = p.Sum(x => x.CountAllTicket), CountTicketUser = p.Sum(x => x.CountSellUser), CountTicketAdmin = p.Sum(x => x.CountTicketAdmin), CountExist = p.Sum(x => x.CountAllTicket) - (p.Sum(x => x.CountSellUser) + p.Sum(x => x.CountTicketAdmin)) })
                        .ToList();

                DataTable dt2 = LINQToDataTable(result);
                totalAdmin = 0;
                totalUser = 0;
                totalExistChair = 0;
                totalChair = 0;
                GridViewReport.DataSource = dt2;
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
        if (GridViewReport.Rows.Count > 0)
        {
            GridViewReport.FooterRow.Cells[0].Text = "جمع کل";
            GridViewReport.FooterRow.Cells[0].HorizontalAlign = HorizontalAlign.Center;
            GridViewReport.FooterRow.Cells[0].ForeColor = System.Drawing.Color.Red;
            GridViewReport.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Center;
            GridViewReport.FooterRow.Cells[1].ForeColor = System.Drawing.Color.Red;
            GridViewReport.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Center;
            GridViewReport.FooterRow.Cells[2].ForeColor = System.Drawing.Color.Red;
            GridViewReport.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Center;
            GridViewReport.FooterRow.Cells[3].ForeColor = System.Drawing.Color.Red;
            GridViewReport.FooterRow.Cells[4].HorizontalAlign = HorizontalAlign.Center;
            GridViewReport.FooterRow.Cells[4].ForeColor = System.Drawing.Color.Red;
        }


        // }







    }
    public DataTable LINQToDataTable<T>(IEnumerable<T> varlist)
    {
        DataTable dtReturn = new DataTable();

        // column names 
        PropertyInfo[] oProps = null;

        if (varlist == null) return dtReturn;

        foreach (T rec in varlist)
        {
            // Use reflection to get property names, to create table, Only first time, others       will follow 
            if (oProps == null)
            {
                oProps = ((Type)rec.GetType()).GetProperties();
                foreach (PropertyInfo pi in oProps)
                {
                    Type colType = pi.PropertyType;

                    if ((colType.IsGenericType) && (colType.GetGenericTypeDefinition()
                    == typeof(Nullable<>)))
                    {
                        colType = colType.GetGenericArguments()[0];
                    }

                    dtReturn.Columns.Add(new DataColumn(pi.Name, colType));
                }
            }

            DataRow dr = dtReturn.NewRow();

            foreach (PropertyInfo pi in oProps)
            {
                dr[pi.Name] = pi.GetValue(rec, null) == null ? DBNull.Value : pi.GetValue
                (rec, null);
            }

            dtReturn.Rows.Add(dr);
        }
        return dtReturn;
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
            string caption = "گزارش رزرو " + hfInfoReport.Value + " - " + info[1];
            if (Check(82))
                Response.Redirect("HallReportSans_Detail.aspx?hId=" + hfHallId.Value + "&hsportId=" + hfHallSportId.Value + "&hSansId=" + info[0] + "&type=0");//user



        }
        else if (e.CommandName == "ShowDetailAdmin")
        {

            string[] info = e.CommandArgument.ToString().Split('~');
            string caption = "گزارش رزرو " + hfInfoReport.Value + " - " + info[1];
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (Check(83))
                {
                    string AdminId = Helper.Encode(Session["Admin"].ToString());
                    Response.Redirect("HallReportSans_Detail.aspx?hId=" + hfHallId.Value + "&hsportId=" + hfHallSportId.Value + "&hSansId=" + info[0] + "&type=1&AdminId=" + AdminId);//admin
                }
            }
            else
                Response.Redirect("HallReportSans_Detail.aspx?hId=" + hfHallId.Value + "&hsportId=" + hfHallSportId.Value + "&hSansId=" + info[0] + "&type=1");//admin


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


    protected void grdHallReport_DataBound(object sender, EventArgs e)
    {
        for (int i = 0; i < grdHallReport.Rows.Count; i++)
        {
            Label lblHallId = (Label)(grdHallReport.Rows[i].FindControl("lblhId"));
            DataTable dtinfo = Hall.GetHallSportsInfoForHall(Int32.Parse(lblHallId.Text));
            GridView grvHallSport = (GridView)(grdHallReport.Rows[i].FindControl("grdHallSport"));
            grvHallSport.DataSource = dtinfo;
            grvHallSport.DataBind();


        }
    }

    protected void grdHallSport_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ShowReport")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            hfHallId.Value = info[0];
            hfHallSportId.Value = info[1];
            hfHallName.Value = info[2];
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
                dtreport = Hall.GetReportForHallSans(Int32.Parse(info[0]), Int32.Parse(info[1]), Int32.Parse(Session["Admin"].ToString()));
            else
                dtreport = Hall.GetReportForHallSans(Int32.Parse(info[0]), Int32.Parse(info[1]));
            BindgridReportEvent();
            pnlReportbyEvent.Visible = true;
        }


    }




}
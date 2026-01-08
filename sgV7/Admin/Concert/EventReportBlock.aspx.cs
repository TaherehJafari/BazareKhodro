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
using System.Globalization;

public partial class Admin_Concert_EventReportBlock : System.Web.UI.Page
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
        this.MasterPageFile = "../"+Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 97))
                    Response.Redirect("../NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 97);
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
        if (Session["Admin"] != null)
            Dt_Category = Event.SelectAll_custom(null, null, new object[] { "UserId ", Function.GetIntegerValue(Session["Admin"].ToString()) });
        else
            Dt_Category = Event.SelectAll_custom(null, null);
       // DataTable Dt_Category = Event.SelectAll_custom(null, null, new object[] { "UserId", Session["Admin"].ToString() } );
        drpCategory.DataSource = Dt_Category;
        drpCategory.TextField = "EventName";
        drpCategory.ValueField = "EventId";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListEditItem("Select", null));


    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            totalPages = Event.SelectAll_custom_Count(new object[] { "EventId", Function.GetIntegerValue(drpCategory.Value), "UserId", Int32.Parse(Session["Admin"].ToString()) });
        else
            totalPages = Event.SelectAll_custom_Count(new object[] { "EventId", Function.GetIntegerValue(drpCategory.Value) });
        int Start = ((grdEvent.PageIndex == 0 ? 1 : grdEvent.PageIndex) * grdEvent.PageSize) - grdEvent.PageSize;
        int End =  grdEvent.PageSize;

        int Pages = totalPages % grdEvent.PageSize == 0 ? totalPages / grdEvent.PageSize : totalPages / grdEvent.PageSize + 1;
        custPager.TotalPages = Pages;
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
        grdEvent.DataSource = Event.SelectAll_custom(Start, End, new object[] { "EventId", Function.GetIntegerValue(drpCategory.Value), "UserId", Int32.Parse(Session["Admin"].ToString()) });
        else
            grdEvent.DataSource = Event.SelectAll_custom(Start, End, new object[] { "EventId", Function.GetIntegerValue(drpCategory.Value) });
        grdEvent.DataBind();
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
    protected void grdEvent_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEvent.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void grdEvent_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "selectEvent")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            hfEventId.Value = info[0];
            hfInfoReport.Value = info[1];
            pnlReportbyEvent.Visible = true;
            foreach (GridViewRow row in grdEvent.Rows)
            {
                Label lbl = (Label)row.FindControl("lblEventId");
                if (lbl.Text == info[0])
                {
                    row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                }
                else
                {
                    row.BackColor = ColorTranslator.FromHtml("#FFFFFF");

                }
            }
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
                dsreport = Event.GetReportEventForBlock(Int32.Parse(info[0]), Int32.Parse(Session["Admin"].ToString()));
            else
                dsreport = Event.GetReportEventForBlock(Int32.Parse(info[0]));
            drpHallEvent.DataTextField = "Name";
            drpHallEvent.DataValueField = "HallId";
            drpHallEvent.DataSource = dsreport.Tables[1];
            drpHallEvent.DataBind();
            drpHallEvent.Items.Insert(0, new ListItem(Resources.Resource.Select, "0"));
            BindgridReportEvent();
            DataTable dtSiteSetting = Portal.SiteSetting.SelectRow();
            string siteName = dtSiteSetting.Rows[0]["SiteName"].ToString();
            GridViewReport.Caption =  info[2] + " - " + info[1];// " From " + siteName;
            pnlReportbyEvent.Visible = true;
           
       
           
        }
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEvent.PageSize = e.CurrentPageSize;
        grdEvent.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }


    public void BindgridReportEvent(bool search = false, DataTable dtsearch = null)
    {
      
       
            if ((!search) || (drpHallEvent.SelectedValue == "0"))
            {
                 DataTable dt = dsreport.Tables[0];
                 if (dt.Rows.Count > 0)
                 {

                     var result =
                         dt.AsEnumerable().Select(p => new
                         {
                             EventDayName = p.Field<String>("EventDayName"),
                             EventDayId = p.Field<Int32>("EventDayId"),
                             BlockId = p.Field<Int32>("BlockId"),
                             BlockName = p.Field<String>("BlockName"),
                             CountAllTicket = p.Field<Int32>("CountTicket"),
                             CountSellUser = p.Field<Int32>("CountSellUser"),
                             CountTicketAdmin = p.Field<Int32>("CountTicketAdmin"),


                         })

                             .GroupBy(p => new { p.EventDayId, p.BlockId, p.EventDayName, p.BlockName })
                             .Select(p => new { EventDayName = p.Key.EventDayName, EventDayId = p.Key.EventDayId, BlockId = p.Key.BlockId, BlockName = p.Key.BlockName, CountTicket = p.Sum(x => x.CountAllTicket), CountTicketUser = p.Sum(x => x.CountSellUser), CountTicketAdmin = p.Sum(x => x.CountTicketAdmin), CountExist = p.Sum(x => x.CountAllTicket) - (p.Sum(x => x.CountSellUser) + p.Sum(x => x.CountTicketAdmin)) })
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
             GridViewReport.FooterRow.Cells[0].Text = Resources.Resource.Sum;
             GridViewReport.FooterRow.Cells[0].HorizontalAlign = HorizontalAlign.Center;
             GridViewReport.FooterRow.Cells[0].ForeColor = System.Drawing.Color.Red;
             GridViewReport.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Center;
             GridViewReport.FooterRow.Cells[2].ForeColor = System.Drawing.Color.Red;
             GridViewReport.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Center;
             GridViewReport.FooterRow.Cells[3].ForeColor = System.Drawing.Color.Red;
             GridViewReport.FooterRow.Cells[4].HorizontalAlign = HorizontalAlign.Center;
             GridViewReport.FooterRow.Cells[4].ForeColor = System.Drawing.Color.Red;
             GridViewReport.FooterRow.Cells[5].HorizontalAlign = HorizontalAlign.Center;
             GridViewReport.FooterRow.Cells[5].ForeColor = System.Drawing.Color.Red;
            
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
            string caption = "گزارش فروش " + hfInfoReport.Value + " - " + info[2] + " - " + info[3];
           if(Check(82))
            Response.Redirect("EventReportBlock_Detail.aspx?eId=" + hfEventId.Value + "&edId=" + info[0] + "&bId=" + info[1] + "&type=0");//user



        }
        else if (e.CommandName == "ShowDetailAdmin")
        {

            string[] info = e.CommandArgument.ToString().Split('~');
            string caption = "گزارش فروش " + hfInfoReport.Value + " - " + info[2] + " - " + info[3];
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (Check(83))
                {
                    string AdminId = Helper.Encode(Session["Admin"].ToString());
                    Response.Redirect("EventReportBlock_Detail.aspx?eId=" + hfEventId.Value + "&edId=" + info[0] + "&bId=" + info[1] + "&type=1&AdminId=" + AdminId);//admin
                }
            }
            else
                Response.Redirect("EventReportBlock_Detail.aspx?eId=" + hfEventId.Value + "&edId=" + info[0] + "&bId=" + info[1] + "&type=1");//admin


        }
       else if (e.CommandName == "ShowDetailFree")
        {

            string[] info = e.CommandArgument.ToString().Split('~');
             Response.Redirect("EventReportBlockFree_Detail.aspx?edId=" + info[0] + "&bId=" + info[1]);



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
            e.Row.Cells[2].Text = String.Format("{0:N0}", totalChair);
            e.Row.Cells[3].Text = String.Format("{0:N0}", totalAdmin);
            e.Row.Cells[4].Text = String.Format("{0:N0}", totalUser);
            e.Row.Cells[5].Text = String.Format("{0:N0}", totalExistChair);
        }
    }
    protected void imgbtnSearchReportEvent_Click(object sender, ImageClickEventArgs e)
    {
        if (dsreport != null)
        {
            DataTable query = null;
            var rows = dsreport.Tables[0].AsEnumerable()
                .Where(r => (r.Field<Int32>("HallId").ToString() == drpHallEvent.SelectedValue) || (drpHallEvent.SelectedValue == "0"));

            if (rows.Any())
                query = rows.CopyToDataTable();
            if (query != null)
            {
                var query2 = query.AsEnumerable()
                     .Select(p => new
                     {

                         EventDayName = p.Field<String>("EventDayName"),
                         EventDayId = p.Field<Int32>("EventDayId"),
                         BlockId = p.Field<Int32>("BlockId"),
                         BlockName = p.Field<String>("BlockName"),
                         CountAllTicket = p.Field<Int32>("CountTicket"),
                         CountSellUser = p.Field<Int32>("CountSellUser"),
                         CountTicketAdmin = p.Field<Int32>("CountTicketAdmin"),


                     })
                     .GroupBy(p => new { p.EventDayId, p.BlockId, p.EventDayName, p.BlockName })
                     .Select(p => new { EventDayName = p.Key.EventDayName, EventDayId = p.Key.EventDayId, BlockId = p.Key.BlockId, BlockName = p.Key.BlockName, CountTicket = p.Sum(x => x.CountAllTicket), CountTicketUser = p.Sum(x => x.CountSellUser), CountTicketAdmin = p.Sum(x => x.CountTicketAdmin), CountExist = p.Sum(x => x.CountAllTicket) - (p.Sum(x => x.CountSellUser) + p.Sum(x => x.CountTicketAdmin)) })
                     .ToList();



              
                DataTable dt2 = LINQToDataTable(query2);
                BindgridReportEvent(true,dt2);
            }
            else
            {
                GridViewReport.DataSource = null;
                GridViewReport.DataBind();
            }
        }

    }
    protected void imgbtnClearReportEvent_Click(object sender, ImageClickEventArgs e)
    {
        drpHallEvent.SelectedValue = "0";
        BindgridReportEvent();

    }
    protected string GetConcertTime(string date)
    {
        string context = "";
        DataTable DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
        DataRow[] dtDateFormat = DateFormat.Select("Value1=True");
        string sDate = "";
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {

            context = Function.ConvertToShamsi(DateTime.Parse(date)) ;
        }
        else
        {
            DateTime d1 = DateTime.Parse(date);
            int dayOfWeek, iMonth, year;
            dayOfWeek = iMonth = year = 0;
            string Month = "";
            dayOfWeek = d1.Day;
            Month = d1.ToString("MMM", CultureInfo.InvariantCulture);
            iMonth = d1.Month;
            year = d1.Year;
            context = string.Format("{0}/{1}/{2}", year, ((iMonth >= 10) ? iMonth.ToString() : "0" + iMonth), ((dayOfWeek >= 10) ? dayOfWeek.ToString() : "0" + dayOfWeek))  ;


        }
        return context;

    }
}
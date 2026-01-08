using Portal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Reflection;
using System.IO;
using System.Text;

public partial class Admin_Concert_HallReportSans_Detail : System.Web.UI.Page
{
    private static int CountRow = 0;
    private static int pageindex = 0;
    static int sum = 0;
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        
            Response.Redirect("~/Admin/Login.aspx", true);
        
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile ="../"+ Session["Theme"].ToString();

    }
    protected void Page_Load(object sender, EventArgs e)
    {
       
       
      
        if (!IsPostBack)
        {
            ViewState["PreviousPage"] = Request.UrlReferrer;//آدرس صفحه ای که از آن به این آمده ایم
            if ((Request.QueryString["hId"] == null) )
                Response.Redirect(ViewState["PreviousPage"].ToString());

          

            BindgridDetail(Int32.Parse(Request.QueryString["hId"].ToString()), Int32.Parse(Request.QueryString["hsportId"].ToString()), Int32.Parse(Request.QueryString["hSansId"].ToString()), Function.GetIntegerValue(Request.QueryString["ChairTypeId"]));
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }
    public void BindgridDetail(int hId, int hsportId, int hsansId, int? ChairTypeId, bool Paging = true)
    {
        int totalPages = 0;
        int? AdminId = null;
        if (Request.QueryString["type"] == "0")
            totalPages = Hall.HallReportDetailGetCount(hId, hsportId, hsansId, ChairTypeId, Function.GetNullString(txtTitle.Text));
        else
        {

            if (Request.QueryString["AdminId"] != null)
            {
                string Id = Helper.Decode(Request.QueryString["AdminId"]);
                AdminId = Int32.Parse(Id);
            }
            totalPages = Hall.HallReportDetailAdminGetCount(hId, hsportId, hsansId, ChairTypeId, Function.GetNullString(txtTitle.Text), AdminId);
        }

        int Start = (GridViewReportDetail.PageIndex==0?0:GridViewReportDetail.PageIndex-1) * GridViewReportDetail.PageSize ;//شروع شمارش 
        int End = GridViewReportDetail.PageSize;//انتهای شمارش
        int Pages = totalPages % GridViewReportDetail.PageSize == 0 ? totalPages / GridViewReportDetail.PageSize : totalPages / GridViewReportDetail.PageSize + 1;
        PagerDetail.TotalPages = Pages;
        DataSet ds = null;
        
           if (Request.QueryString["type"]=="0")//مشاهده گزارش خرید کاربران
               ds = Hall.GetReportDetail(Start, End, hsansId, hId, hsportId, ChairTypeId, Function.GetNullString(txtTitle.Text));
           else
               ds = Hall.GetReportDetailAdmin(Start, End, hId, hsportId, hsansId, AdminId, ChairTypeId, Function.GetNullString(txtTitle.Text));

        DataTable dt = ds.Tables[0];
        GridViewReportDetail.DataSource = dt;
        GridViewReportDetail.DataBind();
        GridViewReportDetail.Caption = Request.QueryString["Caption"];
        //if (ds.Tables[1].Rows.Count > 0)
            //Panel1.GroupingText = ds.Tables[1].Rows[0][0].ToString();
        
        //ShowingGroupingDataInGridView(GridViewReportDetail.Rows, 0,8);
        if (Paging)
        {
            Pager p = (Pager)PgDetail.FindControl("PagerDetail"); p.BindPaging2(Pages, pageindex);
        }

        


    }
    //void GetShowingGroupingDataInGridView(DataTable gridViewRows, int startIndex, int totalColumns)//محاسبه count for pageing
    //{
    //    if (gridViewRows.Rows.Count > 0)
    //    {
    //        if (totalColumns == 0) return;
    //        int i, count = 1;

    //        DataTable lst = gridViewRows.Clone();
    //        lst.ImportRow(gridViewRows.Rows[0]);
    //       // lst.Rows.Add(gridViewRows.Rows[0]);
    //        string ctrl = gridViewRows.Rows[0].ItemArray[startIndex].ToString();
    //        for (i = 1; i < gridViewRows.Rows.Count; i++)
    //        {
    //            string nextTbCell = gridViewRows.Rows[i].ItemArray[startIndex].ToString();
    //            if (ctrl== nextTbCell)
    //            {
    //               count++;
                   
    //               lst.ImportRow(gridViewRows.Rows[i]);
    //           }
    //            else
    //            {
    //                if (count > 1)
    //                {
    //                    //ctrl.RowSpan = count;
                        
    //                    GetShowingGroupingDataInGridView(lst, startIndex + 1, totalColumns - 1);
    //               }
    //                count = 1;
    //               lst.Clear();
                  
    //              ctrl = gridViewRows.Rows[i].ItemArray[startIndex].ToString();
    //              //lst.Rows.Add(gridViewRows.Rows[i]);
    //              lst.ImportRow(gridViewRows.Rows[i]);
    //           }
    //        }
    //        if (count > 1)
    //        {
    //           // ctrl.RowSpan = count;
    //           GetShowingGroupingDataInGridView(lst, startIndex + 1, totalColumns - 1);
    //        }
    //        count = 1;
    //        CountRow++;
    //        lst.Clear();
    //    }
    //}
   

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
                        sum += count;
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
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        BindgridDetail(Int32.Parse(Request.QueryString["hId"]), Int32.Parse(Request.QueryString["hsportId"]), Int32.Parse(Request.QueryString["hSansId"]), Function.GetIntegerValue(Request.QueryString["ChairTypeId"]));
        pnlSearch.Style.Add("display", "none");
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        BindgridDetail(Int32.Parse(Request.QueryString["hId"]), Int32.Parse(Request.QueryString["hsportId"]), Int32.Parse(Request.QueryString["hSansId"]), Function.GetIntegerValue(Request.QueryString["ChairTypeId"]));
       
    }
    protected void PagerDetail_PageChanged(object sender, CustomPageChangeArgs e)
    {
        GridViewReportDetail.PageSize = e.CurrentPageSize;
        GridViewReportDetail.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        BindgridDetail(Int32.Parse(Request.QueryString["hId"]), Int32.Parse(Request.QueryString["hsportId"]), Int32.Parse(Request.QueryString["hSansId"]), Function.GetIntegerValue(Request.QueryString["ChairTypeId"]));
    }

   
    protected void imgbtnReportXls_Click(object sender, ImageClickEventArgs e)
    {
        ExportGridToExcel(GridViewReportDetail);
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

    protected void imgbtnExport_Click(object sender, ImageClickEventArgs e)
    {
        string[] arrayList = { "Themes/Admintheme/Styles/ReportCss.css", "Themes/Public/bootstrap/css/bootstrap.rtl.min.css" };
        
        Helper.ConvertToPdf(pnlReport, arrayList);
    }
    protected void btnBack_Click(object sender, ImageClickEventArgs e)
    {
        if (ViewState["PreviousPage"] != null)
        // if (ViewState["PreviousPage"].ToString().Contains("?") && Request.UrlReferrer.ToString() == ViewState["PreviousPage"].ToString())
        //     Response.Redirect(ViewState["PreviousPage"].ToString());
        // else
        //Response.Redirect(ViewState["PreviousPage"].ToString() + "?HallId=" + Request.QueryString["hId"].ToString() + "&HallSansId=" + Request.QueryString["hSansId"] + "&hsportId=" + Request.QueryString["hsportId"] + "&CenterId=" + Request.QueryString["CenterId"] + "&Name=" + Request.QueryString["Name"]);
        {
            string url = ViewState["PreviousPage"].ToString();
            int index = ViewState["PreviousPage"].ToString().IndexOf("?");

            if (index == -1)
                Response.Redirect(url + "?HallId=" + Request.QueryString["hId"].ToString() + "&HallSansId=" + Request.QueryString["hSansId"] + "&hsportId=" + Request.QueryString["hsportId"] + "&CenterId=" + Request.QueryString["CenterId"] + "&Name=" + Request.QueryString["Name"]);
            else
            {
                int removeindex = url.Length - index;
                string newurl = url.Remove(index);
                Response.Redirect(newurl + "?HallId=" + Request.QueryString["hId"].ToString() + "&HallSansId=" + Request.QueryString["hSansId"] + "&hsportId=" + Request.QueryString["hsportId"] + "&CenterId=" + Request.QueryString["CenterId"] + "&Name=" + Request.QueryString["Name"]);

            }

        }
           // Response.Redirect(ViewState["PreviousPage"].ToString().Remove(ViewState["PreviousPage"].ToString().IndexOf("?"), ViewState["PreviousPage"].ToString().Length- ViewState["PreviousPage"].ToString().IndexOf("?")) + "?HallId=" + Request.QueryString["hId"].ToString() + "&HallSansId=" + Request.QueryString["hSansId"] + "&hsportId=" + Request.QueryString["hsportId"] + "&CenterId=" + Request.QueryString["CenterId"] + "&Name=" + Request.QueryString["Name"]);

    }
   
    protected void GridViewReportDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hfFactorId = (e.Row.FindControl("hfFactorId") as HiddenField);
            HiddenField hfTrackingCode = (e.Row.FindControl("hfTrackingCode") as HiddenField);
            if (Request.QueryString["type"] == "1")//خرید مدیر
            {
                GridViewReportDetail.Columns[11].Visible = true;
            }
            else
                GridViewReportDetail.Columns[11].Visible = false;
            //if (!bool.Parse(Session["IsSysAdmin"].ToString())) // برای نماینده و تهیه کننده شماره را نشان نمی دهد
            //    GridViewReportDetail.Columns[3].Visible = false;
            //else
            //    GridViewReportDetail.Columns[3].Visible = true;
            string halltype = (DataBinder.Eval(e.Row.DataItem, "HallType")).ToString();
            Repeater RpPrint = (e.Row.FindControl("RpPrint") as Repeater);
            DataTable dt = null;
            if (halltype == "4")//مراکز مشاوره
                dt = Portal.TbPublic.GetPrintWay("TicketPrintCounselingCenter", Int32.Parse(Session["Admin"].ToString()), Int32.Parse(hfFactorId.Value), hfTrackingCode.Value, null);
                        else //سالن های ورزشی
                dt = Portal.TbPublic.GetPrintWay("TicketPrintHallReserve", Int32.Parse(Session["Admin"].ToString()), Int32.Parse(hfFactorId.Value), hfTrackingCode.Value, null);
            RpPrint.DataSource = dt;
            RpPrint.DataBind();
            
        }
    }
    protected void GridViewReportDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //if (e.CommandName == "download")
        //{
        //   string TicketId=e.CommandArgument.ToString();
        //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}');", TicketId, "DownloadTicket.aspx"), true);
                    
        // }

               
          
        
    }
}
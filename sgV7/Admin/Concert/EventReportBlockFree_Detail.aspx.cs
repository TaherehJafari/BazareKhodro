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
using iTextSharp.text;
using iTextSharp.text.pdf;

public partial class Admin_Concert_EventReportBlockFree_Detail : System.Web.UI.Page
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
            if ((Request.QueryString["edId"] == null) )
                Response.Redirect(ViewState["PreviousPage"].ToString());
            

            BindgridDetail(Request.QueryString["edId"], Request.QueryString["bId"]);
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }
    public void BindgridDetail(object edId, object bId ,bool Paging = true)
    {
        int totalPages = 0;
        int? AdminId = null;
        totalPages = Event.ReportDetailGetCountFree(edId, bId);
        
        int Start = (GridViewReportDetail.PageIndex==0?0:GridViewReportDetail.PageIndex-1) * GridViewReportDetail.PageSize ;//شروع شمارش 
        int End = GridViewReportDetail.PageSize;//انتهای شمارش
        int Pages = totalPages % GridViewReportDetail.PageSize == 0 ? totalPages / GridViewReportDetail.PageSize : totalPages / GridViewReportDetail.PageSize + 1;
        PagerDetail.TotalPages = Pages;
        DataSet ds = null;
        ds = Event.GetReportDetailFree(Start, End, edId,  bId);
          

        DataTable dt = ds.Tables[0];
        GridViewReportDetail.DataSource = dt;
        GridViewReportDetail.DataBind();
        GridViewReportDetail.Caption = " گزارش غرفه های آزاد " + ds.Tables[0].Rows[0]["BlockName"];
       
        
        //ShowingGroupingDataInGridView(GridViewReportDetail.Rows, 0,8);
        if (Paging)
        {
            Pager p = (Pager)PgDetail.FindControl("PagerDetail"); p.BindPaging2(Pages, pageindex);
        }

        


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
     
    protected void PagerDetail_PageChanged(object sender, CustomPageChangeArgs e)
    {
        GridViewReportDetail.PageSize = e.CurrentPageSize;
        GridViewReportDetail.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        BindgridDetail(Request.QueryString["edId"], Request.QueryString["bId"]);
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
        if(ViewState["PreviousPage"]!=null)
        Response.Redirect(ViewState["PreviousPage"].ToString());
            
    }
     
  
}
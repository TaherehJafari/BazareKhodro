using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;

using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Module_Ticket_OneSection : System.Web.UI.UserControl
{
    public int Cont { get; set; }
    public short SortBY { get; set; }
    public short SortType { get; set; }
    public int? Start { get; set; }
       
    protected void Page_Load(object sender, EventArgs e)
    {       
        BindData(); 
    }

    private void BindData()
    {
        int? section = null;
        if (HttpContext.Current.Request.RequestContext.RouteData.Values["Type"] != null)
        {
            section = Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["Type"]);
            DataTable dtSection = Section.SelectRow(Convert.ToInt32(section));
            lblSectionTitle.Visible = true;
            lblSectionTitle.Text = dtSection.Rows[0]["Title"].ToString();
        }
        else
            lblSectionTitle.Visible = false;

        //DataTable dtSection = Section.SelectRow(section);

        //lblSectionTitle.Text = dtSection.Rows[0]["Title"].ToString();
        //ViewState["sortType"] = Convert.ToInt16(dtSection.Rows[0]["SortType"].ToString());
        //ViewState["sortBy"] = Convert.ToInt16(dtSection.Rows[0]["SortBy"].ToString());

        DataTable dt = Ticket.Listparent(Function.GetNullString(txtTrackCod.Text), section, SortType, SortBY, Start, Start + Cont - 1, null, Function.GetNullString(TxtText.Text));

        repTicketDetail.DataSource = dt;
        repTicketDetail.DataBind();
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {
        try
        {
            Button btn = (Button)sender;
            string strURL = btn.CommandArgument;
            string _exeption = Path.GetExtension(strURL);
            string fileName = btn.CommandName;

            Response.ContentType = "application/octet-stream";

            byte[] Content = File.ReadAllBytes(Server.MapPath(@"~\Upload\FileUpload\Ticket\\" + strURL));
            Response.AddHeader("content-disposition", "attachment; filename=" + HttpUtility.UrlEncode(strURL, System.Text.Encoding.UTF8));
            //Response.AddHeader("content-disposition", "attachment; filename=" + fileName + _exeption );
            Response.BufferOutput = true; ;
            Response.OutputStream.Write(Content, 0, Content.Length);
            Response.End();
        }
        catch (Exception ex)
        {
        }
        //try
        //{
        //    Button btn = (Button)sender;
        //    string strURL = btn.CommandArgument;
        //    string _exeption = Path.GetExtension(strURL);
        //    string fileName = btn.CommandName;
        //    // string strURL = hfImagename.Value;
        //    WebClient req = new WebClient();
        //    HttpResponse response = HttpContext.Current.Response;
        //    response.Clear();
        //    response.ClearContent();
        //    response.ClearHeaders();
        //    response.Buffer = true;
        //    //  response.AddHeader("Content-Disposition", "attachment;filename=\"" + Server.MapPath(strURL) + "\"");
        //    response.AddHeader("Content-Disposition", "attachment;filename=" + fileName + ";");
        //    byte[] data = req.DownloadData(Server.MapPath(@"~\Upload\FileUpload\Ticket\\" + strURL));
        //    response.BinaryWrite(data);
        //    response.End();
        //}
        //catch (Exception ex)
        //{
        //}
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindData();
    }

    protected void repTicketDetail_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HtmlContainerControl dvSection = (HtmlContainerControl)e.Item.FindControl("dvSection");

            if (HttpContext.Current.Request.RequestContext.RouteData.Values["Type"] != "0")
                dvSection.Visible = false;
        }
    }

}
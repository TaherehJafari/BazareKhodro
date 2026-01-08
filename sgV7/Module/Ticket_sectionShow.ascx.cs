using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_Ticket_sectionShow : System.Web.UI.UserControl
{

    public int Cont { get; set; }
    public short SortBY { get; set; }
    public short SortType { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        BindSection();
    } 

    private void BindSection()
    {
        DataTable dt = Section.SelectAll(null, null, new object[] { "HasTicket", true });
        if (dt.Rows.Count > 0)
        { 
            repsection.DataSource = dt;
            repsection.DataBind();
        }            
    }
    protected void btnDownload_Click(object sender, EventArgs e)
    {
        try
        {
            Button btn = (Button)sender;
            if (!string.IsNullOrEmpty(btn.CommandArgument ))
            {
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
        }
        catch (Exception ex)
        {
        }
    }

    protected void repsection_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfId = (HiddenField)e.Item.FindControl("hfId");
            Repeater repTicketDetail = (Repeater)e.Item.FindControl("repTicketDetail");
                        
            DataTable dt = Ticket.Listparent(null, Convert.ToInt32(hfId.Value), SortType, SortBY, 1, Cont,null);

            repTicketDetail.DataSource = dt;
            repTicketDetail.DataBind();
        }
    }

}
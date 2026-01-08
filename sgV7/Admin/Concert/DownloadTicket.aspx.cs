using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_DownloadTicket : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Session["Admin"] == null)
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                    return;
                    //StringBuilder sb = new StringBuilder();
                    //sb.Append("<script language='javascript'>window.parent.location='Login.aspx'</script>");
                    //if (!Page.ClientScript.IsClientScriptBlockRegistered(Page.GetType(), "redirect"))
                    //    ClientScript.RegisterClientScriptBlock(Page.GetType(), "redirect", sb.ToString());
                    //return;
                }
                
                int Id=0;
                if(Request.QueryString["Id"]!=null)
                    Id = Convert.ToInt32(Request.QueryString["Id"].ToString());
                else
                    Id = Convert.ToInt32(Request.QueryString["EventId"].ToString());
                TicketCreat(Id);
            }
        }
        catch (Exception ex)
        {
            
        }
    }
    public DataTable TicketCreat(int Id)
    {

        
        ShowConcertTicket.Visible = true;
        if (Request.QueryString["Id"]!= null)
            ShowConcertTicket.TicketId = Id;
        else
            ShowConcertTicket.EventId = Id;
        ShowConcertTicket.refresh();
        return ShowConcertTicket.dtinfo;


    }
}
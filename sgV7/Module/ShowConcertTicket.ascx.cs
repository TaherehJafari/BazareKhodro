using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_ShowConcertTicket : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {


        }

    }

    protected override bool OnBubbleEvent(object source, EventArgs args)
    {
        CommandEventArgs e = (CommandEventArgs)args;

        if (e != null)
        {
            //Go to Next Page
            if (string.Equals(e.CommandName, "MoveNext", StringComparison.OrdinalIgnoreCase))
            {
                refresh();
            }
            //Go to Previous Page
            else if (string.Equals(e.CommandName, "MovePrev", StringComparison.OrdinalIgnoreCase))
            {
                refresh();
            }
            //Go to First Page
            else if (string.Equals(e.CommandName, "MoveFirst", StringComparison.OrdinalIgnoreCase))
            {
                refresh();
            }
            //Go to Last Page
            else if (string.Equals(e.CommandName, "MoveLast", StringComparison.OrdinalIgnoreCase))
            {
                refresh();
            }
            //Go to Page Number ...
            else if (string.Equals(e.CommandName, "GoToPage", StringComparison.OrdinalIgnoreCase))
            {
                refresh();
            }
            else if (string.Equals(e.CommandName, "Search", StringComparison.OrdinalIgnoreCase))
            {
                refresh();

            }
        }

        return base.OnBubbleEvent(source, e);
    }
    public void refresh()
    {
        try
        {
            if (TicketId != 0 || ViewState["TicketId"] != null)
            {
                if (TicketId != 0)
                    ViewState["TicketId"] = TicketId;
                int Count = Portal.ConcertTicket.GetCount((int)ViewState["TicketId"]);
                if (Count > 50) //50
                {

                    PgNumber.TotalRecordsCount = Count;

                    PgNumber.BuildPages();
                }
                else
                {
                    PgNumber.Visible = false;

                }


                DataTable dt = Portal.ConcertTicket.SelectforDownload((int)ViewState["TicketId"], Function.GetIntegerValue(Session["Admin"]), ((PgNumber.CurrentPage * PgNumber.PageSize) - PgNumber.PageSize), PgNumber.PageSize);
                if (dt.Rows.Count > 0)
                {
                    RpTicket.DataSource = dt;
                    RpTicket.DataBind();
                    PlcTicket.Visible = true;
                    dtinfo = dt;
                }
            }
            else if (EventId != 0 || ViewState["EventId"] != null)
            {
                PgNumber.Visible = false;
                if (EventId != 0)
                    ViewState["EventId"] = EventId;
                DataTable dt = Portal.ConcertTicket.SelectforDownloadFreeInfo((int)ViewState["EventId"]);
                if (dt.Rows.Count > 0)
                {
                    RpTicket.DataSource = dt;
                    RpTicket.DataBind();
                    PlcTicket.Visible = true;
                    dtinfo = dt;
                }

            }
        }
        catch (Exception)
        {

        }
    }

    protected void RpTicket_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            Label LblEventDayDate = (Label)e.Item.FindControl("LblEventDayDate");
           // if (LblEventDayDate.Text.Length > 0)
           // {
                farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
                perDate.separatorChar = '/';
                perDate.displyFormat = "dn;dd;MM;YY";
                LblEventDayDate.Text = perDate.getPersianDate(Convert.ToDateTime(((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayDate"].ToString()));
            //}


        }
    }


    protected void BtnPdf_Click(object sender, EventArgs e)
    {
        string[] arrayList = { "/Themes/Concert/css/PDF.css", };


        Helper.ConvertToPdf(PlcTicketPrint, arrayList);
    }

   

    public int TicketId;
    public DataTable dtinfo;
    public int? EventId;
}
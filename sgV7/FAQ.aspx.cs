using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class FAQ : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
        int totalPages = 0 ;

        int PageIndex = 1;
       
            if (Request["Page"] != null)
            {
                PageIndex = Convert.ToInt32(Request["Page"]);
            }
        
        int Start = ((PageIndex * 20) - 20);
        int End = 20;

        if (RouteData.Values["Type"] != null)
        {
            int section = Convert.ToInt32(RouteData.Values["Type"]);

            DataTable dtSection = Section.SelectRow(section);

            Module_Ticket_OneSection Ticket_oneShow = (Module_Ticket_OneSection)Page.LoadControl("~/Module/Ticket_Onesection.ascx");
            Ticket_oneShow.Cont = End;
            Ticket_oneShow.Start = Start;
            Ticket_oneShow.SortBY = Convert.ToInt16(dtSection.Rows[0]["SortBy"].ToString());
            Ticket_oneShow.SortType = Convert.ToInt16(dtSection.Rows[0]["sortType"].ToString());

            DivTicket.Controls.Add(Ticket_oneShow);
            DataTable dt = Portal.Ticket.Listparent(null, section, Convert.ToInt16(dtSection.Rows[0]["sortType"].ToString()), Convert.ToInt16(dtSection.Rows[0]["SortBy"].ToString()), null, null, null);
            totalPages = dt.Rows.Count;
        }
        else
        {
            DataTable dtsetting = Portal.TbPublic.SelectAll(null, null, null, null, "TicketLst", true);

            //lblSectionTitle.Text = dtSection.Rows[0]["Title"].ToString();
            ViewState["sortType"] = dtsetting.Rows[0]["Description"].ToString().Split('-')[1];
            ViewState["sortBy"] = dtsetting.Rows[0]["Description"].ToString().Split('-')[0];
            if (ViewState["sortBy"] == null || ViewState["sortBy"].ToString() == "")
                ViewState["sortBy"] = 2;

            if (ViewState["sortType"] == null || ViewState["sortType"].ToString() == "")
                ViewState["sortType"] = 2;
            int count = !string.IsNullOrEmpty(dtsetting.Rows[0]["Value1"].ToString()) ? Convert.ToInt32(dtsetting.Rows[0]["Value1"].ToString()) : 20;

            if (dtsetting.Rows.Count > 0)
            {
                if (dtsetting.Select("Value = 1").Count() > 0)
                {
                    Module_Ticket_OneSection Ticket_AllShow = (Module_Ticket_OneSection)Page.LoadControl("~/Module/Ticket_Onesection.ascx");
                    Ticket_AllShow.Cont = End;
                    Ticket_AllShow.SortBY = Convert.ToInt16(ViewState["sortBy"]);
                    Ticket_AllShow.SortType = Convert.ToInt16(ViewState["sortType"]);
                    Ticket_AllShow.Start = Start;
                    DivTicket.Controls.Add(Ticket_AllShow);

                    DataTable dt = Portal.Ticket.Listparent(null, null, Convert.ToInt16(ViewState["sortType"]), Convert.ToInt16(ViewState["sortBy"]), null, null, null, null);
                    totalPages = dt.Rows.Count;
                }
                else if (dtsetting.Select("Value = 2").Count() > 0)
                {
                    Module_Ticket_sectionShow Ticket_sectionShow = (Module_Ticket_sectionShow)Page.LoadControl("~/Module/Ticket_sectionShow.ascx");
                    Ticket_sectionShow.Cont = count;
                    Ticket_sectionShow.SortBY = Convert.ToInt16(ViewState["sortBy"]);
                    Ticket_sectionShow.SortType = Convert.ToInt16(ViewState["sortType"]);

                    DivTicket.Controls.Add(Ticket_sectionShow);
                }
            }
        }
        PageId.Link = Request.Url.GetLeftPart(UriPartial.Authority)+"/FAQ"+(RouteData.Values["Type"] != null?"/"+RouteData.Values["Type"] :"");
      //  PageId.Link = Request.Url.PathAndQuery;
        PageId.totalPages = totalPages;
        PageId.NumberPage = 9;
        PageId.PgSize = 20;
    }
}
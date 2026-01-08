using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TicketList : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((Request["TitleId"] != null && Convert.ToInt32(Request["TitleId"]) > 0) ||
                (RouteData.Values["TitleId"] != null && Convert.ToInt32(RouteData.Values["TitleId"]) > 0))
            {
                int TitleId = (Request["TitleId"] == null ? Convert.ToInt32(RouteData.Values["TitleId"]) : Convert.ToInt32(Request["TitleId"]));
                ucMainTicketInfo.TitleId = TitleId;
                DataTable dr = Section.SelectRow(TitleId);
                if (dr != null && dr.Rows.Count > 0)
                {
                    lblTitle.Text = dr.Rows[0]["Title"].ToString();
                    Page.Title = dr.Rows[0]["Title"].ToString();
                }
            }

            if (Request["UId"] != null && Request["UId"].ToString() != string.Empty)
                ucMainTicketInfo.UserId = Convert.ToInt32(Request["UId"].ToString());

            if (Session["UserId"] != null && Session["UserId"].ToString() != string.Empty)
            {
                string[] info = Session["UserId"].ToString().Split('~');
                ucMainTicketInfo.UserId = Convert.ToInt32(info[0]);
                ucMainTicketInfo.AllAndUser = true;
            }
        }
    }
    protected void btnback_Click(object sender, EventArgs e)
    {
        Response.Redirect("Dashbord.aspx");
    }
} 
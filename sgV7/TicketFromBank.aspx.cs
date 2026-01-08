using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TicketFromBank : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                //    PlcTicketPrint.Visible = false;
                bool delete = false;
                int IdOrderPayment = Convert.ToInt32(Request.QueryString["Id"].ToString());
                Response.Write(IdOrderPayment.ToString());
            }
        }
        catch (Exception ex)
        {
            Response.Write("reeeeeoe");
        }
    }
}
using System;
using System.Data;

public partial class ReserveMead : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {


        if (RouteData.Values.Count > 0)
        {
            if (RouteData.Values["Hall"] != null)
            {
                //if (RouteData.Values["HallType"] == null)
                //{
                Module_ReserveMead Module_ReserveMead = (Module_ReserveMead)Page.LoadControl("~/Module/ReserveMead.ascx");
                Module_ReserveMead.HallId = Convert.ToInt32(RouteData.Values["Hall"]);
                    PlcData.Controls.Add(Module_ReserveMead);
                    if (!IsPostBack)
                    Module_ReserveMead.DataBind();
              

            }

        }


    }
}
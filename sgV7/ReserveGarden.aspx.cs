using System;
using System.Data;

public partial class ReserveGarden : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {


        if (RouteData.Values.Count > 0)
        {
            if (RouteData.Values["Hall"] != null)
            {

                Module_ReserveGarden Module_ReserveGarden = (Module_ReserveGarden)Page.LoadControl("~/Module/ReserveGarden.ascx");
                Module_ReserveGarden.HallId = Convert.ToInt32(RouteData.Values["Hall"]);
                PlcData.Controls.Add(Module_ReserveGarden);
                if (!IsPostBack)
                    Module_ReserveGarden.DataBind();





            }

        }


    }
}
using System;
using System.Data;

public partial class ReserveCreativeHouse : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {


        if (RouteData.Values.Count > 0)
        {
            if (RouteData.Values["Hall"] != null)
            {

                Module_ReserveCreativeHouse Module_ReserveCreativeHouse = (Module_ReserveCreativeHouse)Page.LoadControl("~/Module/ReserveCreativeHouse.ascx");
                Module_ReserveCreativeHouse.HallId = Convert.ToInt32(RouteData.Values["Hall"]);
                PlcData.Controls.Add(Module_ReserveCreativeHouse);
                if (!IsPostBack)
                    Module_ReserveCreativeHouse.DataBind();





            }

        }


    }
}
using System;
using System.Data;

public partial class ReservePlace : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {


        if (RouteData.Values.Count > 0)
        {
            if (RouteData.Values["Hall"] != null)
            {

                Module_ReservePlace Module_ReservePlace = (Module_ReservePlace)Page.LoadControl("~/Module/ReservePlace.ascx");
                Module_ReservePlace.HallId = Convert.ToInt32(RouteData.Values["Hall"]);
                PlcData.Controls.Add(Module_ReservePlace);
                if (!IsPostBack)
                    Module_ReservePlace.DataBind();





            }

        }


    }
}
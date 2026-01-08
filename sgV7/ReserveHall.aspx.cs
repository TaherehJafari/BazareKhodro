using System;
using System.Data;

public partial class ReserveHall : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {


        if (RouteData.Values.Count > 0)
        {
            if (RouteData.Values["Hall"] != null)
            {
                //if (RouteData.Values["HallType"] == null)
                //{
                    Module_ReserveHall Module_ReserveHall = (Module_ReserveHall)Page.LoadControl("~/Module/ReserveHall.ascx");
                    Module_ReserveHall.HallId = Convert.ToInt32(RouteData.Values["Hall"]);
                    PlcData.Controls.Add(Module_ReserveHall);
                    if (!IsPostBack)
                        Module_ReserveHall.DataBind();
                //}
                //else
                //{
                //    Module_ReserveConferenceHall Module_ReserveConferenceHall = (Module_ReserveConferenceHall)Page.LoadControl("~/Module/ReserveConferenceHall.ascx");
                //    Module_ReserveConferenceHall.HallId = Convert.ToInt32(RouteData.Values["Hall"]);
                //    PlcData.Controls.Add(Module_ReserveConferenceHall);
                //    if (!IsPostBack)
                //        Module_ReserveConferenceHall.DataBind();


                //}



            }

        }


    }
}
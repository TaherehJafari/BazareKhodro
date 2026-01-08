using System;
using System.Data;

public partial class ReserveConferenceHall : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {


        if (RouteData.Values.Count > 0)
        {
            if (RouteData.Values["Hall"] != null)
            {
                if (RouteData.Values["Hall"].ToString() != "fileUploader.ashx")
                {
                    Module_ReserveConferenceHall Module_ReserveConferenceHall = (Module_ReserveConferenceHall)Page.LoadControl("~/Module/ReserveConferenceHall.ascx");
                    Module_ReserveConferenceHall.HallId = Convert.ToInt32(RouteData.Values["Hall"]);
                    PlcData.Controls.Add(Module_ReserveConferenceHall);
                    if (!IsPostBack)
                        Module_ReserveConferenceHall.DataBind();
                }




            }

        }


    }
}
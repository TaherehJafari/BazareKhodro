using System;
using System.Data;

public partial class Reservebelit : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {

      

        if (RouteData.Values.Count > 0)
            {
                if (RouteData.Values["Event"] != null)
                {
                DataTable dtsetting = Portal.TbPublic.SelectAll(null, null, null, null, "ReserveBelit", true);

                if (dtsetting.Rows.Count > 0)
                {
                    Int16 Type = Convert.ToInt16(dtsetting.Rows[0]["Value"].ToString());

                    switch (Type)
                    {
                        case 1:
                            Module_ReserveBelit_V1 Module_ReserveBelit_V1 = (Module_ReserveBelit_V1)Page.LoadControl("~/Module/ReserveBelit_V1.ascx");

                            Module_ReserveBelit_V1.EventId = Convert.ToInt32(RouteData.Values["Event"]);
                            Module_ReserveBelit_V1.EventDayId = Function.GetIntegerValue(RouteData.Values["Evd"]);

                            PlcData.Controls.Add(Module_ReserveBelit_V1);
                            if (!IsPostBack)
                                Module_ReserveBelit_V1.DataBind();
                            break;
                        case 2:

                            Module_ReserveBelit_V2 Module_ReserveBelit_V2 = (Module_ReserveBelit_V2)Page.LoadControl("~/Module/ReserveBelit_V2.ascx");
                            Module_ReserveBelit_V2.EventId = Convert.ToInt32(RouteData.Values["Event"]);
                            Module_ReserveBelit_V2.EventDayId = Function.GetIntegerValue(RouteData.Values["Evd"]);

                            PlcData.Controls.Add(Module_ReserveBelit_V2);
                            if (!IsPostBack)
                                Module_ReserveBelit_V2.DataBind();
                            break;

                        case 3:

                            Module_ReserveBelit_V3 Module_ReserveBelit_V3 = (Module_ReserveBelit_V3)Page.LoadControl("~/Module/ReserveBelit_V3.ascx");
                            Module_ReserveBelit_V3.EventId = Convert.ToInt32(RouteData.Values["Event"]);
                            Module_ReserveBelit_V3.EventDayId = Function.GetIntegerValue(RouteData.Values["Evd"]);
                            PlcData.Controls.Add(Module_ReserveBelit_V3);
                            if (!IsPostBack)
                                Module_ReserveBelit_V3.DataBind();
                            break;

                        case 4:

                            Module_ReserveBelit_9891 Module_ReserveBelit_9891 = (Module_ReserveBelit_9891)Page.LoadControl("~/Module/ReserveBelit_9891.ascx");
                            Module_ReserveBelit_9891.EventId = Convert.ToInt32(RouteData.Values["Event"]);
                            Module_ReserveBelit_9891.EventDayId = Function.GetIntegerValue(RouteData.Values["Evd"]);
                            PlcData.Controls.Add(Module_ReserveBelit_9891);
                            if (!IsPostBack)
                                Module_ReserveBelit_9891.DataBind();
                            break;

                        case 5:

                            Module_ReserveBelit_V4 ReserveBelit_V4 = (Module_ReserveBelit_V4)Page.LoadControl("~/Module/ReserveBelit_V4.ascx");
                            ReserveBelit_V4.EventId = Convert.ToInt32(RouteData.Values["Event"]);
                            ReserveBelit_V4.EventDayId = Function.GetIntegerValue(RouteData.Values["Evd"]);
                            PlcData.Controls.Add(ReserveBelit_V4);
                            if (!IsPostBack)
                                ReserveBelit_V4.DataBind();
                            break;

                        case 6:
                                Module_ReserveBelit_V5 ReserveBelit_V5 = (Module_ReserveBelit_V5)Page.LoadControl("~/Module/ReserveBelit_V5.ascx");
                                ReserveBelit_V5.EventId = Convert.ToInt32(RouteData.Values["Event"]);
                                ReserveBelit_V5.EventDayId = Function.GetIntegerValue(RouteData.Values["Evd"]);
                                PlcData.Controls.Add(ReserveBelit_V5);
                                if (!IsPostBack)
                                    ReserveBelit_V5.DataBind();
                            
                            break;


                    }


                }

     



                    //   ReserveBelit_V1.DataBind();



                    // .. ReserveBelit_V2.DataBind();


                }

            }


        if (!IsPostBack)
        {
        }
    }
}
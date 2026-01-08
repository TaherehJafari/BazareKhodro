using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class EventPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
       
        if (!IsPostBack)
        {
            if (this.Master.FindControl("Panelmain")!=null)
                      this.Master.FindControl("Panelmain").Visible = false;
            if(this.Master.FindControl("PanelRightMenu")!=null)
                 this.Master.FindControl("PanelRightMenu").Visible = true;
            int EventId = 0;
             if (RouteData.Values.Count > 0)
            {
                if (RouteData.Values["Event"] != null)
                {
     
                    EventId = Convert.ToInt32(RouteData.Values["Event"]);
                    DataRow dt = Portal.Event.SelectRowByField(EventId);
                    if (dt != null)
                    {
                        switch (Convert.ToInt16(dt["HowToDisplay"]))
                        {
                            case 2:
                                Module_CinemaSans Module_CinemaSans = (Module_CinemaSans)Page.LoadControl("~/Module/CinemaSans.ascx");
                                Module_CinemaSans.EventId = EventId;
                                Module_CinemaSans.DataBind();
                                plcCinema.Controls.Add(Module_CinemaSans);
                                break;

                            case 3:

                                Module_Concert_Pool Module_Concert_Pool = (Module_Concert_Pool)Page.LoadControl("~/Module/Concert_Pool.ascx");
                                Module_Concert_Pool.EventId = EventId;
                                Module_Concert_Pool.DataBind();
                                plcCinema.Controls.Add(Module_Concert_Pool);
                                break;
                            case 4:

                                Module_Concert_PoolV2 Module_Concert_PoolV2 = (Module_Concert_PoolV2)Page.LoadControl("~/Module/Concert_PoolV2.ascx");
                                Module_Concert_PoolV2.EventId = EventId;
                                Module_Concert_PoolV2.DataBind();
                                plcCinema.Controls.Add(Module_Concert_PoolV2);
                                break;
                            case 5:

                                Module_Onlinetheater Module_Onlinetheater = (Module_Onlinetheater)Page.LoadControl("~/Module/Onlinetheater.ascx");
                                Module_Onlinetheater.EventId = EventId;
                                Module_Onlinetheater.DataBind();
                                plcCinema.Controls.Add(Module_Onlinetheater);
                                break;

                            case 6:
                                string date = "";
                                if (RouteData.Values["Evd"] != null)
                                     date = RouteData.Values["Evd"].ToString();
                              
                                if (date.Contains("-"))
                                {
                                        Response.Cookies["RefererBackSansListCookie"].Value = date;
                                        Response.Cookies["RefererBackSansListCookie"].Expires = DateTime.Now.AddDays(1); // add expiry time
                                    
                                }
                                Module_CinemaTemp Module_cinema = (Module_CinemaTemp)Page.LoadControl("~/Module/CinemaTemp.ascx");
                                Module_cinema.EventId = EventId;
                                Module_cinema.EventDayDate = date;
                                Module_cinema.DataBind();
                                plcCinema.Controls.Add(Module_cinema);
                                break;

                        } 
                    }
                    
                }


            }
           
        }
    }
    public static HttpRequest GetHttpRequest()
    {
        return HttpContext.Current.Request;
    }

}
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class ListConcert : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            int? cat = null;
            string CatName = "";
            //string EventName = "";
            DataTable dtsetting = null;
            Page.Title = Resources.Resource.EventList;

            if (RouteData.Values.Count > 0)
            {
                if (RouteData.Values["EventCatId"] != null && RouteData.Values["EventCatId"].ToString().Length > 0 && RouteData.Values["EventCatId"].ToString()!="0")
                {
                    cat = Convert.ToInt32(RouteData.Values["EventCatId"]);
                    dtsetting = EventCategory.SelectRow(Int32.Parse(RouteData.Values["EventCatId"].ToString()));
                    CatName = dtsetting.Rows[0]["Title"].ToString();


                }
                else if (Request.QueryString["EventName"] != null && Request.QueryString["EventName"].ToString().Length > 0)
                {

                    //EventName = RouteData.Values["EventName"].ToString();



                }
                else
                    dtsetting = Portal.TbPublic.SelectAll(null, null, null, null, "ConcertRegister", true);
            }
            else
            {
                dtsetting = Portal.TbPublic.SelectAll(null, null, null, null, "ConcertRegister", true);
               
            }


            if (dtsetting.Rows.Count > 0)
            {
                int Type = Convert.ToInt32(dtsetting.Rows[0]["Value"].ToString());
               

                switch (Type)
                {
                    case 1:
                        Module_Concert_Event_ByCat concert_Event_ByCat = (Module_Concert_Event_ByCat)Page.LoadControl("~/Module/Concert_Event_ByCat.ascx");
                        concert_Event_ByCat.CategoryId = cat;
                        if (Request.Cookies["SearchParam"] != null)
                        {
                            string EventName = Request.Cookies["SearchParam"]["EventName"].ToString();
                            //string HallId = Request.Cookies["SearchParam"]["HallId"].ToString();
                            string SubCityId = Request.Cookies["SearchParam"]["SubCityId"].ToString();

                            string CatId = Request.Cookies["SearchParam"]["CatId"].ToString();

                            concert_Event_ByCat.EventName = EventName;
                            if (SubCityId.Length > 0)
                            {
                                concert_Event_ByCat.SubCityId = Int32.Parse(SubCityId);
                                concert_Event_ByCat.ShowCity = true;
                            }
                            
                           // if (HallId.Length > 0)
                            //    concert_Event_ByCat.HallId = Int32.Parse(HallId);
                            if (CatId.Length > 0)
                                concert_Event_ByCat.CategoryId = Int32.Parse(CatId);
                        }
                        concert_Event_ByCat.DataBind();
                        Response.Cookies["SearchParam"].Expires = DateTime.Now.AddDays(-1);
                        PlcEvent.Controls.Add(concert_Event_ByCat);
                        break;

                    case 2:
                        Module_Concert_Event concert_Event = (Module_Concert_Event)Page.LoadControl("~/Module/Concert_Event.ascx");
                        concert_Event.CategoryId = cat;
                        concert_Event.CategoryName = CatName;
                        concert_Event.ShowCommingSoon = true;
                        if (Request.Cookies["SearchParam"] != null)
                        {
                            string EventName = Request.Cookies["SearchParam"]["EventName"].ToString();
                            //string HallId = Request.Cookies["SearchParam"]["HallId"].ToString();
                            string SubCityId = Request.Cookies["SearchParam"]["SubCityId"].ToString();

                            string CatId = Request.Cookies["SearchParam"]["CatId"].ToString();
                            concert_Event.EventName = EventName;
                            if (SubCityId.Length > 0)
                            {
                                concert_Event.SubCityId = Int32.Parse(SubCityId);
                                concert_Event.ShowCity = true;
                            }
                            if(CatId.Length>0)
                            concert_Event.CategoryId= Int32.Parse(CatId);
                        }
                        concert_Event.DataBind();
                        Response.Cookies["SearchParam"].Expires = DateTime.Now.AddDays(-1);
                        PlcEvent.Controls.Add(concert_Event);
               
                        break;
                    case 3:
                        Module_ConcertEventWithEventDay concertEventWithEventDay = (Module_ConcertEventWithEventDay)Page.LoadControl("~/Module/ConcertEventWithEventDay.ascx");
                        concertEventWithEventDay.CategoryId = cat;
                        concertEventWithEventDay.CategoryName = CatName;
                        if (Request.Cookies["SearchParam"] != null)
                        {
                            string EventName = Request.Cookies["SearchParam"]["EventName"].ToString();
                            //string HallId = Request.Cookies["SearchParam"]["HallId"].ToString();
                            //if (HallId.Length > 0)
                            //    concertEventWithEventDay.HallId = Int32.Parse(HallId);
                            string SubCityId = Request.Cookies["SearchParam"]["SubCityId"].ToString();
                            if (SubCityId.Length > 0)
                            {
                                concertEventWithEventDay.SubCityId = Int32.Parse(SubCityId);
                                concertEventWithEventDay.ShowCity = true;
                            }

                            string CatId = Request.Cookies["SearchParam"]["CatId"].ToString();
                            concertEventWithEventDay.EventName = EventName;
                            if (CatId.Length > 0)
                                concertEventWithEventDay.CategoryId = Int32.Parse(CatId);
                        }
                        concertEventWithEventDay.DataBind();
                        Response.Cookies["SearchParam"].Expires = DateTime.Now.AddDays(-1);
                        PlcEvent.Controls.Add(concertEventWithEventDay);
               

                        break;

                    case 4:
                        Module_Concert_Event_EventDay concert_Event_EventDay = (Module_Concert_Event_EventDay)Page.LoadControl("~/Module/Concert_Event_EventDay.ascx");
                        concert_Event_EventDay.CategoryId = cat;
                        concert_Event_EventDay.CategoryName = CatName;
                        if (Request.Cookies["SearchParam"] != null)
                        {
                            string EventName = Request.Cookies["SearchParam"]["EventName"].ToString();
                            string CatId = Request.Cookies["SearchParam"]["CatId"].ToString();
                            concert_Event_EventDay.EventName = EventName;
                            // string HallId = Request.Cookies["SearchParam"]["HallId"].ToString();
                            //if (HallId.Length > 0)
                            //  concert_Event_EventDay.HallId = Int32.Parse(HallId);
                            string SubCityId = Request.Cookies["SearchParam"]["SubCityId"].ToString();
                            if (SubCityId.Length > 0)
                            {
                                concert_Event_EventDay.SubCityId = Int32.Parse(SubCityId);
                                concert_Event_EventDay.ShowCity = true;
                            }

                            if (CatId.Length > 0)
                                concert_Event_EventDay.CategoryId = Int32.Parse(CatId);
                        }
                        concert_Event_EventDay.DataBind();
                        Response.Cookies["SearchParam"].Expires = DateTime.Now.AddDays(-1);
                        PlcEvent.Controls.Add(concert_Event_EventDay);


                        break;


                    case 5:
                        Module_Concert_Event_TicketRate Module_Concert_Event_TicketRate = (Module_Concert_Event_TicketRate)Page.LoadControl("~/Module/Concert_Event_TicketRate.ascx");
                        Module_Concert_Event_TicketRate.CategoryId = cat;
                        Module_Concert_Event_TicketRate.CategoryName = CatName;
                        if (Request.Cookies["SearchParam"] != null)
                        {
                            string EventName = Request.Cookies["SearchParam"]["EventName"].ToString();
                            string CatId = Request.Cookies["SearchParam"]["CatId"].ToString();
                            Module_Concert_Event_TicketRate.EventName = EventName;
                            //string HallId = Request.Cookies["SearchParam"]["HallId"].ToString();
                            //if (HallId.Length > 0)
                            //  Module_Concert_Event_TicketRate.HallId = Int32.Parse(HallId);
                            string SubCityId = Request.Cookies["SearchParam"]["SubCityId"].ToString();
                            if (SubCityId.Length > 0)
                            {
                                Module_Concert_Event_TicketRate.SubCityId = Int32.Parse(SubCityId);
                                Module_Concert_Event_TicketRate.ShowCity = true;
                            }
                            if (CatId.Length > 0)
                                Module_Concert_Event_TicketRate.CategoryId = Int32.Parse(CatId);
                        }
                        Module_Concert_Event_TicketRate.DataBind();
                        Response.Cookies["SearchParam"].Expires = DateTime.Now.AddDays(-1);
                        PlcEvent.Controls.Add(Module_Concert_Event_TicketRate);


                        break;

                    case 6:
                        Module_Concert_Event_TicketRate_TopImage Module_Concert_Event_TicketRate_TopImage = (Module_Concert_Event_TicketRate_TopImage)Page.LoadControl("~/Module/Concert_Event_TicketRate_TopImage.ascx");
                        Module_Concert_Event_TicketRate_TopImage.CategoryId = cat;
                        Module_Concert_Event_TicketRate_TopImage.CategoryName = CatName;
                        if (Request.Cookies["SearchParam"] != null)
                        {
                            string EventName = Request.Cookies["SearchParam"]["EventName"].ToString();
                            string CatId = Request.Cookies["SearchParam"]["CatId"].ToString();
                            Module_Concert_Event_TicketRate_TopImage.EventName = EventName;
                            //  string HallId = Request.Cookies["SearchParam"]["HallId"].ToString();
                            //if (HallId.Length > 0)
                            // Module_Concert_Event_TicketRate_TopImage.HallId = Int32.Parse(HallId);
                            string SubCityId = Request.Cookies["SearchParam"]["SubCityId"].ToString();
                            if (SubCityId.Length > 0)
                            {
                                Module_Concert_Event_TicketRate_TopImage.SubCityId = Int32.Parse(SubCityId);
                                Module_Concert_Event_TicketRate_TopImage.ShowCity = true;
                            }

                            if (CatId.Length > 0)
                                Module_Concert_Event_TicketRate_TopImage.CategoryId = Int32.Parse(CatId);
                        }
                        Module_Concert_Event_TicketRate_TopImage.DataBind();
                        Response.Cookies["SearchParam"].Expires = DateTime.Now.AddDays(-1);
                        PlcEvent.Controls.Add(Module_Concert_Event_TicketRate_TopImage);
                        
                        break;

                    case 7:

                        Module_ConcertEventShareItem Module_ConcertEventShareItem = (Module_ConcertEventShareItem)Page.LoadControl("~/Module/ConcertEventShareItem.ascx");
                        Module_ConcertEventShareItem.CategoryId = cat;
                        Module_ConcertEventShareItem.CategoryName = CatName;
                        Module_ConcertEventShareItem.ShowCity = true;
                        if (Request.Cookies["SearchParam"] != null)
                        {
                            string EventName = Request.Cookies["SearchParam"]["EventName"].ToString();
                           string CatId = Request.Cookies["SearchParam"]["CatId"].ToString();
                            Module_ConcertEventShareItem.EventName = EventName;
                            //string HallId = Request.Cookies["SearchParam"]["HallId"].ToString();
                            //if (HallId.Length > 0)
                            //    Module_ConcertEventShareItem.HallId = Int32.Parse(HallId);
                            string SubCityId = Request.Cookies["SearchParam"]["SubCityId"].ToString();
                            if (SubCityId.Length > 0)
                            {
                                Module_ConcertEventShareItem.SubCityId = Int32.Parse(SubCityId);
                                
                            }

                            if (CatId.Length > 0)
                                Module_ConcertEventShareItem.CategoryId = Int32.Parse(CatId);
                        }
                        Module_ConcertEventShareItem.DataBind();
                        Response.Cookies["SearchParam"].Expires = DateTime.Now.AddDays(-1);
                        PlcEvent.Controls.Add(Module_ConcertEventShareItem);


                        break;

                    case 8:

                        ConcertEventWithEventDayWithCat ConcertEventWithEventDayWithCat = (ConcertEventWithEventDayWithCat)Page.LoadControl("~/Module/ConcertEventWithEventDayWithCat.ascx");
                        ConcertEventWithEventDayWithCat.CategoryId = cat;
                        ConcertEventWithEventDayWithCat.CategoryName = CatName;
                        if (Request.Cookies["SearchParam"] != null)
                        {
                            string EventName = Request.Cookies["SearchParam"]["EventName"].ToString();
                            string CatId = Request.Cookies["SearchParam"]["CatId"].ToString();
                            ConcertEventWithEventDayWithCat.EventName = EventName;
                            //string HallId = Request.Cookies["SearchParam"]["HallId"].ToString();
                            //if (HallId.Length > 0)
                            //    ConcertEventWithEventDayWithCat.HallId = Int32.Parse(HallId);

                            string SubCityId = Request.Cookies["SearchParam"]["SubCityId"].ToString();
                            if (SubCityId.Length > 0)
                            {
                                ConcertEventWithEventDayWithCat.SubCityId = Int32.Parse(SubCityId);
                                ConcertEventWithEventDayWithCat.ShowCity = true;
                            }
                            if (CatId.Length > 0)
                                ConcertEventWithEventDayWithCat.CategoryId = Int32.Parse(CatId);
                        }
                        ConcertEventWithEventDayWithCat.showEventDayCat = true;
                        ConcertEventWithEventDayWithCat.DataBind();
                        Response.Cookies["SearchParam"].Expires = DateTime.Now.AddDays(-1);
                        PlcEvent.Controls.Add(ConcertEventWithEventDayWithCat);


                        break;

                    case 9:


                        Module_ConcertEventRow Module_ConcertEventRow = (Module_ConcertEventRow)Page.LoadControl("~/Module/ConcertEventRow.ascx");
                        Module_ConcertEventRow.CategoryId = cat;
                        Module_ConcertEventRow.CategoryName = CatName;
                        Module_ConcertEventRow.ShowCity = true;
                        if (Request.Cookies["SearchParam"] != null)
                        {
                            string EventName = Request.Cookies["SearchParam"]["EventName"].ToString();
                           string CatId = Request.Cookies["SearchParam"]["CatId"].ToString();
                            Module_ConcertEventRow.EventName = EventName;
                            //  string HallId = Request.Cookies["SearchParam"]["HallId"].ToString();
                            //if (HallId.Length > 0)
                            //  Module_ConcertEventRow.HallId = Int32.Parse(HallId);
                            string SubCityId = Request.Cookies["SearchParam"]["SubCityId"].ToString();
                            if (SubCityId.Length > 0)
                            {
                                Module_ConcertEventRow.SubCityId = Int32.Parse(SubCityId);
                               
                            }

                            if (CatId.Length > 0)
                                Module_ConcertEventRow.CategoryId = Int32.Parse(CatId);
                        }
                        Module_ConcertEventRow.DataBind();
                        Response.Cookies["SearchParam"].Expires = DateTime.Now.AddDays(-1);
                        PlcEvent.Controls.Add(Module_ConcertEventRow);

                        break;

                    case 10:


                        Module_Concert_Event_v2 Module_Concert_Event_v2 = (Module_Concert_Event_v2)Page.LoadControl("~/Module/Concert_Event_v2.ascx");
                        Module_Concert_Event_v2.CategoryId = cat;
                        Module_Concert_Event_v2.CategoryName = CatName;
                        Module_Concert_Event_v2.ShowCity = true;
                       // Module_Concert_Event_v2.EventName = EventName;
                        if (Request.Cookies["SearchParam"] != null )
                        {
                            if (Request.Cookies["SearchParam"]["EventName"] != null)
                            {
                                string EventName = System.Web.HttpUtility.UrlDecode(Request.Cookies["SearchParam"]["EventName"].ToString());
                                Module_Concert_Event_v2.EventName = EventName;
                               
                            }
                            if (Request.Cookies["SearchParam"]["SubCityId"]!=null)
                            {
                                string SubCityId = Request.Cookies["SearchParam"]["SubCityId"].ToString();
                                if (SubCityId.Length > 0)
                                {
                                    
                                    Module_Concert_Event_v2.SubCityId = Int32.Parse(SubCityId);

                                }
                            }
                            if (Request.Cookies["SearchParam"]["CatId"]!=null)
                            {
                                string CatId = Request.Cookies["SearchParam"]["CatId"].ToString();
                                if (CatId.Length > 0)
                                    Module_Concert_Event_v2.CategoryId = Int32.Parse(CatId);
                            }
                        }
                        Module_Concert_Event_v2.DataBind();
                        Response.Cookies["SearchParam"].Expires = DateTime.Now.AddDays(-1);
                        PlcEvent.Controls.Add(Module_Concert_Event_v2);

                        break;

                }



            }

        }
    }
}
    

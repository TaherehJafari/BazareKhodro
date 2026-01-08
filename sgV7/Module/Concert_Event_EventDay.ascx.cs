using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

using System.Text.RegularExpressions;
using System.Data;
using System.Web.UI.HtmlControls;

public partial class Module_Concert_Event_EventDay : System.Web.UI.UserControl
{//نمایش لسیت برنامه ها به صورت ستونی با لیست سانس ها
    DataTable dt = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if ((CategoryName != null) && (CategoryName.Length > 0))
            ListTitle.Text = " لیست " + CategoryName.ToString();
        else
            ListTitle.Text = "لیست برنامه ها";
        int? AdminId = null;
        if (Session["Admin"] != null)
            AdminId = Function.GetIntegerValue(Session["Admin"].ToString());
         dt = Event.SelectAllClient(IsCoomingSong, ShowMainPage, Top, Start, false, false, false, CategoryId, true,BoxId, ((ShowCity != null) ? ShowCity : false), false,EventName,HallId,null, (SubCityId != null) ? SubCityId : null);
        if (dt.Rows.Count > 0)
        {
            var resultbyTimePrice =
                dt.AsEnumerable().Select(p => new
                {
                    EventId = p.Field<int>("EventId"),
                    EventName = p.Field<string>("EventName"),
                    Image = p.Field<string>("Image"),
                    Name = p.Field<string>("Name"),
                    SellStartDate = p.Field<DateTime>("SellStartDate"),
                    SellStartTime = p.Field<string>("SellStartTime"),
                    Number=p.Field<int>("Number"),
                    IsSoldOut = p.Field<bool>("IsSoldOut"),
                    IsActive = p.Field<bool>("IsActive"),
                })


                    .Select(p => new { EventId = p.EventId, Name = p.Name, EventName = p.EventName, Image = p.Image, SellStartDate = p.SellStartDate, SellStartTime = p.SellStartTime, IsSoldOut = p.IsSoldOut, IsActiveEvent = p.IsActive,Number=p.Number })
                    .ToList().OrderBy(y => y.Number).Distinct();
            DataTable dt2 = Helper.LINQToDataTable(resultbyTimePrice);

            RpEvents.DataSource = dt2;
            RpEvents.DataBind();
        }
      
     
    }
    protected void RpEvents_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

        if (e.Item.ItemType == ListItemType.Footer)
        {

            if (RpEvents != null && RpEvents.Items.Count < 1)
            {

                // Show the Error Label (if no data is present).
                Label lblErrorMsg = e.Item.FindControl("lblErrorMsg") as Label;
                if (lblErrorMsg != null)
                {
                    lblErrorMsg.Visible = true;
                }

            }

        }


    }

    protected void RpEvents_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {


            if (e.Item.DataItem != null)
            {


                Label LblComingSoon = (Label)e.Item.FindControl("LblComingSoon");
                System.Web.UI.WebControls.Image Image = (System.Web.UI.WebControls.Image)e.Item.FindControl("ImgSoldOut");

                DateTime SartDate = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "SellStartDate"));

                string StartTime = DataBinder.Eval(e.Item.DataItem, "SellStartTime").ToString();
                bool IsActive = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsActiveEvent").ToString());
                bool IsSoldOut = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsSoldOut").ToString());

                int ComingSon = Helper.CheckTime(SartDate, StartTime);

                if (ComingSon == 1)
                    LblComingSoon.Visible = true;
                else
                    if (IsSoldOut == true)
                        Image.Visible = true;

                HtmlGenericControl divEvent = e.Item.FindControl("divEvent") as HtmlGenericControl;
                divEvent.Attributes["class"] = "col-md-" + ColumCss.ToString() + " col-sm-4 col-xs-6 concertEvent f-13";

                Repeater rptEventday = e.Item.FindControl("rptEventDay") as Repeater;
                var result =
               dt.AsEnumerable().Select(p => new
               {
                   EventId = p.Field<int>("EventId"),
                   EventDayId = p.Field<int?>("EventDayId"),
                   shamsidate = p.Field<String>("EventDayShamsiDate"),
                   EventDayDate = p.Field<DateTime?>("EventDayDate"),
                   EndEventDayDate = p.Field<DateTime?>("EndEventDayDate"),
                   EventDayEndTime = p.Field<String>("EventDayEndTime"),
                   Time = p.Field<String>("EventDayStartTime"),
                   EndTime = p.Field<String>("EventDayEndTime"),
                   ComingSon = ComingSon,
                   IsSoldOut = p.Field<bool?>("EventDayIsSoldOut"),
                   IsActive = p.Field<bool?>("IsActive"),
                   ShowExpireEventDay = p.Field<bool?>("ShowExpireEventDay"),
                   EventDayIsActive = p.Field<bool?>("EventDayIsActive"),
                             Discount = p.Field<int?>("Discount")
               })
                   .Select(p => new { shamsidate = p.shamsidate, EventDayDate = p.EventDayDate, ShowExpireEventDay = p.ShowExpireEventDay, EndTime = p.EndTime, Time = p.Time, EventId = p.EventId, EventDayId = p.EventDayId, ComingSon = p.ComingSon, IsSoldOut = p.IsSoldOut, IsActive = p.IsActive, EventDayIsActive = p.EventDayIsActive, Discount=p.Discount, EndEventDayDate = p.EndEventDayDate, EventDayEndTime=p.EventDayEndTime })
                   .Where(p => (p.EventId == Int32.Parse(DataBinder.Eval(e.Item.DataItem, "EventId").ToString()) && (p.EventDayId != null))

                   )
                   .ToList().OrderByDescending(p => p.EventDayDate);
                if (result.Count() > 0)
                {
                    DataTable dt2 = Helper.LINQToDataTable(result);
                    if (dt2.Rows.Count > 0)
                    {
                        rptEventday.DataSource = dt2;
                        rptEventday.DataBind();
                    }
                }

            }
        }





    }




    public int? BoxId { get; set; }
    public int? Top { get; set; }
    public int? Start { get; set; }
    public bool? ShowMainPage { get; set; }
    public bool? IsCoomingSong { get; set; }

    public int? CategoryId { get; set; }
    public string CategoryName { get; set; }
    public string EventName { get; set; }
    public int? HallId { get; set; }
    public int? SubCityId { get; set; }
    public bool? ShowCity { get; set; }

    private Int16 columcount = 4;
    public Int16 ColumCount
    {
        get
        {
            return columcount;
        }
        set
        {
            columcount = value;
        }
    }

    private Int16 columcss = 3;
    public Int16 ColumCss
    {
        get
        {
            return columcss;
        }
        set
        {
            columcss = value;
        }
    }
    protected void rptEventDay_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {

         

            HtmlGenericControl spnSans = e.Item.FindControl("spnSans") as HtmlGenericControl;
            DateTime EndDate = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "EventDayDate"));

            //string StartTime = DataBinder.Eval(e.Item.DataItem, "Time").ToString();
            string EndTime = DataBinder.Eval(e.Item.DataItem, "EndTime").ToString();

            DateTime EndDateEnd = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "EndEventDayDate"));
                        
            string EndTimeEnd = DataBinder.Eval(e.Item.DataItem, "EventDayEndTime").ToString();

            int FinishTime1 = Helper.CheckTime(EndDate, EndTime);
            int FinishTime2 = Helper.CheckTime(EndDateEnd, EndTimeEnd);

            if (FinishTime1 == -1 && FinishTime2==-1)
                if (!Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "ShowExpireEventDay")))
                    spnSans.Visible = false;

            bool EventDayIsActive = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "EventDayIsActive").ToString());

            bool IsActive = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsActive").ToString());
     

            HyperLink hyplinkEventDay = (HyperLink)e.Item.FindControl("hyplinkEventDay");

            Label LblActive = (Label)e.Item.FindControl("LblActive");
            Label lblEventDayName = (Label)e.Item.FindControl("lblEventDayName");

              bool IsSoldOut = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsSoldOut").ToString());

              lblEventDayName.Text =  DataBinder.Eval(e.Item.DataItem, "shamsidate").ToString() + " ساعت  " + DataBinder.Eval(e.Item.DataItem, "Time").ToString();


            Label lbloff = (Label)e.Item.FindControl("lblOff");
            if (DataBinder.Eval(e.Item.DataItem, "Discount").ToString() != "")
            {
                lbloff.Text = "%" + DataBinder.Eval(e.Item.DataItem, "Discount").ToString() + " تخفیف";
                lbloff.Visible = true;
            }
            else
                lbloff.Visible = false;
            if (IsSoldOut == true)
          {

              lblEventDayName.Text = lblEventDayName.Text + Environment.NewLine + " (بلیت تمام شد)";

              hyplinkEventDay.CssClass = "sans-off";
          }
          else
              if (FinishTime1 == -1 && FinishTime2 == -1)
              {
    
                  hyplinkEventDay.CssClass = "sans-off";

              }
              else
                  if (EventDayIsActive == false || IsActive == false)
                  {
              
                      hyplinkEventDay.CssClass = "sans-off";

                  }
                  else
                  {
                      hyplinkEventDay.CssClass = "sans";
                      hyplinkEventDay.NavigateUrl = "~/Concert/" + DataBinder.Eval(e.Item.DataItem, "EventId").ToString() + "/" + DataBinder.Eval(e.Item.DataItem, "EventDayId").ToString();
                   }





        }
    }
}
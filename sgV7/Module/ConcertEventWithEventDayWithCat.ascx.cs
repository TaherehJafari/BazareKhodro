using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;

public partial class ConcertEventWithEventDayWithCat : System.Web.UI.UserControl
{
    DataTable dt = null;
    //نمایش کنسرت ها به صورت سطری و به صورتی که در سمت راست اسم برنامه و در سمت چپ لیست سانس ها
    protected void Page_Load(object sender, EventArgs e)
    {
        if ((CategoryName != null) && (CategoryName.Length > 0))
            ListTitle.Text = " لیست " + CategoryName.ToString();
        else
            ListTitle.Text = "لیست برنامه ها";
        int? AdminId = null;
        if (Session["Admin"] != null)
            AdminId = Function.GetIntegerValue(Session["Admin"].ToString());
        dt = Event.SelectAllClient(IsCoomingSong, ShowMainPage, Top, Start, false, false, false, CategoryId, ((ShowCity != null) ? ShowCity : false), BoxId,true,true,EventName,HallId,null, (SubCityId != null) ? SubCityId : null);
        //if (dt.Rows.Count > 0)
       // {
            RpEvents.DataSource = dt;
            RpEvents.DataBind();
       // }
     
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





            HtmlGenericControl spanSoldOut = e.Item.FindControl("spanSoldOut") as HtmlGenericControl;

            HtmlGenericControl divcomingsoon = e.Item.FindControl("divcomingsoon") as HtmlGenericControl;

            DateTime SartDate = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "SellStartDate"));
            DateTime EndDate = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "SellEndDate"));

            string StartTime = DataBinder.Eval(e.Item.DataItem, "SellStartTime").ToString();
            string EndTime = DataBinder.Eval(e.Item.DataItem, "SelEndTime").ToString();
            //   bool IsActive = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsActiveEvent").ToString());
            bool IsSoldOut = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsSoldOut").ToString());

            int ComingSon = Helper.CheckTime(SartDate, StartTime);
         //   int ComingSon = Helper.CheckTime(SartDate, StartTime);
            int FinishTime = Helper.CheckTime(EndDate, EndTime);


            if (ComingSon == 1)
                divcomingsoon.Visible = true;
            else
                if (IsSoldOut == true)
                spanSoldOut.Visible = true;
            bool IsActive = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsActive").ToString());


            int EventId = Int32.Parse(DataBinder.Eval(e.Item.DataItem, "EventId").ToString());

           
            HtmlGenericControl divEvent = e.Item.FindControl("divEvent") as HtmlGenericControl;
            divEvent.Attributes["class"] = "col-md-" + ColumCss.ToString() + " col-sm-12 col-xs-12 concertEventDay thumbnail";

          

            HyperLink hfLink = (HyperLink)e.Item.FindControl("hfLink");
            if ((ComingSon == 1 || IsActive == false || (FinishTime == -1) || (IsSoldOut == true)))
            {


                hfLink.CssClass = "btn btn-sm btn-info mt-20 btn-buy-ticket disable-block";
            }
            else
            {

                hfLink.CssClass = "btn btn-sm btn-info mt-20 btn-buy-ticket";

                Int16 howtoDisplay = Int16.Parse(DataBinder.Eval(e.Item.DataItem, "HowToDisplay").ToString());
                switch (howtoDisplay)
                {
                    case 1:
                        hfLink.NavigateUrl = "~/Concert/" + DataBinder.Eval(e.Item.DataItem, "EventId").ToString();
                        break;
                    default:
                        hfLink.NavigateUrl = "~/Event/" + DataBinder.Eval(e.Item.DataItem, "EventId").ToString();
                        break;
                }


            }
            XmlDocument xmlDoc = new XmlDocument();
            Repeater rp = (Repeater)e.Item.FindControl("rptEventDayCat");

            if (DataBinder.Eval(e.Item.DataItem, "ParentEvent").ToString() != "")
            {
                xmlDoc.LoadXml(DataBinder.Eval(e.Item.DataItem, "ParentEvent").ToString());
                XmlNodeList nodes =
                 xmlDoc.SelectNodes("root/item");
                rp.DataSource = nodes;
                rp.DataBind();
            }
            else
            {

                rp.Visible = false;
            }

            //Repeater rptEventDayCat = e.Item.FindControl("rptEventDayCat") as Repeater;
            ////Label lblEventId= e.Item.FindControl("lblEventId") as Label;
            //DataTable dt= EventDayParent.SelectAll(null, null, new object[] {"EventId", EventId.ToString() });
            //DataTable dtinfo= dt.AsEnumerable().Distinct(System.Data.DataRowComparer.Default).ToList().CopyToDataTable();
            //rptEventDayCat.DataSource = dtinfo;
            //rptEventDayCat.DataBind();


        }





    }








    protected void rptEventDay_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {


          System.Web.UI.WebControls.Image img = (System.Web.UI.WebControls.Image)e.Item.FindControl("ImgTitle");

            if (((System.Xml.XmlNode)e.Item.DataItem).Attributes["Image"] != null)
            {
                img.ImageUrl = "~/Upload/Concert/Event/" + ((System.Xml.XmlNode)e.Item.DataItem).Attributes["Image"].Value;
            }
            else
                img.Visible = false;


            }
    }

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
    public bool? showEventDayCat { get; set; }
    public int? BoxId { get; set; }
    private Int16 columcount = 1;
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

    private Int16 columcss =12;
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
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Portal;
using System.Data;
using System.Globalization;

public partial class Module_ConcertEventRow : System.Web.UI.UserControl
{
    protected void Page_Init(object sender, EventArgs e)
    {
      

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        if ((CategoryName != null) && (CategoryName.Length > 0))
            ListTitle.Text = " لیست " + CategoryName.ToString();
        else
            ListTitle.Text = "لیست برنامه ها";

        int? AdminId = null;
        if (Session["Admin"] != null)
            AdminId = Function.GetIntegerValue(Session["Admin"].ToString());
        dt = Event.SelectAllClient(IsCoomingSong, ShowMainPage, Top, Start, true, true, null, CategoryId, null, BoxId, ((ShowCity != null) ? ShowCity : false), false,EventName,HallId,null, (SubCityId != null) ? SubCityId : null);
        if (dt.Rows.Count > 0)
        {

            RpEvents.DataSource = dt;
            RpEvents.DataBind();
        }

    }
    protected void RpEvents_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (e.Item.DataItem != null)
            {
                //PlaceHolder plcShareItem = (PlaceHolder)e.Item.FindControl("plcShareItem");
                //Module_ContentSharing Module_ContentSharing = (Module_ContentSharing)Page.LoadControl("~/Module/ContentSharing.ascx");
                //Module_ContentSharing.ShareInfo = DataBinder.Eval(e.Item.DataItem, "HowToDisplay").ToString()== "1" ? "/Concert/" + DataBinder.Eval(e.Item.DataItem, "EventId").ToString() : "/Event/" + DataBinder.Eval(e.Item.DataItem, "EventId").ToString();
                //Module_ContentSharing.IdItem = (e.Item.ItemIndex + 1).ToString();
                //Module_ContentSharing.DataBind();
                //plcShareItem.Controls.Add(Module_ContentSharing);


                System.Web.UI.WebControls.Image Imgcomming = (System.Web.UI.WebControls.Image)e.Item.FindControl("Imgcomming");
                System.Web.UI.WebControls.Image ImgSoldOut = (System.Web.UI.WebControls.Image)e.Item.FindControl("ImgSoldOut");
                //Label LblActive = (Label)e.Item.FindControl("LblActive");

                DateTime SartDate = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "SellStartDate"));
                DateTime EndDate = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "SellEndDate"));

                string StartTime = DataBinder.Eval(e.Item.DataItem, "SellStartTime").ToString();
                string EndTime = DataBinder.Eval(e.Item.DataItem, "SelEndTime").ToString();
                bool IsActive = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsActive").ToString());
                bool IsSoldOut = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsSoldOut").ToString());

                int ComingSon = Helper.CheckTime(SartDate, StartTime);
                int FinishTime = Helper.CheckTime(EndDate, EndTime);


                HtmlGenericControl divEvent = e.Item.FindControl("divEvent") as HtmlGenericControl;
                divEvent.Attributes["class"] = "col-md-" + ColumCss.ToString() + " col-sm-12 col-xs-12 concertEventRow";

                if (ComingSon == 1)
                    Imgcomming.Visible = true;
                else
                    if (IsSoldOut == true)
                    ImgSoldOut.Visible = true;
               // else
               //         if (FinishTime == -1)
               // {
               //     LblActive.Visible = true;
               //     LblActive.Text = "فروش این برنامه به پایان رسیده است";

               // }
               // else
               //if (IsActive == false)
               // {
               //     LblActive.Visible = true;
               //     LblActive.Text = "برنامه غیر فعال می باشد";

               // }

                HyperLink hfLink = (HyperLink)e.Item.FindControl("hfLink");
                if ((ComingSon == 1 || IsActive == false || (FinishTime == -1) || (IsSoldOut == true)))
                {


                    hfLink.CssClass = "disable-block";
                }
                else
                {

                    hfLink.CssClass = "moreDetailRow";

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
            




            }
        }
    }
    public int? Top { get; set; }
    public int? Start { get; set; }
    public bool? ShowMainPage { get; set; }
    public bool? IsCoomingSong { get; set; }
    public bool? IsSumeryDate { get; set; }
    public int? BoxId { get; set; }
    public int? CategoryId { get; set; }
    public string CategoryName { get; set; }

    public string EventName { get; set; }
    public int? HallId { get; set; }
    public int? SubCityId { get; set; }
    public bool? ShowCity { get; set; }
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

    private Int16 columcss = 12;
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
    protected void RpEvents_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        Label lbldate = (Label)e.Item.FindControl("lblDate");

       

        if (lbldate.Text.Length > 0)
        {
            Repeater rpdate = (Repeater)e.Item.FindControl("RpDate");
            String[] d = lbldate.Text.Split(',');
            //DateTime[] EventdayDate = d.Select(x => DateTime.Parse(x.ToString())).ToArray();
            PersianDateTime[] EventdayDate = d.Select(x => PersianDateTime.Parse(x.ToString())).ToArray();
            DataTable _myDataTable = new DataTable();
            _myDataTable.Columns.Add("DayName");
            _myDataTable.Columns.Add("Day");
            _myDataTable.Columns.Add("Mounth");
            _myDataTable.Columns.Add("Seprator");
            _myDataTable.Columns.Add("DayName2");
            _myDataTable.Columns.Add("Day2");
            _myDataTable.Columns.Add("Mounth2");
            String[] SansTime = ((System.Data.DataRowView)(e.Item.DataItem)).Row["AllTimesanse"].ToString().Split(',');
            if (SansTime.Length > 1)
            {
                PlaceHolder PlcTime = (PlaceHolder)e.Item.FindControl("PlcTime");
                PlcTime.Visible = false;
            }
            else
            {
                string dateTime = DateTime.ParseExact(((System.Data.DataRowView)(e.Item.DataItem)).Row["AllTimesanse"].ToString().Trim(), "H:mm",
                                        CultureInfo.InvariantCulture).AddHours(-1).ToString("HH:mm");

                Literal Literal = (Literal)e.Item.FindControl("ltenter");
                Literal.Text = dateTime;

                ////DateTime dateTime = DateTime.ParseExact((System.Data.DataRowView)(e.Item.DataItem)).Row["AllTimesanse"].ToString(), "HH:mm",
                ////                         CultureInfo.CurrentCulture);
                ////var dateTime = DateTime.ParseExact(((System.Data.DataRowView)(e.Item.DataItem)).Row["AllTimesanse"].ToString(), "HH:mm", null, System.Globalization.DateTimeStyles.None);

            }

            if (d.Length == 1)
            {
               

                DataRow row = _myDataTable.NewRow();
                // row[0] = EventdayDate[0].ToString("dddd");
                row[0] = EventdayDate[0].DayName;
                row[1] = Int32.Parse(EventdayDate[0].ToString("dd"));
                // row[2] = EventdayDate[0].ToString("MMM");
                row[2] = EventdayDate[0].MonthName;

                row[3] = "";
                row[4] = "";
                row[5] = "";
                row[6] = "";

                _myDataTable.Rows.Add(row);


            }
            else
            {


                //DateTime min = EventdayDate.Min();
                //DateTime Max = EventdayDate.Max();

                PersianDateTime min = EventdayDate[0];
                for (var i = 1; i < EventdayDate.Length; i++)
                    if (EventdayDate[i] < min)
                        min = EventdayDate[i];

                PersianDateTime Max = EventdayDate[0];
                for (var i = 1; i < EventdayDate.Length; i++)
                    if (EventdayDate[i] > Max)
                        Max = EventdayDate[i];


                //DataRow row = _myDataTable.NewRow();
                //row[0] = " از ";
                ////row[1]= min.ToString("dddd") +"  "+Convert.ToInt16(min.ToString("dd")).ToString() + " " + min.ToString("MMM");
                //row[1] = min.DayName + "  " + Convert.ToInt16(min.ToString("dd")).ToString() + " " + min.MonthName;
                //row[2] = " الی ";
                ////row[3] = Max.ToString("dddd") + "  " + Convert.ToInt16(Max.ToString("dd")).ToString() + " " + Max.ToString("MMM");
                //row[3] = Max.DayName + "  " + Convert.ToInt16(Max.ToString("dd")).ToString() + " " + Max.MonthName;

                //_myDataTable.Rows.Add(row);

                DataRow row = _myDataTable.NewRow();
                row[0] = min.DayName;
                //row[1]= min.ToString("dddd") +"  "+Convert.ToInt16(min.ToString("dd")).ToString() + " " + min.ToString("MMM");
                row[1] =  Convert.ToInt16(min.ToString("dd")).ToString() ;
                row[2] = min.MonthName;
                row[3] = "تا <hr/> ";
                //row[3] = Max.ToString("dddd") + "  " + Convert.ToInt16(Max.ToString("dd")).ToString() + " " + Max.ToString("MMM");
                row[4] = Max.DayName; 
                row[5] = Convert.ToInt16(Max.ToString("dd")).ToString();
                row[6] = Max.MonthName;
                _myDataTable.Rows.Add(row);


            }
            rpdate.DataSource = _myDataTable;
            rpdate.DataBind();
        }


    }
}
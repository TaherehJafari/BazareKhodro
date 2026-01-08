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

public partial class Module_Concert_ListHall : System.Web.UI.UserControl
{
    //لیست سالن های ورزشی
    protected void Page_Load(object sender, EventArgs e)
    {
       
        
        DataTable dt = null;

        if (HallType == null) //سالن ورزشی
        {
            ListTitle.Text = "مجموعه های ورزشی";
            dt = Hall.Hall_GetHallSports(Start, Top, new object[] { "IsActive", true, "BoxId", BoxId });
        }
        else if (HallType!=null && (HallType==3|| HallType == 5 || HallType == 6 || HallType == 7 || HallType==8))
        {
            if (HallType == 3)
                ListTitle.Text = "سالن های اجتماعات";

            else if (HallType == 5)
                ListTitle.Text = "بازدید از مکان های تاریخی";

            else if (HallType == 6)
                ListTitle.Text = "باغ های بانوان";

            else if (HallType == 7)
                ListTitle.Text = "میعاد شبانه";

            else if (HallType == 8)
                ListTitle.Text = "خانه خلاقیت";

            dt = Hall.Hall_GetHallSports(Start, Top, new object[] { "IsActive", true, "BoxId", BoxId, "HallType", HallType });
        }

        if (dt != null && dt.Rows.Count > 0)
        {
            RpHalls.DataSource = dt;
            RpHalls.DataBind();
        }

        
    }
    protected void RpHalls_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (e.Item.DataItem != null)
            {
                HyperLink hfLink = (HyperLink)e.Item.FindControl("hfLink");
                Label LblActive = (Label)e.Item.FindControl("lblActive");
                bool IsActive = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "isActive").ToString());
                if (IsActive == false)
                {
                    hfLink.CssClass = "disable-block";
                }
                else
                {
                    if (HallType == null) //سالن ورزشی
                        hfLink.NavigateUrl = "~/HallReserve/" + DataBinder.Eval(e.Item.DataItem, "HallId").ToString();

                    else if (HallType != null && HallType == 3)
                        hfLink.NavigateUrl = "~/ReserveConferenceHall/" + DataBinder.Eval(e.Item.DataItem, "HallId").ToString();

                    else if (HallType != null && HallType == 5)//مکان های دیدنی
                        hfLink.NavigateUrl = "~/ReservePlace/" + DataBinder.Eval(e.Item.DataItem, "HallId").ToString();

                    else if (HallType != null && HallType == 6)//باغ های بانوان
                        hfLink.NavigateUrl = "~/ReserveGarden/" + DataBinder.Eval(e.Item.DataItem, "HallId").ToString();

                    else if (HallType != null && HallType == 7)//میعاد شبانه
                        hfLink.NavigateUrl = "~/ReserveMead/" + DataBinder.Eval(e.Item.DataItem, "HallId").ToString();
                 
                    else if (HallType != null && HallType == 8)//خانه خلاقیت
                        hfLink.NavigateUrl = "~/ReserveCreativeHouse/" + DataBinder.Eval(e.Item.DataItem, "HallId").ToString();
                }
                HtmlGenericControl divHall = e.Item.FindControl("divHall") as HtmlGenericControl;
                divHall.Attributes["class"] = "col-md-" + ColumCss.ToString() + " col-sm-4 col-xs-6 f-13 concertListHall";
            }
        }
    }


    public int? Top { get; set; }
    public int? Start { get; set; }
    public bool? IsActive { get; set; }
    public int? BoxId { get; set; }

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

    public int? HallType { get; set; }


    protected void RpHalls_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        //if (e.CommandName == "Reseve")
        //{
        //    Response.Redirect("~/HallReserve/" + e.CommandArgument.ToString());


        //}
    }

    protected void RpHalls_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {

           
            Label lblHallId = (Label)e.Item.FindControl("lblHallId");
            PlaceHolder plcRating = (PlaceHolder)e.Item.FindControl("plcRating");
            Module_Rating Rating = (Module_Rating)Page.LoadControl("~/Module/Rating.ascx");
            Rating.TableId = Int32.Parse(lblHallId.Text);
            Rating.TableType = (Int16)Portal.EnumHelper.EnumTableType.Hall;
            Rating.IdPrefix = "id_";
            if (e.Item.ItemIndex == 0)
                Rating.CheckAddscript = true;
            else
                Rating.CheckAddscript = false;
            Rating.DataBind();
            plcRating.Controls.Add(Rating);





        }
    
}
}
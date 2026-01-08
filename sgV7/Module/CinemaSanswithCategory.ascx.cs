using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_CinemaSanswithCategory : System.Web.UI.UserControl
{
    private static DataSet ds = null;
   

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                ds = Event.SelectForCinema(EventId);
                RpPlace.DataSource = ds.Tables[0];
                RpPlace.DataBind();
               
                DataTable dt= Portal.Image.SelectAllClient(56, EventId, 8, null, null);
                if (dt.Rows.Count > 0)
                {
                    divCinemaGallery.Visible = true;
                    rpImage.DataSource = dt;
                    rpImage.DataBind();
                }
                else
                    divCinemaGallery.Visible = false;
            }

        }
        catch
        {

        }
    }
    public int EventId { get; set; }

    protected void RpPlace_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        Repeater RpDate = (Repeater)e.Item.FindControl("RpDate");
        Label lblPlaceId= (Label)e.Item.FindControl("lblPlaceId");
        DataTable dtinfo = ds.Tables[1];
        DataRow[] results = dtinfo.Select("PlacedId ="+lblPlaceId.Text);
        DataTable dt1 = new DataTable();
        dt1.Columns.Add("EventDayDate", typeof(DateTime));
        dt1.Columns.Add("PlacedId", typeof(int));
        foreach (DataRow dr in results)
        {
            dt1.Rows.Add(dr[0], dr[1]);
        }
        RpDate.DataSource = dt1;
        RpDate.DataBind();
        
    }

    protected void RpDate_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        Repeater RpSans = (Repeater)e.Item.FindControl("RpSans");
        Label lblPlaceId = (Label)e.Item.FindControl("lblPlaceId");
        Label lblDate = (Label)e.Item.FindControl("lblDate");
        System.Web.UI.WebControls.Image ImgSoldOut= (System.Web.UI.WebControls.Image)e.Item.FindControl("ImgSoldOut");


        DataTable dtinfo = ds.Tables[2];
        DataRow[] results = dtinfo.Select("PlacedId =" + lblPlaceId.Text+ "and EventDayDate='"+lblDate.Text+"'");
        DataTable dt1 = new DataTable();
        dt1.Columns.Add("EventDayId", typeof(int));
        dt1.Columns.Add("EventDayDate", typeof(DateTime));
        dt1.Columns.Add("EventDayStartTime", typeof(string));
        dt1.Columns.Add("HallId", typeof(int));
        dt1.Columns.Add("PlacecId", typeof(int));
        dt1.Columns.Add("HallName", typeof(string));
        dt1.Columns.Add("Price", typeof(string));
        dt1.Columns.Add("IsSoldOut", typeof(bool));
        dt1.Columns.Add("IsActive", typeof(bool));
        dt1.Columns.Add("EventId", typeof(int));

        foreach (DataRow dr in results)
        {
            dt1.Rows.Add(dr[0], dr[1], dr[2], dr[3], dr[4], dr[5], dr[6],dr[7],dr[8], dr[9]);
        }
        RpSans.DataSource = dt1;
        RpSans.DataBind();

    }

    
}
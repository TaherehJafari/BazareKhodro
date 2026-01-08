using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class Module_Concert_ReserveHall : System.Web.UI.UserControl
{
    private static DataSet ds = null;


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            //int Id = HallId;
            //ImageBanerConcert.FkId = Id;
            //ImageBanerConcert.DataBind();

            if (!IsPostBack)
            {
                //ImageBanerConcert.HallId = 2196;
                //ds = Event.SelectForCinema(HallId);

                // lblDes.Text = ds.Tables[4].Rows[0]["EventDes"].ToString();
                //  string hallId = ds.Tables[0].Rows[0]["HallId"].ToString();
               // string hallId = "2196";
                Module_Image Module_GallerySlid = (Module_Image)Page.LoadControl("~/Module/Image.ascx");
                Module_GallerySlid.FkId = HallId;
                Module_GallerySlid.PublicId = 62;
                Module_GallerySlid.DataBind();
                plcGallery.Controls.Add(Module_GallerySlid);

                //DataTable dt= Portal.Image.SelectAllClient(56, EventId, 8, null, null);
                //if (dt.Rows.Count > 0)
                //{
                //    divCinemaGallery.Visible = true;
                //    rpImage.DataSource = dt;
                //    rpImage.DataBind();
                //}
                //else
                //    divCinemaGallery.Visible = false;
            }

        }
        catch(Exception ex)
        {

        }
    }
    public int HallId { get; set; }

   
    private DataTable GetDataTable(DataRow[] Dr, DataTable Dt)
    {


        foreach (DataRow thisRow in Dr)
        {
            Dt.Rows.Add(thisRow.ItemArray);
        }
        Dt.AcceptChanges();
        return Dt;
    }

    protected string GetDateInfo(string date,bool GetDayName,bool GetDay,bool GetMouth)
    {

        DateTime d = Convert.ToDateTime(date);
        if(GetDayName)
        return d.ToString("dddd");
        else if(GetDay)
        return d.ToString("dd");
        else
            return d.ToString("MMM");

    }

    





   
}
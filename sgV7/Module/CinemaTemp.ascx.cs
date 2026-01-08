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

public partial class Module_CinemaTemp : System.Web.UI.UserControl
{


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            int Id = EventId;

            if (!IsPostBack)
            {
                DataSet ds = Event.SelectForCinema(EventId, new object[] { "EventDatDate", Function.ConvertToMiladi(EventDayDate.Replace("-", "/").Substring(0, 10)) });
                System.Web.UI.Page page = (System.Web.UI.Page)this.Page;
                MasterPage mp1 = (MasterPage)page.Master;
                System.Web.UI.WebControls.Image img = (System.Web.UI.WebControls.Image)mp1.FindControl("imgmaster");
                if (img != null)
                {
                    if (ds.Tables[4].Rows[0]["EventImage"].ToString() == "")
                    {
                        img.ImageUrl = "~/Themes/Admintheme/Image/concert-default.jpg";
                        EventImage2.ImageUrl = "~/Themes/Admintheme/Image/concert-default.jpg";
                    }
                    else
                    {
                        img.ImageUrl = "~/Upload/Image/Large/" + ds.Tables[4].Rows[0]["EventImage"].ToString();
                        EventImage2.ImageUrl = "~/Upload/Image/Large/" + ds.Tables[4].Rows[0]["EventImage"].ToString();

                    }
                }
                lblEventName.Text = ds.Tables[4].Rows[0]["EventName"].ToString();
                RpEventday.DataSource = ds.Tables[2];
                RpEventday.DataBind();
                //dsArtist = Artist.SelectForEvent(EventId);
                //rpArtistRole.DataSource = dsArtist.Tables[0];
                //rpArtistRole.DataBind();
                //DataTable dt = Portal.Image.SelectAllClient(56, EventId, 8, null, null);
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
        catch (Exception ex)
        {
            Response.Redirect("~/Temp233index.aspx");
        }
    }
    protected void RpEventday_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            bool IsActive = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsActive").ToString());
            bool IsSoldOut = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsSoldOut").ToString());
            System.Web.UI.WebControls.Image ImageSoldOut = (System.Web.UI.WebControls.Image)e.Item.FindControl("ImgSoldOut");
            LinkButton hfLink = (LinkButton)e.Item.FindControl("hfLink");
            Label LblActive = (Label)e.Item.FindControl("LblActive");
            if (IsSoldOut)
                ImageSoldOut.Visible = true;
            else
                ImageSoldOut.Visible = false;
            if (IsActive == false || IsSoldOut == true)
            {
                hfLink.CssClass = "select-sans disable-block";
                hfLink.Enabled = false;
            }
            else
            {
                hfLink.CssClass = "select-sans";
                hfLink.PostBackUrl = "~/Concert/" + DataBinder.Eval(e.Item.DataItem, "EventId").ToString()  + "/" + DataBinder.Eval(e.Item.DataItem, "EventDayId").ToString();
                
            }
            if (!IsActive)
            {
                LblActive.Attributes.Add("class", "endTime") ;
                LblActive.Text = "اتمام بلیت فروشی";//Resources.Resource.SalseFinish;
            }
            else

                LblActive.Attributes.Add("class", "endTime dispalynone");
        }
        else
            if (e.Item.ItemType == ListItemType.Footer)
        {
            if (RpEventday != null && RpEventday.Items.Count < 1)
            {
                Label lblErrorMsg = e.Item.FindControl("lblErrorMsg") as Label;
                if (lblErrorMsg != null)
                {
                    lblErrorMsg.Visible = true;
                    lblErrorMsg.Text = Resources.Resource.Norecords;
                }

            }

        }


    }
    public string ToRial(int value)
    {
        return value.ToString("#,0");
    }
    public int EventId { get; set; }
    public string EventDayDate { get; set; }

}
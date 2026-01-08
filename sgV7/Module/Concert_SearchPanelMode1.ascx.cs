using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Module_Concert_SearchPanelMode1 : System.Web.UI.UserControl
{
    //این مدل از ماژول جستجو از داخل جداول جستجو می کند و ربطی به پارامترهای جستجو ندارد
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            //drpPlace.DataSource = null;
            //drpPlace.DataBind();
            //drpPlace.DataSource = Hall.SelectAllByName();
            //drpPlace.DataTextField = "Name";
            //drpPlace.DataValueField = "HallId";
            //drpPlace.DataBind();
            //drpPlace.Items.Insert(0, new ListItem(Resources.Resource.Select, ""));
            drpPlace.DataSource = null;
            drpPlace.DataBind();
            drpPlace.DataSource = Event.SelectCityHasActiveEvent();
            drpPlace.DataTextField = "Name";
            drpPlace.DataValueField = "Id";
            drpPlace.DataBind();
            drpPlace.Items.Insert(0, new ListItem(Resources.Resource.Select, ""));

            DataTable dtCategory= EventCategory.SelectAllClient();
            drpCategory.DataSource = null;
            drpCategory.DataBind();
            drpCategory.DataSource = dtCategory;
            drpCategory.DataTextField = "Title";
            drpCategory.DataValueField = "EventCatID";
            drpCategory.DataBind();
            drpCategory.Items.Insert(0, new ListItem(Resources.Resource.Select, ""));

            txtCaption.Text = "";
            RpPlace.DataSource = dtCategory;
            RpPlace.DataBind();
        }

       
    }
  

    public bool IsForEvent { get; set; }

    protected void btnSearch_Click(object sender, EventArgs e)
    {


        HttpCookie myCookie = new HttpCookie("SearchParam");
        myCookie["EventName"] = txtCaption.Text;
        //myCookie["HallId"] = drpPlace.SelectedValue;
        myCookie["SubCityId"] = drpPlace.SelectedValue;
        myCookie["CatId"] = drpCategory.SelectedValue;
        Response.Cookies.Add(myCookie);
        Response.Redirect("~/ListConcert.aspx");

    }
}
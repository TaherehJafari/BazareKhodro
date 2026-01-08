using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Web.Services;
using System.Web.UI.HtmlControls;

public partial class Module_Concert_SearchPanel : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        if (IsForEvent)
            dt = SearchParams.SelectSearchParamValue(null, new object[] { "IsForEvent",true });
        else
            dt = SearchParams.SelectSearchParamValue(null, new object[] { "IsForEvent", false });

        rpPChield.DataSource = dt;
        rpPChield.DataBind();


    }
    protected void rpPChield_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {

            HtmlGenericControl dvMain = (HtmlGenericControl)e.Item.FindControl("dvMain");

            switch (Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Type")))
            {
                case 3:
                case 5:
                    //int? EventId = null;
                    //int? HallId = null;
                    //if (Request.QueryString["Type"] == "0") //0 for Event
                    //    EventId = Int32.Parse(Request.QueryString["Id"].ToString());
                    //else
                    //    HallId = Int32.Parse(Request.QueryString["Id"].ToString());
                    Repeater rep = (Repeater)e.Item.FindControl("rpValue");
                    DataTable dt = SearchParams.SearchParamValues_SelectAllClient(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "SearchParamId")));
                    rep.DataSource = dt;
                    rep.DataBind();
                    break;

            }
            dvMain.Visible = true;
        }

    }






    public bool IsForEvent { get; set; }
    //public int? HallId { get; set; }
   
}
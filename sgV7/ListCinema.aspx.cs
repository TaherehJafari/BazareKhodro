using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class ListCinema : System.Web.UI.Page
{




    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            int? cat = null;
            Page.Title = "لیست فیلم ها";

            if (RouteData.Values.Count > 0)
            {
                if (RouteData.Values["EventCatId"] != null)
                {
                    cat = Convert.ToInt32(RouteData.Values["EventCatId"]);

                }
            }
            Module_Cinema_Event_TopImage Module_Cinema_Event_TopImage = (Module_Cinema_Event_TopImage)Page.LoadControl("~/Module/Cinema_Event_TopImage.ascx");
            Module_Cinema_Event_TopImage.CategoryId = cat;
            Module_Cinema_Event_TopImage.DataBind();
            PlcEvent.Controls.Add(Module_Cinema_Event_TopImage);


        }

    
    }
  
}
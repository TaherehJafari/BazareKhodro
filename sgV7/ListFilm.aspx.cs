using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class ListFilm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
          

            int totalPages = Portal.Film.GetCount(new object[] { });
            int PageIndex = 1;
            if (RouteData.Values.Count > 0)
            {
                if (RouteData.Values["Page"] != null)
                {
                    PageIndex = Convert.ToInt32(RouteData.Values["Page"]);
                }
            }
            int Start = ((PageIndex * 8) - 8);
            int End = 8;
            //if (System.Configuration.ConfigurationSettings.AppSettings["Master"] == "Temp222Master")
            //{
            //    this.Master.FindControl("PanelChild").Visible = true;
            //    this.Master.FindControl("PanelMain").Visible = false;
            //    this.Master.FindControl("PanelFooter").Visible = false;
            //    LisALLtFilmsHolder3.Start = Start;
            //    LisALLtFilmsHolder3.Top = End;
            //    LisALLtFilmsHolder3.ColumCount = 4;
            //    PageIdHolder3.Link = "ListFilm";
            //    PageIdHolder3.totalPages = totalPages;
            //    PageIdHolder3.NumberPage = 9;
            //    PageIdHolder3.PgSize = 8;
            //}
            //else
            //{
               // this.Master.FindControl("ContentPlaceHolder3").Visible = false;
                LisALLtFilms.Start = Start;
                LisALLtFilms.Top = End;
                LisALLtFilms.ColumCount = 4;
                PageId.Link = "ListFilm";
                PageId.totalPages = totalPages;
                PageId.NumberPage = 9;
                PageId.PgSize = 8;
            //}

           

            



        }

    }
  

    
}
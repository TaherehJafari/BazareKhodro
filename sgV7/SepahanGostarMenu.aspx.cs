using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web;
using System.Web.UI.HtmlControls;

public partial class SepahanGostarMenu : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            	

           // IList<string> query = Microsoft.AspNet.FriendlyUrls.FriendlyUrl.Segments;
            if (RouteData.Values.Count> 0)
            {

                DataTable Dt_Menu = Portal.Menu.SelectRowTitle(RouteData.Values["TitleSepahan"].ToString().Replace('-', ' '));

                if (Dt_Menu.Rows.Count > 0)
                {

                    Response.Redirect(Page.GetRouteUrl("Menu", new { Title = Encrypt.EncodeText(Dt_Menu.Rows[0]["Title"].ToString()), Id = Dt_Menu.Rows[0]["Id"] }));


                }
                else
                Response.Redirect("~\\");

               
            } 
            else 
                Response.Redirect("~\\");
        }
    }



}
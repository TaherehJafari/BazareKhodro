using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using System.Data;
using Portal;
using System.Web.Services;

public partial class ReturnForLoginTest : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string url = HttpContext.Current.Request.Url.AbsoluteUri;
        Response.Write(url);
        if (Session["UserId"] != null)
            Response.Write(Session["UserId"].ToString());
        else
            Response.Write("NoooooooooooooooooooooSession");

    }
 
  
 
  

    
   
}
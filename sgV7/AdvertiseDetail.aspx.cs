using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services; 
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdvertiseDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (RouteData.Values.Count > 0)
        {
            if (RouteData.Values["AdvertiseId"] != null)
            {
                //img1.FkId = Convert.ToInt32(RouteData.Values["AdvertiseId"]);
            }
        }
    }

    [WebMethod(EnableSession = true)]
    public static string CheckUserAccess(int ProductId)
    {
        //DataTable dtRet = Product.GetUserAccess(Function.GetIntegerValue(HttpContext.Current.Session["UserId"]), ProductId);
        //return dtRet.Rows[0]["Valid"].ToString() + "-" + dtRet.Rows[0]["Msg"].ToString();
        return "";
    }
}
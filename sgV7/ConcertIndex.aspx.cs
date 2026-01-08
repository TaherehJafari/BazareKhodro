using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ConcertIndex : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dtSiteSetting = Portal.SiteSetting.SelectRow();
        if ((dtSiteSetting!=null)&&(dtSiteSetting.Rows.Count>0))
        {
            this.MetaKeywords = HttpUtility.UrlDecode(dtSiteSetting.Rows[0]["KeyWord"].ToString());
            this.MetaDescription = HttpUtility.UrlDecode(dtSiteSetting.Rows[0]["MetaDescription"].ToString());
        }
    }
}
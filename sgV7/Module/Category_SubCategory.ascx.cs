using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Routing;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_Category_SubCategory : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
       // dt = Portal.Category.SelectAllClient(RouteData.Values["CategoryId"] != null ? Convert.ToInt32(RouteData.Values["CategoryId"]) : 0, ((PagingControl1.CurrentPage * PagingControl1.PageSize) - PagingControl1.PageSize), PagingControl1.PageSize);

        RpSubCategory.DataSource = dt;
        RpSubCategory.DataBind();
    }

    public DataTable dt { get; set; }    

}
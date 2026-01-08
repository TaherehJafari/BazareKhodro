using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_Admin : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            Response.End();
        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FillItems();
    }
    private void FillItems()
    {
        DataTable dtMenu = new DataTable();
        dtMenu = Pages.SelectRow(null, null, null, Convert.ToInt32(Session["Admin"]), new object[] { "ShowInMainPage", 1 });
        int i = 1;
        if(dtMenu!=null)
        foreach (DataRow dr in dtMenu.Rows)
        {
            string[] cssClassarr = dr.ItemArray[5].ToString().Split(',');
            string cssClass = cssClassarr.Count() > 1 ? cssClassarr[1] : cssClassarr[0];
            LiteralItems.Text += @"<li>
                            <a class='normal icon"+i.ToString()+@"' href='" + dr["Url"].ToString() + @"'>
                           <img src='" + Request.Url.GetLeftPart(UriPartial.Authority).Replace("https", "http") + "/Themes/Admintheme/Image/" + cssClass + @"' />
                           <p class='imdc'>" + dr["Title"].ToString() + @"</p>
                	       </a>
	                      <div class='info'>
	        <h5>" + dr["Title"].ToString() + @"</h5>
	        <p>جهت اضافه و حذف و ویرایش " + dr["Title"].ToString() + @" در سایت اینجا کلیک نمایید.</p>
	      </div>
	    </li>";
            i++;
        }
    }
}
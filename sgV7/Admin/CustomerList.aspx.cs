using Portal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_CustomerList : System.Web.UI.Page
{
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            return false;
        }
        else
            return true;
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Bindgrid();
        }
    }
    public void Bindgrid()
    {
        grdCustomer.DataSource = ShopUser.SelectAll(null,null, new object[] { "MarketerId", Convert.ToInt32(Session["Admin"]) });
        grdCustomer.DataBind();
    }
    protected void grdCustomer_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdCustomer.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void grdCustomer_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
    }
}
using Portal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_MarketerProductSell : System.Web.UI.Page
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
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!IsPostBack)
        {
            Bindgrid();
        }
    }
    public void Bindgrid()
    {
        grdProductSell.DataSource = Marketer.SelectSellList(Convert.ToInt32(Session["Admin"]), Convert.ToInt32(Request["PId"]));
        grdProductSell.DataBind();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }

    protected void grdProductSell_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

    }
}
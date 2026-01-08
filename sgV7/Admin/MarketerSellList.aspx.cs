using Portal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_MarketerSellList : System.Web.UI.Page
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
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!IsPostBack)
        {
            Bindgrid();
        }
    }
    public void Bindgrid()
    {
        grdSell.DataSource = Marketer.SelectSellList(Convert.ToInt32(Session["Admin"]));
        grdSell.DataBind();
    }
    protected void grdSell_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdSell.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void grdSell_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }
}
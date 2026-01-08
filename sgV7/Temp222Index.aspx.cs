using System;

public partial class Temp222Index : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
        this.Master.FindControl("PanelChild").Visible = false;


    }
}
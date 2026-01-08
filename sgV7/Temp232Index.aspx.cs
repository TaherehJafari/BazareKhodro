using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;


public partial class Temp232Index : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            this.Master.FindControl("ContentPlaceHolderHeader").Visible = false;



        }

    }






    protected void subscribe_Click(object sender, EventArgs e)
    {

    }
}
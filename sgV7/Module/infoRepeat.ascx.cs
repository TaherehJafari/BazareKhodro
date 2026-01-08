using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_infoRepeat : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
            {
        if (!IsPostBack)
        {
             
                DataTable Dt_Info = Portal.Info.SelectRowClient(PublicId,true);
                if (Dt_Info.Rows.Count > 0)
                {
                    

                    rpInfo.DataSource = Dt_Info;

                    rpInfo.DataBind();
                }

            }
        Portal.HelperCode.AddCss("~/Themes/ModuleCss/infoRepeat.css", this.Page, "infoRepeat.css");
        if (!Page.ClientScript.IsClientScriptIncludeRegistered("infoRepeat"))
        {
            Page.ClientScript.RegisterClientScriptInclude("infoRepeat", "/Themes/ModuleJs/infoRepeat.js");
        }
        string myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" >\n";
        myScript += "  $(document).ready(function () {   $(\".ul-fade\").list_ticker({speed: 4000,effect: \"fade\"  });});";
        myScript += "\n\n </script>";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "ul-fade", myScript, false);
            }
            catch
            {

            }
        
       
    }
    public int PublicId { get; set; }
}
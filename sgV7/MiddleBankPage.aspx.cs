using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MiddleBankPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request["oid"] != null)
            paymentId.Value = Request["oid"];
        if (Request["m"] != null)
            amount.Value = Request["m"];

        revertURL.Value = "http://" + Request.Url.Host + "/Bank.aspx?BankName=4";
        //System.IO.File.AppendAllText(Server.MapPath("~/bank.txt"), "ur: " + revertURL.Value + System.Environment.NewLine);
    }
}
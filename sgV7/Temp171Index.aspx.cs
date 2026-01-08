using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Temp171Index : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            if (Request["mc"] != null && Request["mc"].ToString() != string.Empty)
            {
                Response.Cookies["cMarketerCode"].Value = Request["mc"].ToString();
                Response.Cookies["cMarketerCode"].Expires = DateTime.Now.AddDays(1);
            }
            string Type = ConfigurationManager.AppSettings["Type"].ToString();
            if (Type == "1")
            {
                DataTable dt = ProductOff.ProductOffTimerListClient(0, 1, new object[] { });

                if ((dt != null) && (dt.Rows.Count > 0))
                {
                    Module_ProductOffTimer1 timer = (Module_ProductOffTimer1)Page.LoadControl("~/Module/ProductOffTimer1.ascx");
                    pnlTimer.Controls.Add(timer);
                }
            }

            try
            {
                DataTable dt = new DataTable();
                dt = Portal.Image.SelectAllClient(3, null, 4);

                if (dt.Rows.Count > 0)
                {
                    rpImage.DataSource = dt;
                    rpImage.DataBind();
                }

                DataTable dt1 = new DataTable();
                dt1 = Portal.Image.SelectAllClient(17, null, 4);

                if (dt1.Rows.Count > 0)
                {
                    rpImage1.DataSource = dt1;
                    rpImage1.DataBind();
                }
                DataTable dt2 = new DataTable();
                dt2 = Portal.Image.SelectAllClient(34, null, 4);

                if (dt2.Rows.Count > 0)
                {
                    rpImage2.DataSource = dt2;
                    rpImage2.DataBind();
                }
            }
            catch
            {

            }
        }
      
    }

}
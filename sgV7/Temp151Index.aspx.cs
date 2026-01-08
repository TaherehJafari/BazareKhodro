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


public partial class Temp151Index : System.Web.UI.Page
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

                if ((dt!=null)&&(dt.Rows.Count > 0))
                {
                    Module_ProductOffTimer1 timer = (Module_ProductOffTimer1)Page.LoadControl("~/Module/ProductOffTimer1.ascx");
                    pnlTimer.Controls.Add(timer);
                }
            }

            try
            {
                DataTable dt = new DataTable();
                dt = Portal.Image.SelectAllClient(36, null, null);

                if (dt.Rows.Count > 0)
                {
                    rpImage.DataSource = dt;
                    rpImage.DataBind();
                }
            }
            catch
            {

            }

        }
       
    }

    //protected void Page_Unload(object sender, EventArgs e)
    //{

    //    Application.Lock();
    //    Application["UserCount"] = (int)Application["UserCount"] - 1;
    //    Application.UnLock();
    //}


}
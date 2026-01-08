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


public partial class _CheckReserveByQRCode : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            if (Request.QueryString["Id"] != null)
            {
                DataTable dt = Event.CheckReserveByQRCode(Int32.Parse(Request.QueryString["Id"]));
                if (dt != null && dt.Rows.Count > 0)
                {
                    lblFullName.Text = dt.Rows[0]["FullName"].ToString();
                    lblMobile.Text = dt.Rows[0]["Mobile"].ToString();
                    lblNationCode.Text = dt.Rows[0]["NationalCode"].ToString();
                    divInfo.Visible = true;
                    divAlert.Visible = false;
                }
                else
                {
                    divAlert.Visible = true;
                    divInfo.Visible = false;
                }

            }
        }

    }





}
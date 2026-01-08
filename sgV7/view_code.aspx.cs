using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;

public partial class view_code : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
    
          

                string TrackingCode = Portal.ProductOrder.SelectTrackCode(Convert.ToInt32(Request.QueryString["trc"].ToString()));
                lblPeygiri.Text = TrackingCode;
          
            }
           
        }
    
}
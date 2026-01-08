using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;

public partial class Module_BannerFulWith : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {

                DataTable dt = Portal.Image.SelectAllClient(PublicId, null, null);
                if (dt.Rows.Count > 0)
                {

                    rptBanner.DataSource = dt;
                    rptBanner.DataBind();
                    //rptBullet.DataSource = dt;
                    //rptBullet.DataBind();
                }
            }
            catch
            {

            }
        }
    }


    private Int16 publicId = 1;
   public Int16 PublicId
    {

        get { return publicId; }

        set { publicId = value; }


    }

}
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Gallery : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {




        //          DataTable dtSize = Portal.Setting.SelectRow(6, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        //if (dtSize.Rows.Count > 0)
        //{

        //    if (Convert.ToInt32(dtSize.Rows[0]["ImageLargeW"]) > 750)
        //    {
        //        HtmlLink newStyleSheetL = new HtmlLink();
        //        newStyleSheetL.Href = "Themes/Gallery/skins/tn3/tn3L.css";
        //        newStyleSheetL.Attributes.Add("type", "text/css");
        //        newStyleSheetL.Attributes.Add("rel", "stylesheet");
        //        Page.Header.Controls.Add(newStyleSheetL);
        //    }
        //    else
        //    {
        //        HtmlLink newStyleSheet = new HtmlLink();
        //        newStyleSheet.Href = "Themes/Gallery/skins/tn3/tn3.css";
        //        newStyleSheet.Attributes.Add("type", "text/css");
        //        newStyleSheet.Attributes.Add("rel", "stylesheet");
        //        Page.Header.Controls.Add(newStyleSheet);
        //    }

         //}
        DataTable dt = Portal.GalleryImage.SelectAllClient(null, null, new object[] { "IdParent", Request.QueryString["Id"]!=null?Request.QueryString["Id"]:"0" });
          //sss
            if (dt.Rows.Count > 0)
            {
                RpImage.DataSource = dt;
                RpImage.DataBind();
            }
        }
        catch(Exception ex)
        {
        
        }
    }
}
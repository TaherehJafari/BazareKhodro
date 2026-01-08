using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_ProductOffTimer1 : System.Web.UI.UserControl
{
    /// <summary>
    /// این ماژول برای محصولات زماندار نوشته شده است
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
               DataTable dt = ProductOff.ProductOffTimerListClient( Start, Top==0?5:Top, new object[] { } );
               //TimeSpan timespan = (new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day + 1) - DateTime.Now);
               
               if (dt!=null && dt.Rows.Count > 0)
               {
                   //dt.Columns.Add("Timer");
                   //for (int i = 0; i < dt.Rows.Count;i++)
                   //    dt.Rows[i]["Timer"] = timespan.ToString().Substring(0, 8);
                   repListProduct.DataSource = dt;
                   repListProduct.DataBind();         
               }
               else
                   TimerDiv.Visible = false;
            }
            catch
            {

            }
        }
    }

    public int Top { get; set; }
    public int Start { get; set; }


    protected void repListProduct_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem))
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            hf.NavigateUrl =Page.GetRouteUrl("ProductDetail", new { Name =Encrypt.EncodeText( ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), ProductId = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });
            HyperLink hfImg = (HyperLink)e.Item.FindControl("hfImg");
            hfImg.NavigateUrl =Page.GetRouteUrl("ProductDetail", new { Name =Encrypt.EncodeText( ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), ProductId = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });

            //  FriendlyUrl.Href("~/News", ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"], ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString().TrimEnd(' ').TrimStart(' ').Replace(' ', '-'));
        }
     }  
    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }
    
}
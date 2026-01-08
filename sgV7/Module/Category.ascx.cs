using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;





public partial class Module_Category : System.Web.UI.UserControl
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {


            try
            {
                Int16 PublicId = 0;

                repListCategory.DataSource = BoxSettings.SelectAllTableClient(BoxId, null, ref PublicId);

                repListCategory.DataBind();
            
            }
            catch (Exception ex)
            {

            }

        }
    }
   
    protected void repListCategory_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            hf.NavigateUrl =GetRouteUrl("Category", new { CategoryId = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] }); 

        }
    }
    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }
    public int? BoxId { get; set; }

}
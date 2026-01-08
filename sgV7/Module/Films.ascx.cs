using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

using System.Text.RegularExpressions;
using System.Data;

public partial class Module_Films : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //Int16 PublicIdBox = 0;
        //DataTable dt = null;
        //if (BoxId == null)
        //    dt = News.SelectAllClient(null, Top, Start, Param, CategoryId);
        //else
        //    dt = BoxSettings.SelectAllTableClient(BoxId,ref PublicIdBox);

        //if (dt.Rows.Count>0)
        //{
        //// Portal.HelperCode.AddCss("~/Themes/ModuleCss/News.css", this.Page, "News.css");
        //    count = dt.Rows.Count;


        DataTable dt = null;
        Int16 PublicIdBox = 0;
        if (!IsPostBack)
        {
            if (BoxId == null)
                dt = Film.SelectAllClient(Top, Start, Param);
            else
                dt = BoxSettings.SelectAllTableClient(BoxId,Start, ref PublicIdBox);


            dataList.DataSource = dt;
            dataList.DataBind();
        }

        //}

    }


    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }



    public int? Top { get; set; }
    public int? Start { get; set; }

    public int? BoxId { get; set; }
    public string Param { get; set; }
    public int? CategoryId { get; set; }

    public int? count { get; set; }
    private Int16 columcount = 4;
    public Int16 ColumCount
    {
        get
        {
            return columcount;
        }
        set
        {
            columcount = value;
        }
    }

    private Int16 columcss = 3;
    public Int16 ColumCss
    {
        get
        {
            return columcss;
        }
        set
        {
            columcss = value;
        }
    }




    protected void dataList_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            hf.NavigateUrl = GetRouteUrl("Film", new { Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });

        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

using System.Text.RegularExpressions;
using System.Data;

public partial class Module_FilmsOnlinePlay : System.Web.UI.UserControl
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


            RpFilm.DataSource = dt;
            RpFilm.DataBind();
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




    protected void RpFilm_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            Literal ltlScript = (Literal)e.Item.FindControl("ltlScript");
            //(System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString() == "1"

            //   dt.Rows[0]["ValueType"].ToString()

            if (((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString() == "1")
                ltlScript.Text = ((System.Data.DataRowView)(e.Item.DataItem)).Row["ValueType"].ToString();
            else
            ltlScript.Text = @"
<div id='mediaplayer"+ e.Item.ItemIndex.ToString()+ @"' ></div>
<script type='text/javascript'>
                            jwplayer('mediaplayer"+ e.Item.ItemIndex.ToString() + @"').setup({
                    flashplayer: '/Themes/Clips/JwPlayer/newJwPlayer/jwplayer.flash.swf',
                                file:" + (((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString()=="2"? @"'/Upload/Film/Video/":@"'") + ((System.Data.DataRowView)(e.Item.DataItem)).Row["ValueType"].ToString() + @"',
                                image: '/Upload/Film/Small/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString() + @"',

                                height : 200,
                                title: '" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()+ @"'
                            });
                        </script>
                        ";
    

        }
    }
}
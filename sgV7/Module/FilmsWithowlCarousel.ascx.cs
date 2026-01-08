using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

using System.Text.RegularExpressions;
using System.Data;
using System.Web.UI.HtmlControls;

public partial class Module_FilmsWithowlCarousel : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

        DataTable dt = null;
        Int16 PublicIdBox = 0;
        if (!IsPostBack)
        {
            if (BoxId == null)
                dt = Film.SelectAllClient(Top, Start, Param);
            else
                dt = BoxSettings.SelectAllTableClient(BoxId, Start, ref PublicIdBox);


            RpFilm.DataSource = dt;
            RpFilm.DataBind();
            if (OwlClass != null)
                divLevel1.Attributes.Add("class", OwlClass);
        }

        //}

    }


    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }


    public string CssClass { get; set; }
    public string OwlClass { get; set; }
    public string VideoClass { get; set; }
    public string RowClass { get; set; }
    public int? publicId { get; set; }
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

            if (publicId != null)
            {
                //Module_Info Module_Info = (Module_Info)Page.LoadControl("~/Module/Info.ascx");
                //Module_Info.PublicId = Convert.ToInt32(publicId);
                //PlaceHolder plcInfo = (PlaceHolder)e.Item.FindControl("plcInfo");
                //plcInfo.Controls.Add(Module_Info);
                HtmlGenericControl divShowPattern = e.Item.FindControl("divShowPattern") as HtmlGenericControl;
                HtmlGenericControl divShowBorder = e.Item.FindControl("divShowBorder") as HtmlGenericControl;
                if (RowClass.Contains("showcase-slides"))
                {
                    divShowPattern.Visible = true;
                    divShowBorder.Visible = true;
                }
                else
                    
                {
                    divShowPattern.Visible = false;
                    divShowBorder.Visible = false;
                }

            }
          

        }
    }
}
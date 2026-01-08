using Portal;
using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.HtmlControls;

public partial class Module_Box : System.Web.UI.UserControl
{
    public bool Isload { get; set; }
    public Module_Box()
    {
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Isload)
            GetData(null);

        divone = "seprator-box col-md-10 col-md-offset-1 col-sm-12 col-xs-12";
        if (divoneClass != null)
            divone = divoneClass;
        divOneElement.Attributes.Add("class", divone);
    }


    public Module_Box(int Id, int Start)
    {
        Isload = true;
        GetData((int)Id, Start);

    }

    public Module_Box(int Id)
    {
        Isload = true;
        GetData((int)Id, null);

    }

    public void GetData(int? Id, int? Start = null)
    {
        try
        {
            DataTable dt = BoxSettings.SelectAll(null, null, new object[] { "PlaceId", PlaceId, "Clinet", true, "Id", Id });

            if (dt.Rows.Count > 0)
            {
                int Count = 0;
                bool CheckAddscript = true;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["PageCount"].ToString() != "")
                        Count = Convert.ToInt32(dt.Rows[i]["PageCount"].ToString());

                    HtmlGenericControl div = new HtmlGenericControl("div");
                    HtmlGenericControl divTitleMaster = new HtmlGenericControl("div");
                    
                    if (dt.Rows[i]["ImageName"] != DBNull.Value)
                    {
                        System.Web.UI.WebControls.Image img = new System.Web.UI.WebControls.Image();
                        img.ImageUrl = @"~\Upload\BoxSetiing\" + dt.Rows[i]["ImageName"];
                        // img.AlternateText = dt.Rows[i]["Title"].ToString();
                        img.Attributes.Add("class", "img-box");
                        img.Style.Add("margin", " 5px");
                        divTitleMaster.Controls.Add(img);
                    }

                    HtmlGenericControl divBody = new HtmlGenericControl("div");
                    HtmlGenericControl span = new HtmlGenericControl("span");
                   
                    span.InnerHtml = dt.Rows[i]["Title"].ToString();
                    divTitleMaster.Controls.Add(span);
                 
                   

                    divBody.ID = dt.Rows[i]["Id"].ToString();

                    if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 1 & Convert.ToInt16(dt.Rows[i]["TypeBox"]) != 10)
                    {
                        if (CheckAddscript)
                        {
                            ltScript.Visible = true;
                            ltScript.Text = "<script type='text/javascript'>$(document).ready(function () { $('#" + dt.Rows[i]["Id"].ToString() + "').cycle();function onAfter(curr, next, opts, fwd) {var index = opts.currSlide;var $ht = $(this).height();$(this).parent().animate({height: $ht});}});</script>";
                            CheckAddscript = false;
                        }
                    }

                    HtmlGenericControl Marquee = new HtmlGenericControl("marquee");
                    if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                    {
                        Marquee.Attributes.Add("onMouseOver", "this.stop();");
                        Marquee.Attributes.Add("OnMouseOut", "this.start();");
                        Marquee.Attributes.Add("scrollamount", "2");
                        Marquee.Attributes.Add("scrolldelay", "40");
                        Marquee.Attributes.Add("direction", "up");
                        Marquee.Style.Add("behavior", "scroll");
                        //Marquee.Style.Add("width", "210px");
                        //Marquee.Style.Add("height", "100px");
                        Marquee.Style.Add("float", "right");
                        Marquee.Style.Add("margin", "5px 5px");
                        //Marquee.Attributes.Add("Class", "box_div_Slide");
                        divBody.Controls.Add(Marquee);
                    }

                    #region cssClass
                    DataTable dtTable = Setting.SelectBoxSetting(ConfigurationManager.AppSettings["Master"].ToString(), PlaceId);
                    string Main = "col-md-12 col-xs-12 main-box";
                    string Title = "col-md-12 col-xs-12 title-box";
                    string Body = "col-md-12 col-xs-12 body-box";
                    if (BodyBoxClass != null)
                        Body = BodyBoxClass;

                    if (dtTable.Rows.Count > 0)
                    {
                        DataRow[] drSetting = dtTable.Select("PublicId=" + Convert.ToInt16(dt.Rows[i]["TypeBox"]));
                        if (drSetting.Count() > 0)
                        {
                            if (drSetting[0]["CssClassdivMain"].ToString() != "")
                                Main = drSetting[0]["CssClassdivMain"].ToString();

                            if (drSetting[0]["CssClassdivTitle"].ToString() != "")
                                Title = drSetting[0]["CssClassdivTitle"].ToString();

                            if (drSetting[0]["CssClassdivContent"].ToString() != "")
                                Body = drSetting[0]["CssClassdivContent"].ToString();
                        }
                    }

                    div.Attributes.Add("class", Main);
                    divTitleMaster.Attributes.Add("class", Title);
                    divBody.Attributes.Add("class", Body);
                    #endregion cssClass

                    switch (Convert.ToInt16(dt.Rows[i]["TypeBox"]))
                    {
                        case 1:
                            Module_InfoBox ModuleInfoBox = (Module_InfoBox)Page.LoadControl("~/Module/InfoBox.ascx");
                            ModuleInfoBox.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                            if (InfoBoxClass != null)
                                ModuleInfoBox.InfoBoxClass = InfoBoxClass;

                            if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                                Marquee.Controls.Add(ModuleInfoBox);
                            else
                                divBody.Controls.Add(ModuleInfoBox);
                            break;
                        case 2:
                            Module_ImageSmallTitl ModuleImage = (Module_ImageSmallTitl)Page.LoadControl("~/Module/ImageSmallTitl.ascx");
                            ModuleImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                            if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                                Marquee.Controls.Add(ModuleImage);
                            else
                                divBody.Controls.Add(ModuleImage);
                            break;
                        case 3:
                            Module_Poll ModulePollBox = (Module_Poll)Page.LoadControl("~/Module/Poll.ascx");
                            ModulePollBox.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                            divBody.Controls.Add(ModulePollBox);
                            break;
                        case 4:
                            Module_Link ModuleLink = (Module_Link)Page.LoadControl("~/Module/Link.ascx");
                            ModuleLink.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                            if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                                Marquee.Controls.Add(ModuleLink);
                            else
                                divBody.Controls.Add(ModuleLink);
                            break;
                        case 5:
                            //<marquee onmousemove="this.stop()" onmouseout="this.start()" scrollamount="3" direction="up" style="width: 210px; height: 170px; float: right; margin: 5px 5px">
                            switch (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]))
                            {
                                case 2:
                                    Module_News News = (Module_News)Page.LoadControl("~/Module/News.ascx");

                                    News.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        News.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        News.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        News.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        News.Top = Count;
                                    }
                                    divBody.Controls.Add(News);
                                    break;

                                case 3:

                                    Module_News ModuleNews2 = (Module_News)Page.LoadControl("~/Module/News.ascx");
                                    ModuleNews2.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        ModuleNews2.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        ModuleNews2.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        ModuleNews2.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        ModuleNews2.Top = Count;
                                    }
                                    Marquee.Controls.Add(ModuleNews2);

                                    break;

                                case 18:

                                    Module_NewsSlider NewsSliderserial = (Module_NewsSlider)Page.LoadControl("~/Module/NewsSlider.ascx");
                                    NewsSliderserial.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    NewsSliderserial.Mode = 1;
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        NewsSliderserial.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        NewsSliderserial.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }

                                    if (Count != 0)
                                    {
                                        NewsSliderserial.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        NewsSliderserial.Top = Count;
                                    }
                                    divBody.Controls.Add(NewsSliderserial);

                                    break;
                                case 19:

                                    Module_NewsSlider NewsSliderslide = (Module_NewsSlider)Page.LoadControl("~/Module/NewsSlider.ascx");
                                    NewsSliderslide.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    NewsSliderslide.Mode = 2;
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        NewsSliderslide.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        NewsSliderslide.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        NewsSliderslide.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        NewsSliderslide.Top = Count;
                                    }

                                    divBody.Controls.Add(NewsSliderslide);

                                    break;

                                case 21:

                                    NewsSlide_LeftImage NewsSlide_LeftImage = (NewsSlide_LeftImage)Page.LoadControl("~/Module/NewsSlide_LeftImage.ascx");
                                    NewsSlide_LeftImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        NewsSlide_LeftImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        NewsSlide_LeftImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        NewsSlide_LeftImage.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        NewsSlide_LeftImage.Top = Count;
                                    }

                                    divBody.Controls.Add(NewsSlide_LeftImage);

                                    break;

                                case 12:

                                    Module_News_TopImage News_TopImage = (Module_News_TopImage)Page.LoadControl("~/Module/News-TopImage.ascx");
                                    News_TopImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        News_TopImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        News_TopImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        News_TopImage.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        News_TopImage.Top = Count;
                                    }

                                    divBody.Controls.Add(News_TopImage);

                                    break;

                                case 16:
                                    Module_News_TitleAndImage Module_News_TitleAndImage = (Module_News_TitleAndImage)Page.LoadControl("~/Module/News_TitleAndImage.ascx");
                                    Module_News_TitleAndImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_News_TitleAndImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        Module_News_TitleAndImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        Module_News_TitleAndImage.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        Module_News_TitleAndImage.Top = Count;
                                    }
                                    divBody.Controls.Add(Module_News_TitleAndImage);
                                    break;

                                case 15:
                                    Module_NewsTitle ModuleNewsTitle = (Module_NewsTitle)Page.LoadControl("~/Module/NewsTitle.ascx");
                                    ModuleNewsTitle.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        ModuleNewsTitle.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        ModuleNewsTitle.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        ModuleNewsTitle.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        ModuleNewsTitle.Top = Count;
                                    }
                                    divBody.Controls.Add(ModuleNewsTitle);
                                    break;

                                case 22:

                                    Module_NewsTitleAndDate NewsTitleAndDate = (Module_NewsTitleAndDate)Page.LoadControl("~/Module/NewsTitleAndDate.ascx");
                                    NewsTitleAndDate.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        NewsTitleAndDate.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        NewsTitleAndDate.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        NewsTitleAndDate.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        NewsTitleAndDate.Top = Count;
                                    }

                                    divBody.Controls.Add(NewsTitleAndDate);

                                    break;
                                case 23:

                                    Module_NewsHover NewsHover = (Module_NewsHover)Page.LoadControl("~/Module/NewsHover.ascx");
                                    NewsHover.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        NewsHover.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        NewsHover.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        NewsHover.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        NewsHover.Top = Count;
                                    }

                                    divBody.Controls.Add(NewsHover);

                                    break;

                                case 14:

                                    Module_News_WithoutDate News_WithoutDate = (Module_News_WithoutDate)Page.LoadControl("~/Module/News_WithoutDate.ascx");
                                    News_WithoutDate.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        News_WithoutDate.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        News_WithoutDate.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        News_WithoutDate.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        News_WithoutDate.Top = Count;
                                    }

                                    divBody.Controls.Add(News_WithoutDate);

                                    break;

                                case 20:

                                    Module_NewsSlide NewsSlide = (Module_NewsSlide)Page.LoadControl("~/Module/NewsSlide.ascx");
                                    NewsSlide.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        NewsSlide.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        NewsSlide.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));
                                    }
                                    if (Count != 0)
                                    {
                                        NewsSlide.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        NewsSlide.Top = Count;
                                    }

                                    divBody.Controls.Add(NewsSlide);

                                    break;
                                case 31:

                                    Module_NewsTemp222 Module_NewsTemp222 = (Module_NewsTemp222)Page.LoadControl("~/Module/NewsTemp222.ascx");
                                    Module_NewsTemp222.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_NewsTemp222.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        Module_NewsTemp222.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));
                                    }
                                    if (Count != 0)
                                    {
                                        Module_NewsTemp222.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        Module_NewsTemp222.Top = Count;
                                    }

                                    divBody.Controls.Add(Module_NewsTemp222);

                                    break;
                            }
                            break;
                        case 6:
                            Module_Rss ModuleRSS = (Module_Rss)Page.LoadControl("~/Module/Rss.ascx");
                            ModuleRSS.Count = Function.GetNotNullIntegerValue(dt.Rows[i]["CountModule"]);
                            ModuleRSS.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                            if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                                Marquee.Controls.Add(ModuleRSS);
                            else
                                divBody.Controls.Add(ModuleRSS);
                            break;
                        case 7:
                            switch (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]))
                            {
                                case 3:

                                    Module_BlogPosts Module_BlogPosts_marqe = (Module_BlogPosts)Page.LoadControl("~/Module/BlogPosts.ascx");
                                    Module_BlogPosts_marqe.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_BlogPosts_marqe.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        Module_BlogPosts_marqe.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }

                                    Marquee.Controls.Add(Module_BlogPosts_marqe);

                                    break;
                                case 11:
                                    Module_BlogPosts ModuleBlogPosts = (Module_BlogPosts)Page.LoadControl("~/Module/BlogPosts.ascx");
                                    ModuleBlogPosts.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        ModuleBlogPosts.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        ModuleBlogPosts.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        ModuleBlogPosts.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        ModuleBlogPosts.Top = Count;
                                    }
                                    divBody.Controls.Add(ModuleBlogPosts);
                                    break;


                                case 12:
                                    Module_BlogPosts_TopImage Module_BlogPosts_TopImage = (Module_BlogPosts_TopImage)Page.LoadControl("~/Module/BlogPosts-TopImage.ascx");
                                    Module_BlogPosts_TopImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_BlogPosts_TopImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        Module_BlogPosts_TopImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        Module_BlogPosts_TopImage.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        Module_BlogPosts_TopImage.Top = Count;
                                    }
                                    divBody.Controls.Add(Module_BlogPosts_TopImage);
                                    break;


                                case 13:
                                    Module_BlogPostHexagon Module_BlogPostHexagon = (Module_BlogPostHexagon)Page.LoadControl("~/Module/BlogPostHexagon.ascx");
                                    Module_BlogPostHexagon.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_BlogPostHexagon.RepeatCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());

                                    }
                                    if (Count != 0)
                                    {
                                        Module_BlogPostHexagon.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        Module_BlogPostHexagon.Top = Count;
                                    }
                                    divBody.Controls.Add(Module_BlogPostHexagon);
                                    break;


                                case 14:
                                    Module_BlogPosts_WithoutDate Module_BlogPosts_WithoutDate = (Module_BlogPosts_WithoutDate)Page.LoadControl("~/Module/BlogPosts_WithoutDate.ascx");
                                    Module_BlogPosts_WithoutDate.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_BlogPosts_WithoutDate.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        Module_BlogPosts_WithoutDate.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        Module_BlogPosts_WithoutDate.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        Module_BlogPosts_WithoutDate.Top = Count;
                                    }
                                    divBody.Controls.Add(Module_BlogPosts_WithoutDate);
                                    break;


                                case 15:
                                    Module_BlogPostsTitle ModuleBlogPostsTitle = (Module_BlogPostsTitle)Page.LoadControl("~/Module/BlogPostsTitle.ascx");
                                    ModuleBlogPostsTitle.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        ModuleBlogPostsTitle.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        ModuleBlogPostsTitle.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        ModuleBlogPostsTitle.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        ModuleBlogPostsTitle.Top = Count;
                                    }
                                    divBody.Controls.Add(ModuleBlogPostsTitle);
                                    break;


                                case 16:
                                    Module_BlogPosts_TitleAndImage Module_BlogPosts_TitleAndImage = (Module_BlogPosts_TitleAndImage)Page.LoadControl("~/Module/BlogPosts_TitleAndImage.ascx");
                                    Module_BlogPosts_TitleAndImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_BlogPosts_TitleAndImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        Module_BlogPosts_TitleAndImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        Module_BlogPosts_TitleAndImage.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        Module_BlogPosts_TitleAndImage.Top = Count;
                                    }
                                    divBody.Controls.Add(Module_BlogPosts_TitleAndImage);
                                    break;



                                case 20:
                                    Module_BlogPostsSlide Module_BlogPostsSlide = (Module_BlogPostsSlide)Page.LoadControl("~/Module/BlogPostsSlide.ascx");
                                    Module_BlogPostsSlide.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_BlogPostsSlide.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        Module_BlogPostsSlide.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        Module_BlogPostsSlide.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        Module_BlogPostsSlide.Top = Count;
                                    }
                                    divBody.Controls.Add(Module_BlogPostsSlide);
                                    break;

                                case 2:

                                    Module_BlogPostSlider BlogPostserial = (Module_BlogPostSlider)Page.LoadControl("~/Module/BlogPostSlider.ascx");
                                    BlogPostserial.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    BlogPostserial.Mode = 1;
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        BlogPostserial.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        BlogPostserial.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }

                                    if (Count != 0)
                                    {
                                        BlogPostserial.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        BlogPostserial.Top = Count;
                                    }
                                    divBody.Controls.Add(BlogPostserial);

                                    break;

                                case 1:

                                    Module_BlogPostSlider BlogPostslider = (Module_BlogPostSlider)Page.LoadControl("~/Module/BlogPostSlider.ascx");
                                    BlogPostslider.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    BlogPostslider.Mode = 2;
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        BlogPostslider.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        BlogPostslider.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        BlogPostslider.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        BlogPostslider.Top = Count;
                                    }

                                    divBody.Controls.Add(BlogPostslider);

                                    break;

                                case 21:

                                    BlogPost_LeftImage BlogPostLeftImage = (BlogPost_LeftImage)Page.LoadControl("~/Module/BlogPost_LeftImage.ascx");
                                    BlogPostLeftImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        BlogPostLeftImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        BlogPostLeftImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        BlogPostLeftImage.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        BlogPostLeftImage.Top = Count;
                                    }

                                    divBody.Controls.Add(BlogPostLeftImage);

                                    break;

                                case 22:

                                    Module_BlogPostsTitleAndDate BlogPostsTitleAndDate = (Module_BlogPostsTitleAndDate)Page.LoadControl("~/Module/BlogPostsTitleAndDate.ascx");
                                    BlogPostsTitleAndDate.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        BlogPostsTitleAndDate.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        BlogPostsTitleAndDate.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        BlogPostsTitleAndDate.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        BlogPostsTitleAndDate.Top = Count;
                                    }

                                    divBody.Controls.Add(BlogPostsTitleAndDate);

                                    break;

                                case 23:

                                    Module_BlogPostsHover BlogPostsHover = (Module_BlogPostsHover)Page.LoadControl("~/Module/BlogPostsHover.ascx");
                                    BlogPostsHover.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        BlogPostsHover.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        BlogPostsHover.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        BlogPostsHover.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        BlogPostsHover.Top = Count;
                                    }

                                    divBody.Controls.Add(BlogPostsHover);

                                    break;
                                case 25:
                                    Module_BlogPosts_TopTitleAndImage Module_BlogPosts_TopTitleAndImage = (Module_BlogPosts_TopTitleAndImage)Page.LoadControl("~/Module/BlogPosts-TopTitleAndImage.ascx");
                                    Module_BlogPosts_TopTitleAndImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_BlogPosts_TopTitleAndImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        Module_BlogPosts_TopTitleAndImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        Module_BlogPosts_TopTitleAndImage.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        Module_BlogPosts_TopTitleAndImage.Top = Count;
                                    }
                                    divBody.Controls.Add(Module_BlogPosts_TopTitleAndImage);
                                    break;
                                case 34:
                                    Module_BlogPost_RightImage BlogPost_RightImage = (Module_BlogPost_RightImage)Page.LoadControl("~/Module/BlogPost_RightImage.ascx");
                                    BlogPost_RightImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        BlogPost_RightImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        BlogPost_RightImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        BlogPost_RightImage.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        BlogPost_RightImage.Top = Count;
                                    }
                                    divBody.Controls.Add(BlogPost_RightImage);
                                    break;
                                case 36:
                                    Module_BlogPosts_TopImageDynamicClass Module_BlogPosts_TopImageDynamicClass = (Module_BlogPosts_TopImageDynamicClass)Page.LoadControl("~/Module/BlogPosts_TopImageDynamicClass.ascx");
                                    Module_BlogPosts_TopImageDynamicClass.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    Module_BlogPosts_TopImageDynamicClass.HyperlinkClass = "yekan-font";
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_BlogPosts_TopImageDynamicClass.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        Module_BlogPosts_TopImageDynamicClass.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    if (Count != 0)
                                    {
                                        Module_BlogPosts_TopImageDynamicClass.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                        Module_BlogPosts_TopImageDynamicClass.Top = Count;
                                    }
                                    divBody.Controls.Add(Module_BlogPosts_TopImageDynamicClass);
                                    break;
                            }
                            break;
                        case 8:
                            Module_Statistics Module_Statistics = (Module_Statistics)Page.LoadControl("~/Module/Statistics.ascx");
                            divBody.Controls.Add(Module_Statistics);
                            break;
                        case 9:
                            Module_ContactUs ContactUs = (Module_ContactUs)Page.LoadControl("~/Module/ContactUs.ascx");
                            divBody.Controls.Add(ContactUs);
                            break;
                        case 10:
                          if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 38)
                            {
                                Module_Product_Design2 product = (Module_Product_Design2)Page.LoadControl("~/Module/Product_Design2.ascx");
                                product.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                if (dt.Rows[i]["ColumCount"].ToString() != "")
                                {
                                    product.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                    product.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));
                                }

                                if (Count != 0)
                                {
                                    product.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                }
                                ///product.ID = "pr" + (dt.Rows[i]["Id"]);
                                product.ID = dt.Rows[i]["Id"].ToString();
                                product.ShowCompare = false;
                                product.ShowCompare = false;
                                divBody.Controls.Add(product);
                            }
                            else
                            {
                                Module_Product product = (Module_Product)Page.LoadControl("~/Module/Product.ascx");
                                product.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);

                                if (dt.Rows[i]["ColumCount"].ToString() != "")
                                {
                                    product.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                    product.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));
                                }

                                if (Count != 0)
                                {
                                    product.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                }

                                //product.ColumCss = columcss;
                                //product.ColumCount = ColumCount;

                                if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 1)
                                    product.Mode = 2;
                                else if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 2)
                                    product.Mode = 1;
                                else
                                {
                                    product.Mode = Function.GetNotNullInteger16Value(dt.Rows[i]["DisplayId"]);
                                }
                                product.ID = "pr" + (dt.Rows[i]["Id"]);
                                product.ShowCompare = false;
                                divBody.Controls.Add(product);
                            }


                            break;
                        case 11:
                            Module_Category Category = (Module_Category)Page.LoadControl("~/Module/Category.ascx");
                            Category.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                            divBody.Controls.Add(Category);
                            break;
                        case 12:
                            Module_Newsletter Newsletter = (Module_Newsletter)Page.LoadControl("~/Module/Newsletter.ascx");
                            divBody.Controls.Add(Newsletter);
                            break;
                        case 13:
                            Int16 PublicId = 0;
                            DataTable dtdata = BoxSettings.SelectAllTableClient(Convert.ToInt32(dt.Rows[i]["Id"]), null, ref PublicId);
                            Module_FBRender FBRender = (Module_FBRender)Page.LoadControl("~/Module/FBRender.ascx");
                            FBRender.ID = "Usercontrol_" + dt.Rows[i]["Id"].ToString();
                            FBRender.showTitle = false;
                            FBRender.IdForm = Convert.ToInt32(dtdata.Rows[0]["Id"]);
                            divBody.Controls.Add(FBRender);
                            break;
                        case 14:

                            int Type = Convert.ToInt32(dt.Rows[i]["DisplayId"]);
                            int? cat = null;
                            switch (Type)
                            {
                                case 4:
                                    Module_Concert_Event_TicketRate_TopImage Module_Concert_Event_TicketRate_TopImage = (Module_Concert_Event_TicketRate_TopImage)Page.LoadControl("~/Module/Concert_Event_TicketRate_TopImage.ascx");
                                    Module_Concert_Event_TicketRate_TopImage.CategoryId = cat;
                                    Module_Concert_Event_TicketRate_TopImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    Module_Concert_Event_TicketRate_TopImage.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_Concert_Event_TicketRate_TopImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        Module_Concert_Event_TicketRate_TopImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));
                                    }
                                    Module_Concert_Event_TicketRate_TopImage.DataBind();
                                    divBody.Controls.Add(Module_Concert_Event_TicketRate_TopImage);
                                    break;

                                case 5:
                                    Module_Concert_Event_EventDay concert_Event_EventDay = (Module_Concert_Event_EventDay)Page.LoadControl("~/Module/Concert_Event_EventDay.ascx");
                                    concert_Event_EventDay.CategoryId = cat;
                                    concert_Event_EventDay.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    concert_Event_EventDay.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        concert_Event_EventDay.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        concert_Event_EventDay.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));
                                    }
                                    concert_Event_EventDay.DataBind();
                                    divBody.Controls.Add(concert_Event_EventDay);
                                    break;

                                case 6:
                                    Module_ConcertEventWithEventDay concertEventWithEventDay = (Module_ConcertEventWithEventDay)Page.LoadControl("~/Module/ConcertEventWithEventDay.ascx");
                                    concertEventWithEventDay.CategoryId = cat;
                                    concertEventWithEventDay.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    concertEventWithEventDay.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        concertEventWithEventDay.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        concertEventWithEventDay.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));
                                    }
                                    concertEventWithEventDay.DataBind();
                                    divBody.Controls.Add(concertEventWithEventDay);
                                    break;

                                case 7:
                                    Module_Concert_Event concert_Event = (Module_Concert_Event)Page.LoadControl("~/Module/Concert_Event.ascx");
                                    concert_Event.CategoryId = cat;
                                    concert_Event.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    concert_Event.ShowCommingSoon = true;
                                    concert_Event.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        concert_Event.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        concert_Event.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    concert_Event.DataBind();
                                    divBody.Controls.Add(concert_Event);
                                    break;

                                case 8:
                                    Module_Concert_Event_ByCat concert_Event_ByCat = (Module_Concert_Event_ByCat)Page.LoadControl("~/Module/Concert_Event_ByCat.ascx");
                                    concert_Event_ByCat.CategoryId = cat;
                                    concert_Event_ByCat.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    concert_Event_ByCat.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        concert_Event_ByCat.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        concert_Event_ByCat.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    concert_Event_ByCat.DataBind();
                                    divBody.Controls.Add(concert_Event_ByCat);

                                    break;
                                case 9:
                                    Module_Concert_Event_TicketRate Module_Concert_Event_TicketRate = (Module_Concert_Event_TicketRate)Page.LoadControl("~/Module/Concert_Event_TicketRate.ascx");
                                    Module_Concert_Event_TicketRate.CategoryId = cat;
                                    Module_Concert_Event_TicketRate.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    Module_Concert_Event_TicketRate.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_Concert_Event_TicketRate.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        Module_Concert_Event_TicketRate.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    Module_Concert_Event_TicketRate.DataBind();
                                    divBody.Controls.Add(Module_Concert_Event_TicketRate);

                                    break;


                                case 10:
                                    Module_Cinema_Event_TopImage Module_Cinema_Event_TopImage = (Module_Cinema_Event_TopImage)Page.LoadControl("~/Module/Cinema_Event_TopImage.ascx");
                                    Module_Cinema_Event_TopImage.CategoryId = cat;
                                    Module_Cinema_Event_TopImage.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
                                    Module_Cinema_Event_TopImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_Cinema_Event_TopImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        Module_Cinema_Event_TopImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    Module_Cinema_Event_TopImage.DataBind();
                                    divBody.Controls.Add(Module_Cinema_Event_TopImage);

                                    break;

                                case 26:
                                    Module_ConcertEventRow Module_ConcertEventRow = (Module_ConcertEventRow)Page.LoadControl("~/Module/ConcertEventRow.ascx");
                                    Module_ConcertEventRow.CategoryId = cat;
                                    Module_ConcertEventRow.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    Module_ConcertEventRow.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
                                    Module_ConcertEventRow.ShowCity = true;
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_ConcertEventRow.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        Module_ConcertEventRow.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    Module_ConcertEventRow.DataBind();
                                    divBody.Controls.Add(Module_ConcertEventRow);
                                    break;

                                case 27:
                                    ConcertEventWithEventDayWithCat Module_ConcertWithCat = (ConcertEventWithEventDayWithCat)Page.LoadControl("~/Module/ConcertEventWithEventDayWithCat.ascx");
                                    Module_ConcertWithCat.CategoryId = cat;
                                    Module_ConcertWithCat.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    Module_ConcertWithCat.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        Module_ConcertWithCat.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        Module_ConcertWithCat.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    Module_ConcertWithCat.DataBind();
                                    divBody.Controls.Add(Module_ConcertWithCat);
                                    break;
                                case 28:
                                    Module_ConcertEventShareItem ConcertEventShareItem = (Module_ConcertEventShareItem)Page.LoadControl("~/Module/ConcertEventShareItem.ascx");
                                    ConcertEventShareItem.CategoryId = cat;
                                    // ConcertEventShareItem.CategoryName = CatName;
                                    ConcertEventShareItem.ShowCity = true;
                                    ConcertEventShareItem.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                    ConcertEventShareItem.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
                                    if (dt.Rows[i]["ColumCount"].ToString() != "")
                                    {
                                        ConcertEventShareItem.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                        ConcertEventShareItem.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                    }
                                    ConcertEventShareItem.DataBind();
                                    divBody.Controls.Add(ConcertEventShareItem);
                                    break;

                            }
                            break;


                        case 17://film
                                //<marquee onmousemove="this.stop()" onmouseout="this.start()" scrollamount="3" direction="up" style="width: 210px; height: 170px; float: right; margin: 5px 5px">

                            if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 17)
                            {
                                Module_FilmsOnlinePlay Module_FilmsOnlinePlay = (Module_FilmsOnlinePlay)Page.LoadControl("~/Module/FilmsOnlinePlay.ascx");
                                Module_FilmsOnlinePlay.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                //Module_Films.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                if (dt.Rows[i]["ColumCount"].ToString() != "")
                                {
                                    Module_FilmsOnlinePlay.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                    Module_FilmsOnlinePlay.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                }

                                divBody.Controls.Add(Module_FilmsOnlinePlay);
                            }
                            else if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 37)
                            {
                                Module_FilmsWithowlCarousel Module_FilmsWithowlCarousel = (Module_FilmsWithowlCarousel)Page.LoadControl("~/Module/FilmsWithowlCarousel.ascx");
                                Module_FilmsWithowlCarousel.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                if (PublicInfoId != null)
                                    Module_FilmsWithowlCarousel.publicId = PublicInfoId;

                                if (CssClass != null)
                                    Module_FilmsWithowlCarousel.CssClass = CssClass;

                                if (OwlClass != null)
                                    Module_FilmsWithowlCarousel.OwlClass = OwlClass;

                                if (VideoClass != null)
                                    Module_FilmsWithowlCarousel.VideoClass = VideoClass;

                                if (RowClass != null)
                                    Module_FilmsWithowlCarousel.RowClass = RowClass;

                                if (dt.Rows[i]["ColumCount"].ToString() != "")
                                {
                                    Module_FilmsWithowlCarousel.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                    Module_FilmsWithowlCarousel.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                }

                                divBody.Controls.Add(Module_FilmsWithowlCarousel);
                            }
                            else if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 24)
                            {

                                Module_Films Module_Films = (Module_Films)Page.LoadControl("~/Module/Films.ascx");
                                Module_Films.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                //Module_Films.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                if (dt.Rows[i]["ColumCount"].ToString() != "")
                                {
                                    Module_Films.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                    Module_Films.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                }
                                if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                                    Marquee.Controls.Add(Module_Films);
                                else
                                    divBody.Controls.Add(Module_Films);
                            }
                            else
                            {
                                Module_FilmsList_PlayonSelf Module_FilmsOnlinePlay = (Module_FilmsList_PlayonSelf)Page.LoadControl("~/Module/FilmsList_PlayonSelf.ascx");
                                Module_FilmsOnlinePlay.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                if (dt.Rows[i]["ColumCount"].ToString() != "")
                                {
                                    Module_FilmsOnlinePlay.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                    Module_FilmsOnlinePlay.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                                }

                                divBody.Controls.Add(Module_FilmsOnlinePlay);
                            }

                            break;


                        case 18://BlogPost category                        
                            Module_BlogPostMultiResponsive Module_BlogPostMultiResponsive = (Module_BlogPostMultiResponsive)Page.LoadControl("~/Module/BlogPostMultiResponsive.ascx");
                            Module_BlogPostMultiResponsive.DataBind();
                            divBody.Controls.Add(Module_BlogPostMultiResponsive);
                            break;
                        case 20:
                            if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 12 || Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 19 || Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                            {
                                Module_Advertise Advertise = (Module_Advertise)Page.LoadControl("~/Module/Advertise.ascx");
                                Advertise.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                Advertise.AdvTypeId = Function.GetIntegerValue(dt.Rows[i]["AdvTypeId"]);
                                Advertise.CategoryId = Function.GetIntegerValue(dt.Rows[i]["AdvCatId"]);

                                if (dt.Rows[i]["ColumCount"].ToString() != "")
                                {
                                    Advertise.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                    Advertise.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));
                                }

                                if (Count != 0)
                                {
                                    Advertise.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                }

                                if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 1)
                                    Advertise.Mode = 2;
                                Advertise.ID = "pr" + (dt.Rows[i]["Id"]);
                                Advertise.ShowCompare = false;

                                if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 19)
                                    Advertise.Mode = 2;
                                else if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                                    Marquee.Controls.Add(Advertise);
                                else
                                    divBody.Controls.Add(Advertise);
                            }
                            else if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 11)
                            {
                                Module_Advertise_Horizonal hAdvertise = (Module_Advertise_Horizonal)Page.LoadControl("~/Module/Advertise_Horizonal.ascx");
                                hAdvertise.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                hAdvertise.AdvTypeId = Function.GetIntegerValue(dt.Rows[i]["AdvTypeId"]);
                                hAdvertise.CategoryId = Function.GetIntegerValue(dt.Rows[i]["AdvCatId"]);

                                if (dt.Rows[i]["ColumCount"].ToString() != "")
                                {
                                    hAdvertise.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                    hAdvertise.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));
                                }

                                if (Count != 0)
                                {
                                    hAdvertise.Start = Function.GetNotNullIntegerValue(Start) * Count;
                                }

                                hAdvertise.ID = "pr" + (dt.Rows[i]["Id"]);
                                hAdvertise.ShowCompare = false;

                                divBody.Controls.Add(hAdvertise);
                            }
                            break;
                        case 21:
                            Module_Concert_ListHall Concert_ListHal = (Module_Concert_ListHall)Page.LoadControl("~/Module/Concert_ListHall.ascx");
                            Concert_ListHal.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                            Concert_ListHal.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
                            if (dt.Rows[i]["ColumCount"].ToString() != "")
                            {
                                Concert_ListHal.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
                                Concert_ListHal.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

                            }
                            Concert_ListHal.DataBind();
                            divBody.Controls.Add(Concert_ListHal);
                            break;
                    }

                    div.Controls.Add(divTitleMaster);

                    div.Controls.Add(divBody);

                    HtmlGenericControl divfooter = new HtmlGenericControl("div");
                    RandomString r = new RandomString();
                    divfooter.Attributes.Add("class", "footer");

                    plcInfo.Controls.Add(div);


                    plcInfo.Controls.Add(divfooter);
                }
            }
        }
        catch (Exception ex)
        {

        }
    }



    public Int16 CssColum(Int16 Count)
    {

        switch (Count)
        {
            case 1:
                return 12;

            case 2:
                return 6;


            case 3:
                return 4;
            case 4:
                return 3;
            case 6:
                return 2;
            case 12:
                return 1;
            default:
                return 12;


        }

    }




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
    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }


    public int PlaceId { get; set; }
    public int? PublicInfoId { get; set; }

    public string CssClass { get; set; }
    public string OwlClass { get; set; }
    public string VideoClass { get; set; }
    public string RowClass { get; set; }
    public string divoneClass { get; set; }
    public string divone { get; set; }
    public string divMainClass { get; set; }
    public string BodyBoxClass { get; set; }
    public string InfoBoxClass { get; set; }
    
}
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;


public partial class BlogPosts : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        //if (System.Configuration.ConfigurationSettings.AppSettings["Master"] == "Temp222Master")
        //{
        //    this.Master.FindControl("PanelChild").Visible = true;
        //    this.Master.FindControl("PanelMain").Visible = false;
        //    this.Master.FindControl("PanelFooter").Visible = false;
        //    if (RouteData.Values.Count > 0)
        //    {
        //        if (RouteData.Values["Id"] != null)
        //        {

        //            DataTable Dt_News = Portal.BlogPosts.SelectRow(Convert.ToInt32(RouteData.Values["Id"]));
        //            if (Dt_News.Rows.Count > 0)
        //            {
        //                if (Dt_News.Rows[0]["BlogPostCategoryId"].ToString() != "")
        //                    BindParentHolder3(Convert.ToInt32(Dt_News.Rows[0]["BlogPostCategoryId"]));
        //                else
        //                    ParentHolder3.Visible = false;
        //                if (Dt_News.Rows[0]["Password"] == "")
        //                {
        //                    BindDataHolder3(Dt_News);
        //                }
        //            }
        //            else
        //            {
        //                PlcBlogPostHolder3.Visible = false;
        //            }

        //        }
        //    }
        //}
        //else
        //{
            //this.Master.FindControl("ContentPlaceHolder3").Visible = false;
            if (RouteData.Values.Count > 0)
            {
                if (RouteData.Values["Id"] != null)
                {

                    DataTable Dt_News = Portal.BlogPosts.SelectRow(Convert.ToInt32(RouteData.Values["Id"]));
                    if (Dt_News.Rows.Count > 0)
                    {
                        if (Dt_News.Rows[0]["BlogPostCategoryId"].ToString() != "")
                            BindParent(Convert.ToInt32(Dt_News.Rows[0]["BlogPostCategoryId"]));
                        else
                            Parent.Visible = false;
                        if (Dt_News.Rows[0]["Password"] == "")
                        {
                            BindData(Dt_News);
                        }
                    }
                    else
                    {
                        PlcBlogPost.Visible = false;
                    }

                }
            }
       // }
         
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (RouteData.Values.Count > 0)
            {
                if (RouteData.Values["Id"] != null)
                {
                    DataTable dtSetting = PageSetting.SelectAll(null, null, new object[] { "PageType", EnumHelper.EnumTableType.BlogPost,
                        "FkId", Function.GetNullString(RouteData.Values["Id"]) });
                    
                    if (dtSetting != null)
                    {
                        Int16 colum = 12;
                        for (int i = 0; i < dtSetting.Rows.Count; i++)
                        {
                            switch (Convert.ToInt16(dtSetting.Rows[i]["Position"]))
                            {
                                case 1://top
                                    Top.Visible = true;
                                    Top.InnerHtml = dtSetting.Rows[i]["Script"].ToString();
                                    break;
                                case 2://right
                                    Right.InnerHtml = dtSetting.Rows[i]["Script"].ToString();
                                    Right.Attributes.Add("class", " Right col-md-" + dtSetting.Rows[i]["CssColum"].ToString() + " col-sm-" + 
                                        dtSetting.Rows[i]["CssColum"].ToString() + " col-xs-12");
                                    colum -= Convert.ToInt16(dtSetting.Rows[i]["CssColum"].ToString());
                                    Right.Visible = true;
                                    break;
                                case 3://left
                                    Left.InnerHtml = dtSetting.Rows[i]["Script"].ToString();
                                    Left.Attributes.Add("class", "Left col-md-" + dtSetting.Rows[i]["CssColum"].ToString() + " col-sm-" + 
                                        dtSetting.Rows[i]["CssColum"].ToString() + " col-xs-12");
                                    colum -= Convert.ToInt16(dtSetting.Rows[i]["CssColum"].ToString());
                                    Left.Visible = true;
                                    break;
                                case 4://bottom
                                    bottom.InnerHtml = dtSetting.Rows[i]["Script"].ToString();
                                    bottom.Visible = true;
                                    break;
                            }
                        }
                        if (colum == 12)
                            Blogmain.Attributes.Add("class", "BlogPost-main col-md-" + colum + " col-sm-" + colum + " col-xs-12");
                        else
                        {
                            if (colum < 0)
                                colum = 12;

                            Blogmain.Attributes.Add("class", "BlogPost-main  col-md-" + colum + " col-sm-" + colum + " col-xs-12");
                        }
                    }

                    BindKeyword(Convert.ToInt32(RouteData.Values["Id"]));
                    Module_ContentSharing Sharing = (Module_ContentSharing)Page.LoadControl("~/Module/ContentSharing.ascx");
                    plcVisitCount.Controls.Add(Sharing);

                    Module_ContentVisit ContentVisit = (Module_ContentVisit)Page.LoadControl("~/Module/ContentVisit.ascx");
                    ContentVisit.TableId = Convert.ToInt32(RouteData.Values["Id"]);
                    ContentVisit.TableType = (Int16)Portal.EnumHelper.EnumTableType.BlogPost;
                    plcVisitCount.Controls.Add(ContentVisit);

                    Module_Like like = (Module_Like)Page.LoadControl("~/Module/Like.ascx");
                    like.TableId = Convert.ToInt32(RouteData.Values["Id"]);
                    like.TableType = (Int16)Portal.EnumHelper.EnumTableType.BlogPost;
                    like.CheckAddscript = true;
                    plcLike.Controls.Add(like);

                   
                }
            }
        }
    }
    
    public void BindParent(int Id)
    {

        DataTable dt = Portal.BlogPostCategory.GetParent(Id);
        for (int i = 0; i < dt.Rows.Count; i++)
        {

            HyperLink hf = new HyperLink();
            hf.NavigateUrl = HttpUtility.UrlDecode(HttpUtility.UrlDecode(Page.GetRouteUrl("Post", new { Category = dt.Rows[i]["Id"] }), 
                Response.ContentEncoding));
            hf.Text = dt.Rows[i]["Title"].ToString();
            hfRoot.Controls.Add(hf);
            LiteralControl lt = new LiteralControl();
            if (i != dt.Rows.Count - 1)
                lt.Text = " >";
            hfRoot.Controls.Add(lt);
        }
    }
    //public void BindParentHolder3(int Id)
    //{

    //    DataTable dt = Portal.BlogPostCategory.GetParent(Id);
    //    for (int i = 0; i < dt.Rows.Count; i++)
    //    {

    //        HyperLink hf = new HyperLink();
    //        hf.NavigateUrl = HttpUtility.UrlDecode(HttpUtility.UrlDecode(Page.GetRouteUrl("Post", new { Category = dt.Rows[i]["Id"] }),
    //            Response.ContentEncoding));
    //        hf.Text = dt.Rows[i]["Title"].ToString();
    //        hfRootHolder3.Controls.Add(hf);
    //        LiteralControl lt = new LiteralControl();
    //        if (i != dt.Rows.Count - 1)
    //            lt.Text = " >";
    //        hfRootHolder3.Controls.Add(lt);
    //    }
    //}

    public void BindData(DataTable Dt_News)
    {

        string UserId = "";
        if (Session["UserId"] != null)
        {
            string Type = ConfigurationManager.AppSettings["Type"].ToString();
            if (Type == "4")//کنسرت
            {
                string[] info = Session["UserId"].ToString().Split('~');//در کنسرت به علت نبار به کد ملی در سشن علاوه بر ککد کاربر کد ملی هم ذخیره شده است
                UserId = info[0];
            }
            else
                UserId = Session["UserId"].ToString();
        }
        pnlPass.Visible = false;
        PlcBlogPost.Visible = true;
        LblTitle.Text = Function.GetNullString(Dt_News.Rows[0]["Title"]);
        LblDescription.Text = Function.GetNullString(Dt_News.Rows[0]["Descriprion"]);
        this.Title = Function.GetNullString(RouteData.Values["Title"].ToString().Replace('-', ' '));
        string metaDesc = Function.GetNullString(Dt_News.Rows[0]["MetaDescription"]) != null ? Dt_News.Rows[0]["MetaDescription"].ToString() : 
            Function.GetNullString(Dt_News.Rows[0]["Summary"]);
        if (metaDesc.Length > 151)
            this.MetaDescription = metaDesc.Remove(150, metaDesc.Length - 150);
        else
            this.MetaDescription = metaDesc;

        HtmlMeta tag = new HtmlMeta();
        tag.Attributes.Add("property", "og:image");
        tag.Content = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority)+"/Upload/BlogPosts/Small/" + 
            Dt_News.Rows[0]["Image"].ToString();
        Page.Header.Controls.Add(tag);

        HtmlLink lnk = new HtmlLink();
        lnk.Attributes.Add("rel", "image_src");
        lnk.Href = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/Upload/BlogPosts/Small/" + 
            Dt_News.Rows[0]["Image"].ToString();
        Page.Header.Controls.Add(lnk);

        hfComment.Value = Function.GetNullString(Dt_News.Rows[0]["Comment"]);
        if (Dt_News.Rows[0]["Keyword"] != "")
        {
            this.MetaKeywords = Function.GetNullString(Dt_News.Rows[0]["KeyWord"].ToString().Replace('،', ','));
        }

        //if (Dt_News.Rows[0]["ShortUrl"] != null && Dt_News.Rows[0]["ShortUrl"].ToString() != string.Empty)
        //    lblShortLink.Text = Request.Url.GetLeftPart(UriPartial.Authority).Replace("http://", "").Replace("https://", "") + "/" + 
        //        Function.GetNullString(Dt_News.Rows[0]["ShortUrl"]);
        //else
        //    lblShortLink.Text = "ندارد";


        //if (Dt_News.Rows[0]["Image"] != "")
        //    ImgMenu.ImageUrl = "~/Upload/BlogPosts/Large/" + Dt_News.Rows[0]["Image"].ToString();
        //else
        //    ImgMenu.Visible = false;

        if (Convert.ToInt16(Dt_News.Rows[0]["Comment"]) == 1)
        {
            pnlComment.Visible = false;
        }
        else
        {
            Boolean? IsShow = true;
            if (Convert.ToInt16(Dt_News.Rows[0]["Comment"]) == 2)
                IsShow = null;
            #region Comment

            

            Module_Comments Comments = (Module_Comments)Page.LoadControl("~/Module/Comments.ascx");
            Comments.TableId = Convert.ToInt32(RouteData.Values["Id"]);
            Comments.TypeTable = (Int16)Portal.EnumHelper.EnumTableType.BlogPost;
            Comments.UserId = Session["UserId"] != null ? Int32.Parse(UserId) : 0;
            Comments.AdminId = Session["Admin"] != null ? Int32.Parse(Session["Admin"].ToString()) : 0;
            Comments.IsShow = IsShow;
            pnlComment.Controls.Add(Comments);

            #endregion Comment
           
        }
        //----------------------------------------Favorite---------------------------------
        //if (ScriptManager.GetCurrent(Page) == null)
        //{
        //    ScriptManager sMgr = new ScriptManager();
        //    Page.Form.Controls.AddAt(0, sMgr);
        //}
        Module_Favorites Favorites = (Module_Favorites)Page.LoadControl("~/Module/Favorites.ascx");
        Favorites.CheckAddscript = true;
        Favorites.TableId = Convert.ToInt32(RouteData.Values["Id"]);
        Favorites.TableType = (Int16)Portal.EnumHelper.EnumTableType.BlogPost;
        Favorites.UserId = Session["UserId"] != null ? Int32.Parse(UserId) : 0;
        Favorites.DataBind();
        plcFavorite.Controls.Add(Favorites);

        if (Request.Cookies["RefererBackCookie"] == null)
        {
            HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
            MyCookie.Expires = DateTime.Now.AddHours(1);
            Response.Cookies.Add(MyCookie);
        }
    }
    //public void BindDataHolder3(DataTable Dt_News)
    //{

    //    string UserId = "";
    //    if (Session["UserId"] != null)
    //    {
    //        string Type = ConfigurationManager.AppSettings["Type"].ToString();
    //        if (Type == "4")//کنسرت
    //        {
    //            string[] info = Session["UserId"].ToString().Split('~');//در کنسرت به علت نبار به کد ملی در سشن علاوه بر ککد کاربر کد ملی هم ذخیره شده است
    //            UserId = info[0];
    //        }
    //        else
    //            UserId = Session["UserId"].ToString();
    //    }
       
    //    PlcBlogPostHolder3.Visible = true;
    //    LblTitleHolder3.Text = Function.GetNullString(Dt_News.Rows[0]["Title"]);
    //    LblDescriptionHolder3.Text = Function.GetNullString(Dt_News.Rows[0]["Descriprion"]);
    //    this.Title = Function.GetNullString(RouteData.Values["Title"].ToString().Replace('-', ' '));
    //    string metaDesc = Function.GetNullString(Dt_News.Rows[0]["MetaDescription"]) != null ? Dt_News.Rows[0]["MetaDescription"].ToString() :
    //        Function.GetNullString(Dt_News.Rows[0]["Summary"]);
    //    if (metaDesc.Length > 151)
    //        this.MetaDescription = metaDesc.Remove(150, metaDesc.Length - 150);
    //    else
    //        this.MetaDescription = metaDesc;

    //    HtmlMeta tag = new HtmlMeta();
    //    tag.Attributes.Add("property", "og:image");
    //    tag.Content = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/Upload/BlogPosts/Small/" +
    //        Dt_News.Rows[0]["Image"].ToString();
    //    Page.Header.Controls.Add(tag);

    //    HtmlLink lnk = new HtmlLink();
    //    lnk.Attributes.Add("rel", "image_src");
    //    lnk.Href = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/Upload/BlogPosts/Small/" +
    //        Dt_News.Rows[0]["Image"].ToString();
    //    Page.Header.Controls.Add(lnk);

    //    hfCommentHolder3.Value = Function.GetNullString(Dt_News.Rows[0]["Comment"]);
    //    if (Dt_News.Rows[0]["Keyword"] != "")
    //    {
    //        this.MetaKeywords = Function.GetNullString(Dt_News.Rows[0]["KeyWord"].ToString().Replace('،', ','));
    //    }

       
    //    if (Convert.ToInt16(Dt_News.Rows[0]["Comment"]) == 1)
    //    {
    //        pnlCommentHolder3.Visible = false;
    //    }
    //    else
    //    {
    //        Boolean? IsShow = true;
    //        if (Convert.ToInt16(Dt_News.Rows[0]["Comment"]) == 2)
    //            IsShow = null;
    //        #region Comment



    //        Module_Comments Comments = (Module_Comments)Page.LoadControl("~/Module/Comments.ascx");
    //        Comments.TableId = Convert.ToInt32(RouteData.Values["Id"]);
    //        Comments.TypeTable = (Int16)Portal.EnumHelper.EnumTableType.BlogPost;
    //        Comments.UserId = Session["UserId"] != null ? Int32.Parse(UserId) : 0;
    //        Comments.AdminId = Session["Admin"] != null ? Int32.Parse(Session["Admin"].ToString()) : 0;
    //        Comments.IsShow = IsShow;
    //        pnlCommentHolder3.Controls.Add(Comments);

    //        #endregion Comment

    //    }
        
    //    Module_Favorites Favorites = (Module_Favorites)Page.LoadControl("~/Module/Favorites.ascx");
    //    Favorites.CheckAddscript = true;
    //    Favorites.TableId = Convert.ToInt32(RouteData.Values["Id"]);
    //    Favorites.TableType = (Int16)Portal.EnumHelper.EnumTableType.BlogPost;
    //    Favorites.UserId = Session["UserId"] != null ? Int32.Parse(UserId) : 0;
    //    Favorites.DataBind();
    //    plcFavoriteHolder3.Controls.Add(Favorites);

    //    if (Request.Cookies["RefererBackCookie"] == null)
    //    {
    //        HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
    //        MyCookie.Expires = DateTime.Now.AddHours(1);
    //        Response.Cookies.Add(MyCookie);
    //    }
    //}



    #region BindKeyword

    public void BindKeyword(int Id)
    {
        DataTable dt = Portal.Keyword.SelectAllReletedKeyword((int)EnumHelper.EnumTableType.BlogPost, Id);
        if (dt.Rows.Count > 0)
        {
            plcKeyword.Visible = true;
            rpKeyword.DataSource = dt;
            rpKeyword.DataBind();
        }
        else
            plcKeyword.Visible = false;
    }
    //public void BindKeywordHolder3(int Id)
    //{
    //    DataTable dt = Portal.Keyword.SelectAllReletedKeyword((int)EnumHelper.EnumTableType.BlogPost, Id);
    //    if (dt.Rows.Count > 0)
    //    {
    //        plcKeywordHolder3.Visible = true;
    //        rpKeywordHolder3.DataSource = dt;
    //        rpKeywordHolder3.DataBind();
    //    }
    //    else
    //        plcKeywordHolder3.Visible = false;
    //}


    protected void rpKeyword_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");

            if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 2)
                hf.NavigateUrl = GetRouteUrl("Keyword", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()),
                    Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });

            if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 3)
            {
                string Page = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();
                hf.NavigateUrl = Page.ToLower().StartsWith("http") ? Page : (Page.ToLower().StartsWith("/") ? Page : "http://" + Page);
            }

            //  hf.NavigateUrl = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString().ToLower().StartsWith("http") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString() : ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString().ToLower().StartsWith("/") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString() : "http://" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();
        }
    }

    //protected void rpKeywordHolder3_ItemDataBound(object sender, RepeaterItemEventArgs e)
    //{
    //    if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
    //    {
    //        HyperLink hf = (HyperLink)e.Item.FindControl("UrlHolder3");

    //        if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 2)
    //            hf.NavigateUrl = GetRouteUrl("Keyword", new
    //            {
    //                Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()),
    //                Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"]
    //            });

    //        if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 3)
    //        {
    //            string Page = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();
    //            hf.NavigateUrl = Page.ToLower().StartsWith("http") ? Page : (Page.ToLower().StartsWith("/") ? Page : "http://" + Page);
    //        }

           
    //    }
    //}

    #endregion BindKeyword


    protected void btnCheckPassword_Click(object sender, EventArgs e)
    {
        if (RouteData.Values.Count > 0)
        {
            if (RouteData.Values["Id"] != null)
            {
                DataTable Dt_News = Portal.BlogPosts.CheckPassword(Convert.ToInt32(RouteData.Values["Id"]), txtPass.Text);
                if (Dt_News.Rows.Count > 0)
                {
                    DataTable Dt = Portal.BlogPosts.SelectRow(Convert.ToInt32(RouteData.Values["Id"]));
                    if (Dt.Rows.Count > 0)
                    {
                        BindData(Dt);
                    }
                }
                else
                    lblError.Text = Resources.Resource.IncorrectPass;
            }
        }
    }
}

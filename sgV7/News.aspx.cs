using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

using Portal;
using System.Web.UI.HtmlControls;
using System.Web.Services;

public partial class News : System.Web.UI.Page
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

        //            BindKeywordHolder3(Convert.ToInt32(RouteData.Values["Id"]));

        //            DataTable Dt_News = Portal.News.SelectRow(Convert.ToInt32(RouteData.Values["Id"]));

        //            if (Dt_News.Rows.Count > 0)
        //            {


        //                if (Request.Cookies["RefererBackCookie"] == null)
        //                {
        //                    HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
        //                    MyCookie.Expires = DateTime.Now.AddHours(1);
        //                    Response.Cookies.Add(MyCookie);
        //                }

        //                if (Dt_News.Rows[0]["NewsCategoryId"].ToString() != "")
        //                {


        //                    BindParentHolder3(Convert.ToInt32(Dt_News.Rows[0]["NewsCategoryId"]));
        //                }
        //                else
        //                    ParentHolder3.Visible = false;

        //                hfCommentHolder3.Value = Function.GetNullString(Dt_News.Rows[0]["Comment"]);
        //                if (Convert.ToInt16(Dt_News.Rows[0]["Comment"]) == 1)//نظر سنجی فعال نباشد
        //                {
        //                    pnlCommentHolder3.Visible = false;
        //                }
        //                else
        //                {
        //                    Boolean? IsShow = true;
        //                    if (Convert.ToInt16(Dt_News.Rows[0]["Comment"]) == 2)//نظر سنجی یدون تائید فعال باشد
        //                        IsShow = null;
        //                    #region Comment
        //                    Module_Comments Comments = (Module_Comments)Page.LoadControl("~/Module/Comments.ascx");
        //                    Comments.TableId = Convert.ToInt32(RouteData.Values["Id"]);
        //                    Comments.TypeTable = (Int16)Portal.EnumHelper.EnumTableType.News;
        //                    Comments.UserId = Session["UserId"] != null ? Int32.Parse(Session["UserId"].ToString().Split('~')[0]) : 0;
        //                    Comments.AdminId = Session["Admin"] != null ? Int32.Parse(Session["Admin"].ToString()) : 0;
        //                    Comments.IsShow = IsShow;
        //                    plcCommentHolder3.Controls.Add(Comments);
        //                    if (ScriptManager.GetCurrent(this) == null)
        //                    {
        //                        ScriptManager sMgr = new ScriptManager();
        //                        Page.Form.Controls.AddAt(0, sMgr);
        //                    }
        //                    #endregion Comment
        //                }

        //                //----------------------------------------Favorite---------------------------------

        //                //Module_Favorites Favorites = (Module_Favorites)Page.LoadControl("~/Module/Favorites.ascx");
        //                //Favorites.CheckAddscript = true;
        //                //Favorites.TableId = Convert.ToInt32(RouteData.Values["Id"]);
        //                //Favorites.TableType = (Int16)Portal.EnumHelper.EnumTableType.News;
        //                //Favorites.UserId = Session["UserId"] != null ? Int32.Parse(Session["UserId"].ToString().Split('~')[0]) : 0;
        //                //Favorites.DataBind();
        //                //plcFavoriteHolder3.Controls.Add(Favorites);

        //                LblTitleHolder3.Text = Function.GetNullString(Dt_News.Rows[0]["Title"]);
        //                LblDescriptionHolder3.Text = Function.GetNullString(Dt_News.Rows[0]["Descriprion"]);
        //                this.Title = Function.GetNullString(RouteData.Values["Title"].ToString().Replace('-', ' '));

        //                this.MetaDescription = Function.GetNullString(Dt_News.Rows[0]["MetaDescription"]) != null ? Dt_News.Rows[0]["MetaDescription"].ToString() : Function.GetNullString(Dt_News.Rows[0]["Summary"]);

        //                if (Dt_News.Rows[0]["Keyword"] != "")
        //                {
        //                    this.MetaKeywords = Function.GetNullString(Dt_News.Rows[0]["KeyWord"].ToString().Replace('،', ','));

                           
        //                }


                      


        //            }
        //        }
        //    }
        //}
        //else
        //{
           // if (this.Master.FindControl("ContentPlaceHolder3") != null)
           // this.Master.FindControl("ContentPlaceHolder3").Visible = false;
            if (RouteData.Values.Count > 0)
            {
                if (RouteData.Values["Id"] != null)
                {

                    BindKeyword(Convert.ToInt32(RouteData.Values["Id"]));

                    DataTable Dt_News = Portal.News.SelectRow(Convert.ToInt32(RouteData.Values["Id"]));

                    if (Dt_News.Rows.Count > 0)
                    {


                        if (Request.Cookies["RefererBackCookie"] == null)
                        {
                            HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
                            MyCookie.Expires = DateTime.Now.AddHours(1);
                            Response.Cookies.Add(MyCookie);
                        }

                        if (Dt_News.Rows[0]["NewsCategoryId"].ToString() != "")
                        {


                            BindParent(Convert.ToInt32(Dt_News.Rows[0]["NewsCategoryId"]));
                        }
                        else
                            Parent.Visible = false;

                        hfComment.Value = Function.GetNullString(Dt_News.Rows[0]["Comment"]);
                        if (Convert.ToInt16(Dt_News.Rows[0]["Comment"]) == 1)//نظر سنجی فعال نباشد
                        {
                            pnlComment.Visible = false;
                        }
                        else
                        {
                            Boolean? IsShow = true;
                            if (Convert.ToInt16(Dt_News.Rows[0]["Comment"]) == 2)//نظر سنجی یدون تائید فعال باشد
                                IsShow = null;
                            #region Comment
                            Module_Comments Comments = (Module_Comments)Page.LoadControl("~/Module/Comments.ascx");
                            Comments.TableId = Convert.ToInt32(RouteData.Values["Id"]);
                            Comments.TypeTable = (Int16)Portal.EnumHelper.EnumTableType.News;
                            Comments.UserId = Session["UserId"] != null ? Int32.Parse(Session["UserId"].ToString().Split('~')[0]) : 0;
                            Comments.AdminId = Session["Admin"] != null ? Int32.Parse(Session["Admin"].ToString()) : 0;
                            Comments.IsShow = IsShow;
                            plcComment.Controls.Add(Comments);
                            if (ScriptManager.GetCurrent(this) == null)
                            {
                                ScriptManager sMgr = new ScriptManager();
                                Page.Form.Controls.AddAt(0, sMgr);
                            }
                            #endregion Comment
                        }

                        //----------------------------------------Favorite---------------------------------

                        Module_Favorites Favorites = (Module_Favorites)Page.LoadControl("~/Module/Favorites.ascx");
                        Favorites.CheckAddscript = true;
                        Favorites.TableId = Convert.ToInt32(RouteData.Values["Id"]);
                        Favorites.TableType = (Int16)Portal.EnumHelper.EnumTableType.News;
                        Favorites.UserId = Session["UserId"] != null ? Int32.Parse(Session["UserId"].ToString().Split('~')[0]) : 0;
                        Favorites.DataBind();
                        plcFavorite.Controls.Add(Favorites);

                        LblTitle.Text = Function.GetNullString(Dt_News.Rows[0]["Title"]);
                        LblDescription.Text = Function.GetNullString(Dt_News.Rows[0]["Descriprion"]);
                        this.Title = Function.GetNullString(RouteData.Values["Title"].ToString().Replace('-', ' '));

                        this.MetaDescription = Function.GetNullString(Dt_News.Rows[0]["MetaDescription"]) != null ? Dt_News.Rows[0]["MetaDescription"].ToString() : Function.GetNullString(Dt_News.Rows[0]["Summary"]);

                        if (Dt_News.Rows[0]["Keyword"] != "")
                        {
                            this.MetaKeywords = Function.GetNullString(Dt_News.Rows[0]["KeyWord"].ToString().Replace('،', ','));

                            // BindKeyword(Dt_News.Rows[0]["KeyWord"].ToString(), Convert.ToInt32(RouteData.Values["Id"]));
                        }


                        //if (Dt_News.Rows[0]["Image"] != "")
                        //    ImgMenu.ImageUrl = "~/Upload/News/Large/" + Dt_News.Rows[0]["Image"].ToString();
                        //else
                        //    ImgMenu.Visible = false;


                    }
                }
            }

       // }
        //if(!IsPostBack)
       


      
       


    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (RouteData.Values.Count > 0)
            {
                DataTable dtSetting = PageSetting.SelectAll(null, null, new object[] { "PageType", EnumHelper.EnumTableType.News, "FkId", Function.GetNullString(RouteData.Values["Id"]) });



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
                                Right.Attributes.Add("class", "Right col-md-" + dtSetting.Rows[i]["CssColum"].ToString() + " col-sm-" + dtSetting.Rows[i]["CssColum"].ToString() + " col-xs-12");
                                colum -= Convert.ToInt16(dtSetting.Rows[i]["CssColum"].ToString());

                                Right.Visible = true;

                                break;

                            case 3://left
                                Left.InnerHtml = dtSetting.Rows[i]["Script"].ToString();
                                Left.Attributes.Add("class", "Left col-md-" + dtSetting.Rows[i]["CssColum"].ToString() + " col-sm-" + dtSetting.Rows[i]["CssColum"].ToString() + " col-xs-12");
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
                        MainContent.Attributes.Add("class", "News-main col-md-" + colum + " col-sm-" + colum + " col-xs-12");

                    else
                    {
                        if (colum < 0)
                            colum = 12;

                        MainContent.Attributes.Add("class", "News-main  col-md-" + colum + " col-sm-" + colum + " col-xs-12");

                    }

                }


            }
           

        }
    }

    public void BindParent(int Id)
    {

        DataTable dt = Portal.NewsCategory.GetParent(Id);
        for (int i = 0; i < dt.Rows.Count; i++)
        {

            HyperLink hf = new HyperLink();
            hf.NavigateUrl = Page.GetRouteUrl("ListNews", new { Category = dt.Rows[i]["Id"] });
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

    //    DataTable dt = Portal.NewsCategory.GetParent(Id);
    //    for (int i = 0; i < dt.Rows.Count; i++)
    //    {

    //        HyperLink hf = new HyperLink();
    //        hf.NavigateUrl = Page.GetRouteUrl("ListNews", new { Category = dt.Rows[i]["Id"] });
    //        hf.Text = dt.Rows[i]["Title"].ToString();
    //        hfRootHolder3.Controls.Add(hf);
    //        LiteralControl lt = new LiteralControl();
    //        if (i != dt.Rows.Count - 1)
    //            lt.Text = " >";
    //        hfRootHolder3.Controls.Add(lt);
    //    }
    //}

    #region BindKeyword

    public void BindKeyword(int Id)
    {
        DataTable dt = Portal.Keyword.SelectAllReletedKeyword((int)EnumHelper.EnumTableType.News, Id);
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
    //    DataTable dt = Portal.Keyword.SelectAllReletedKeyword((int)EnumHelper.EnumTableType.News, Id);
    //    if (dt.Rows.Count > 0)
    //    {
    //        plcKeywordHolder3.Visible = true;
    //        rpKeywordHolder3.DataSource = dt;
    //        rpKeywordHolder3.DataBind();

    //    }
    //    else
    //        plcKeywordHolder3.Visible = false;
    //}
    //protected void rpKeywordHolder3_ItemDataBound(object sender, RepeaterItemEventArgs e)
    //{
    //}
        protected void rpKeyword_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");


            if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 2)
                hf.NavigateUrl = GetRouteUrl("Keyword", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });

            if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 3)
            {
                string Page = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();
                hf.NavigateUrl = Page.ToLower().StartsWith("http") ? Page : (Page.ToLower().StartsWith("/") ? Page : "http://" + Page);
            }

            //  hf.NavigateUrl = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString().ToLower().StartsWith("http") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString() : ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString().ToLower().StartsWith("/") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString() : "http://" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();



        }
    }

    #endregion BindKeyword
  
}
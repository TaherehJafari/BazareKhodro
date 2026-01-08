using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Portal;
using System.Web.Services;
using System.Configuration;

public partial class Film : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        if (RouteData.Values.Count > 0)
        {
            if (RouteData.Values["Id"] != null)
            {
                DataTable dt = Portal.Film.SelectRow(Convert.ToInt32(RouteData.Values["Id"]));
                if (dt.Rows.Count > 0)
                {
                    //if (System.Configuration.ConfigurationSettings.AppSettings["Master"] == "Temp222Master")
                    //{
                    //    this.Master.FindControl("PanelChild").Visible = true;
                    //    this.Master.FindControl("PanelMain").Visible = false;
                    //    this.Master.FindControl("PanelFooter").Visible = false;
                    //    if (dt.Rows[0]["Password"].ToString() == "")
                    //        BindDataHolder3(dt);
                    //}
                    //else
                    //{
                      //  this.Master.FindControl("ContentPlaceHolder3").Visible = false;
                        if (dt.Rows[0]["Password"].ToString() == "")
                            BindData(dt);
                    //}

                  
                }
            }
        }
    }

    private void BindData(DataTable dt)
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
        MainBlogPost.Visible = true;
        hfComment.Value = Function.GetNullString(dt.Rows[0]["Comment"]);
        if (Convert.ToInt16(dt.Rows[0]["Comment"]) == 1)
        {
            pnlComment.Visible = false;
        }
        else
        {
            Boolean? IsShow = true;
            if (Convert.ToInt16(dt.Rows[0]["Comment"]) == 2)
                IsShow = null;
            #region Comment
            Module_Comments Comments = (Module_Comments)Page.LoadControl("~/Module/Comments.ascx");
            Comments.TableId = Convert.ToInt32(RouteData.Values["Id"]);
            Comments.TypeTable = (Int16)Portal.EnumHelper.EnumTableType.GalleryFilm;
            Comments.UserId = Session["UserId"] != null ? Int32.Parse(UserId) : 0;
            Comments.AdminId = Session["Admin"] != null ? Int32.Parse(Session["Admin"].ToString()) : 0;
            Comments.IsShow = IsShow;
            pnlComment.Controls.Add(Comments);

            #endregion Comment
        }
        if (bool.Parse(dt.Rows[0]["ActiveShowWebsite"].ToString()))
        {
            Module_ContentVisit ContentVisit = (Module_ContentVisit)Page.LoadControl("~/Module/ContentVisit.ascx");
            ContentVisit.TableId = Convert.ToInt32(RouteData.Values["Id"]);
            ContentVisit.TableType = (Int16)Portal.EnumHelper.EnumTableType.GalleryFilm;
            plcVisitCount.Controls.Add(ContentVisit);
        }
        if (bool.Parse(dt.Rows[0]["ActiveLike"].ToString()))
        {
            Module_Like like = (Module_Like)Page.LoadControl("~/Module/Like.ascx");
            like.TableId = Convert.ToInt32(RouteData.Values["Id"]);
            like.TableType = (Int16)Portal.EnumHelper.EnumTableType.GalleryFilm;
            like.CheckAddscript = true;
            plcLike.Controls.Add(like);
        }
        if (bool.Parse(dt.Rows[0]["UseVideoTag"].ToString()))//استفاده از تگ ویدئو برای نمایش فیلم
        {
            if (dt.Rows[0]["Type"].ToString() == "1")
                literalInfo.Text = dt.Rows[0]["ValueType"].ToString();

            else if (dt.Rows[0]["Type"].ToString() == "2")
            {
                string playStatus = "controls";
                if (bool.Parse(dt.Rows[0]["AutoStart"].ToString()))
                    playStatus = "autoplay";

                string Repeat = "";
                if (bool.Parse(dt.Rows[0]["AutoReply"].ToString()))
                    Repeat = "loop";


                literalInfo.Text = @"<video width='100%' height='100%'  poster='/Upload/Film/Large/" + dt.Rows[0]["Image"].ToString() + @"' " + playStatus + @"  " + Repeat + @">
                                        <source src = '/Upload/Film/Video/" + dt.Rows[0]["ValueType"].ToString() + @"' type = 'video/mp4'>
                                        </video>
                           ";
            }
            else
            {
                string playStatus = "controls";
                if (bool.Parse(dt.Rows[0]["AutoStart"].ToString()))
                    playStatus = "autoplay";

                string Repeat = "";
                if (bool.Parse(dt.Rows[0]["AutoReply"].ToString()))
                    Repeat = "loop";

                literalInfo.Text = @"<video width='100%' height='100%' poster='/Upload/Film/Large/" + dt.Rows[0]["Image"].ToString() + @"' " + playStatus + Repeat + @">
                                        <source src = '" + dt.Rows[0]["ValueType"].ToString() + @"' type = 'video/mp4'>
                                        </video>";


            }

        }
        else
        {
            if (dt.Rows[0]["Type"].ToString() == "1")
                literalInfo.Text = dt.Rows[0]["ValueType"].ToString();



            else if (dt.Rows[0]["Type"].ToString() == "2")
                literalInfo.Text = @"<script type='text/javascript'>
                                jwplayer('mediaplayer').setup({

                        flashplayer: '/Themes/Clips/JwPlayer/newJwPlayer/jwplayer.flash.swf',
                                    file: '/Upload/Film/Video/" + dt.Rows[0]["ValueType"].ToString() + @"',
                                    image: '/Upload/Film/Large/" + dt.Rows[0]["Image"].ToString() + @"',
                                    title: '" + dt.Rows[0]["Title"].ToString() + @"',
                                    autostart:'" + bool.Parse(dt.Rows[0]["AutoStart"].ToString()) + @"',
                                    repeat: '" + bool.Parse(dt.Rows[0]["AutoReply"].ToString()) + @"'
                                });
                            </script>
                            ";
            else
                literalInfo.Text = @"<script type='text/javascript'>
                                jwplayer('mediaplayer').setup({
                        flashplayer: '/Themes/Clips/JwPlayer/newJwPlayer/jwplayer.flash.swf',
                                    file: '" + dt.Rows[0]["ValueType"].ToString() + @"',
                                    image: '/Upload/Film/Large/" + dt.Rows[0]["Image"].ToString() + @"',
                                    title: '" + dt.Rows[0]["Title"].ToString() + @"',
                                    autostart:'" + bool.Parse(dt.Rows[0]["AutoStart"].ToString()) + @"',
                                    repeat: '" + bool.Parse(dt.Rows[0]["AutoReply"].ToString()) + @"'
                                });
                            </script>
                            ";
        }

        lblDes.Text = dt.Rows[0]["Description"].ToString();
        this.Title = Function.GetNullString(dt.Rows[0]["Title"].ToString());
        LblTitle.Text = Function.GetNullString(dt.Rows[0]["Title"].ToString());
        this.MetaDescription = Function.GetNullString(dt.Rows[0]["MetaDescription"]) != null ? dt.Rows[0]["MetaDescription"].ToString() : Function.GetNullString(dt.Rows[0]["Summery"]);

        if (dt.Rows[0]["Keyword"].ToString() != "")
            this.MetaKeywords = Function.GetNullString(dt.Rows[0]["KeyWord"].ToString().Replace('،', ','));
    }
    //private void BindDataHolder3(DataTable dt)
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
    //    pnlPassHolder3.Visible = false;
    //    MainBlogPostHolder3.Visible = true;
    //    hfCommentHolder3.Value = Function.GetNullString(dt.Rows[0]["Comment"]);
    //    if (Convert.ToInt16(dt.Rows[0]["Comment"]) == 1)
    //    {
    //        pnlCommentHolder3.Visible = false;
    //    }
    //    else
    //    {
    //        Boolean? IsShow = true;
    //        if (Convert.ToInt16(dt.Rows[0]["Comment"]) == 2)
    //            IsShow = null;
    //        #region Comment
    //        Module_Comments Comments = (Module_Comments)Page.LoadControl("~/Module/Comments.ascx");
    //        Comments.TableId = Convert.ToInt32(RouteData.Values["Id"]);
    //        Comments.TypeTable = (Int16)Portal.EnumHelper.EnumTableType.GalleryFilm;
    //        Comments.UserId = Session["UserId"] != null ? Int32.Parse(UserId) : 0;
    //        Comments.AdminId = Session["Admin"] != null ? Int32.Parse(Session["Admin"].ToString()) : 0;
    //        Comments.IsShow = IsShow;
    //        pnlCommentHolder3.Controls.Add(Comments);

    //        #endregion Comment
    //    }
    //    if (bool.Parse(dt.Rows[0]["ActiveShowWebsite"].ToString()))
    //    {
    //        Module_ContentVisit ContentVisit = (Module_ContentVisit)Page.LoadControl("~/Module/ContentVisit.ascx");
    //        ContentVisit.TableId = Convert.ToInt32(RouteData.Values["Id"]);
    //        ContentVisit.TableType = (Int16)Portal.EnumHelper.EnumTableType.GalleryFilm;
    //        plcVisitCountHolder3.Controls.Add(ContentVisit);
    //    }
    //    if (bool.Parse(dt.Rows[0]["ActiveLike"].ToString()))
    //    {
    //        Module_Like like = (Module_Like)Page.LoadControl("~/Module/Like.ascx");
    //        like.TableId = Convert.ToInt32(RouteData.Values["Id"]);
    //        like.TableType = (Int16)Portal.EnumHelper.EnumTableType.GalleryFilm;
    //        like.CheckAddscript = true;
    //        plcLikeHolder3.Controls.Add(like);
    //    }
    //    if (bool.Parse(dt.Rows[0]["UseVideoTag"].ToString()))//استفاده از تگ ویدئو برای نمایش فیلم
    //    {
    //        if (dt.Rows[0]["Type"].ToString() == "1")
    //            literalInfoHolder3.Text = dt.Rows[0]["ValueType"].ToString();

    //        else if (dt.Rows[0]["Type"].ToString() == "2")
    //        {
    //            string playStatus = "controls";
    //            if (bool.Parse(dt.Rows[0]["AutoStart"].ToString()))
    //                playStatus = "autoplay";

    //            string Repeat = "";
    //            if (bool.Parse(dt.Rows[0]["AutoReply"].ToString()))
    //                Repeat = "loop";


    //            literalInfoHolder3.Text = @"<video width='100%' height='100%'  poster='/Upload/Film/Large/" + dt.Rows[0]["Image"].ToString() + @"' " + playStatus + @"  " + Repeat + @">
    //                                    <source src = '/Upload/Film/Video/" + dt.Rows[0]["ValueType"].ToString() + @"' type = 'video/mp4'>
    //                                    </video>
    //                       ";
    //        }
    //        else
    //        {
    //            string playStatus = "controls";
    //            if (bool.Parse(dt.Rows[0]["AutoStart"].ToString()))
    //                playStatus = "autoplay";

    //            string Repeat = "";
    //            if (bool.Parse(dt.Rows[0]["AutoReply"].ToString()))
    //                Repeat = "loop";

    //            literalInfoHolder3.Text = @"<video width='100%' height='100%' poster='/Upload/Film/Large/" + dt.Rows[0]["Image"].ToString() + @"' " + playStatus + Repeat + @">
    //                                    <source src = '" + dt.Rows[0]["ValueType"].ToString() + @"' type = 'video/mp4'>
    //                                    </video>";


    //        }

    //    }
    //    else
    //    {
    //        if (dt.Rows[0]["Type"].ToString() == "1")
    //            literalInfoHolder3.Text = dt.Rows[0]["ValueType"].ToString();



    //        else if (dt.Rows[0]["Type"].ToString() == "2")
    //            literalInfoHolder3.Text = @"<script type='text/javascript'>
    //                            jwplayer('mediaplayer').setup({

    //                    flashplayer: '/Themes/Clips/JwPlayer/newJwPlayer/jwplayer.flash.swf',
    //                                file: '/Upload/Film/Video/" + dt.Rows[0]["ValueType"].ToString() + @"',
    //                                image: '/Upload/Film/Large/" + dt.Rows[0]["Image"].ToString() + @"',
    //                                title: '" + dt.Rows[0]["Title"].ToString() + @"',
    //                                autostart:'" + bool.Parse(dt.Rows[0]["AutoStart"].ToString()) + @"',
    //                                repeat: '" + bool.Parse(dt.Rows[0]["AutoReply"].ToString()) + @"'
    //                            });
    //                        </script>
    //                        ";
    //        else
    //            literalInfoHolder3.Text = @"<script type='text/javascript'>
    //                            jwplayer('mediaplayer').setup({
    //                    flashplayer: '/Themes/Clips/JwPlayer/newJwPlayer/jwplayer.flash.swf',
    //                                file: '" + dt.Rows[0]["ValueType"].ToString() + @"',
    //                                image: '/Upload/Film/Large/" + dt.Rows[0]["Image"].ToString() + @"',
    //                                title: '" + dt.Rows[0]["Title"].ToString() + @"',
    //                                autostart:'" + bool.Parse(dt.Rows[0]["AutoStart"].ToString()) + @"',
    //                                repeat: '" + bool.Parse(dt.Rows[0]["AutoReply"].ToString()) + @"'
    //                            });
    //                        </script>
    //                        ";
    //    }

    //    lblDesHolder3.Text = dt.Rows[0]["Description"].ToString();
    //    this.Title = Function.GetNullString(dt.Rows[0]["Title"].ToString());
    //    LblTitleHolder3.Text = Function.GetNullString(dt.Rows[0]["Title"].ToString());
    //    this.MetaDescription = Function.GetNullString(dt.Rows[0]["MetaDescription"]) != null ? dt.Rows[0]["MetaDescription"].ToString() : Function.GetNullString(dt.Rows[0]["Summery"]);

    //    if (dt.Rows[0]["Keyword"].ToString() != "")
    //        this.MetaKeywords = Function.GetNullString(dt.Rows[0]["KeyWord"].ToString().Replace('،', ','));
    //}
    protected void Page_Load(object sender, EventArgs e)
    {

        //(RouteData.Values = 1کد اسکریپت از سایت های دیگر and 2 = آپلود فیلم and 3 = آدرس فیلم

        //  if (Request.QueryString["FilmId"] != null)
        if (System.Configuration.ConfigurationSettings.AppSettings["Master"] != "Temp222Master")
        {
            if (RouteData.Values.Count > 0)
            {
                if (RouteData.Values["Id"] != null)
                {





                    DataTable dtSetting = PageSetting.SelectAll(null, null, new object[] { "PageType", EnumHelper.EnumTableType.GalleryFilm, "FkId", Function.GetNullString(RouteData.Values["Id"]) });



                    if (dtSetting != null && dtSetting.Rows.Count>0)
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
                                    Right.Attributes.Add("class", "col-md-" + dtSetting.Rows[i]["CssColum"].ToString() + " col-sm-" + dtSetting.Rows[i]["CssColum"].ToString() + " col-xs-12");
                                    colum -= Convert.ToInt16(dtSetting.Rows[i]["CssColum"].ToString());

                                    Right.Visible = true;

                                    break;

                                case 3://left
                                    Left.InnerHtml = dtSetting.Rows[i]["Script"].ToString();
                                    Left.Attributes.Add("class", "col-md-" + dtSetting.Rows[i]["CssColum"].ToString() + " col-sm-" + dtSetting.Rows[i]["CssColum"].ToString() + " col-xs-12");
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
                            MainContent.Attributes.Add("class", "col-md-" + colum + " col-sm-" + colum + " col-xs-12");

                        else
                        {
                            if (colum < 0)
                                colum = 12;

                            MainContent.Attributes.Add("class", "main-film  col-md-" + colum + " col-sm-" + colum + " col-xs-12");

                        }

                    }



                    BindKeyword(Convert.ToInt32(RouteData.Values["Id"]));




                }

            }
        }

    }

    #region BindKeyword

    public void BindKeyword(int Id)
    {
        DataTable dt = Portal.Keyword.SelectAllReletedKeyword((int)EnumHelper.EnumTableType.GalleryFilm, Id);
        if (dt.Rows.Count > 0)
        {
            plcKeyword.Visible = true;
            rpKeyword.DataSource = dt;
            rpKeyword.DataBind();

        }
        else
            plcKeyword.Visible = false;
    }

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

          



        }
    }

    //protected void rpKeywordHolder3_ItemDataBound(object sender, RepeaterItemEventArgs e)
    //{
    //    if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
    //    {
    //        HyperLink hf = (HyperLink)e.Item.FindControl("Url");


    //        if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 2)
    //            hf.NavigateUrl = GetRouteUrl("Keyword", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });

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
                DataTable Dt_News = Portal.Film.CheckPassword(Convert.ToInt32(RouteData.Values["Id"]), txtPass.Text);
                if (Dt_News.Rows.Count > 0)
                {
                    DataTable Dt = Portal.Film.SelectRow(Convert.ToInt32(RouteData.Values["Id"]));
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
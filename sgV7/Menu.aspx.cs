using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web;
using System.Web.UI.HtmlControls;
using Portal;

public partial class Menu : System.Web.UI.Page
{




    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //if (System.Configuration.ConfigurationSettings.AppSettings["Master"] == "Temp222Master")
            //{
            //    this.Master.FindControl("PanelChild").Visible = true;
            //    this.Master.FindControl("PanelMain").Visible = false;
            //    this.Master.FindControl("PanelFooter").Visible = false;
            //    if (RouteData.Values.Count > 0)
            //    {


            //        DataTable dtSetting = PageSetting.SelectAll(null, null, new object[] { "PageType", EnumHelper.EnumTableType.Menu, "FkId", Function.GetNullString(RouteData.Values["Id"]) });



            //        if (dtSetting != null)
            //        {


            //            Int16 colum = 12;

            //            for (int i = 0; i < dtSetting.Rows.Count; i++)
            //            {


            //                switch (Convert.ToInt16(dtSetting.Rows[i]["Position"]))
            //                {
            //                    case 1://top

            //                        Top.Visible = true;
            //                        Top.InnerHtml = dtSetting.Rows[i]["Script"].ToString();
            //                        break;
            //                    case 2://right
            //                        Right.InnerHtml = dtSetting.Rows[i]["Script"].ToString();
            //                        Right.Attributes.Add("class", "Right col-md-" + dtSetting.Rows[i]["CssColum"].ToString() + " col-sm-" + dtSetting.Rows[i]["CssColum"].ToString() + " col-xs-12");
            //                        colum -= Convert.ToInt16(dtSetting.Rows[i]["CssColum"].ToString());

            //                        Right.Visible = true;

            //                        break;

            //                    case 3://left
            //                        Left.InnerHtml = dtSetting.Rows[i]["Script"].ToString();
            //                        Left.Attributes.Add("class", "Left col-md-" + dtSetting.Rows[i]["CssColum"].ToString() + " col-sm-" + dtSetting.Rows[i]["CssColum"].ToString() + " col-xs-12");
            //                        colum -= Convert.ToInt16(dtSetting.Rows[i]["CssColum"].ToString());

            //                        Left.Visible = true;
            //                        break;


            //                    case 4://bottom
            //                        bottom.InnerHtml = dtSetting.Rows[i]["Script"].ToString();
            //                        bottom.Visible = true;
            //                        break;

            //                }


            //            }
            //            if (colum == 12)
            //                Menumain.Attributes.Add("class", "col-md-" + colum + " col-sm-" + colum + " col-xs-12");

            //            else
            //            {
            //                if (colum < 0)
            //                    colum = 12;

            //                Menumain.Attributes.Add("class", "main-menu  col-md-" + colum + " col-sm-" + colum + " col-xs-12");

            //            }

            //        }



            //        DataTable Dt_Menu = Portal.Menu.SelectRow(Convert.ToInt32(RouteData.Values["Id"]));

            //        BindKeyword(Convert.ToInt32(RouteData.Values["Id"]));
            //        if (Dt_Menu.Rows.Count > 0)
            //        {

            //            BindMapHolder3();

            //            if (Convert.ToInt16(Dt_Menu.Rows[0]["Type"]) == 1)
            //            {
            //                Module_Image Image = (Module_Image)Page.LoadControl("~/Module/Image.ascx");
            //                Image.PublicId = 25;
            //                Image.FkId = Function.GetIntegerValue(RouteData.Values["Id"]);
            //                bannerDivHolder3.Controls.Add(Image);
            //            }

            //            if (Convert.ToInt16(Dt_Menu.Rows[0]["Type"]) == 3)
            //            {
            //                if (Convert.ToBoolean(Dt_Menu.Rows[0]["OpenIframe"]))
            //                {
            //                    menuouterHolder3.Visible = false;
            //                    plciframHolder3.Visible = true;

            //                    Module_Image Image = (Module_Image)Page.LoadControl("~/Module/Image.ascx");
            //                    Image.PublicId = 25;
            //                    Image.FkId = Function.GetIntegerValue(RouteData.Values["Id"]);
            //                    Image.Top = 5;
            //                    bannerDivHolder3.Controls.Add(Image);
            //                    plciframHolder3.InnerHtml = "<meta http-equiv='Content-Security-Policy' content='upgrade-insecure-requests'/><iframe id='I1' frameborder='0'  name='I1' style='width:100%;height:100%;min-height:1000px;'  src=" + Dt_Menu.Rows[0]["PageId"] + " onload = 'setIframeHeight2( this.id )'   ></iframe>";//style='float:right;min-height:500px;width:100%; '


            //                }
            //            }
            //            else
            //                LblDescriptionHolder3.Text = Function.GetNullString(Dt_Menu.Rows[0]["Description"]);
            //            //////////////////////////////////////////////
            //            DataTable dt = Portal.Menu.SelectChild(Int32.Parse(RouteData.Values["Id"].ToString()), true);
            //            DataTable dtp = dt.Clone();
            //            if (dt.Rows.Count > 0)
            //            {
            //                divSubcategoryHolder3.Visible = true;
            //                repListCategoryHolder3.DataSource = dt;
            //                repListCategoryHolder3.DataBind();
            //            }
            //            else
            //                divSubcategoryHolder3.Visible = false;


            //            lblTitleHolder3.Text = Function.GetNullString(Dt_Menu.Rows[0]["Title"]);
            //            lblTitle2Holder3.Text = Function.GetNullString(Dt_Menu.Rows[0]["Title"]);

            //            this.Title = Function.GetNullString(Dt_Menu.Rows[0]["Title"]);
            //            this.MetaDescription = Function.GetNullString(Dt_Menu.Rows[0]["MetaDescription"]) != null ? Dt_Menu.Rows[0]["MetaDescription"].ToString() : Function.GetNullString(Dt_Menu.Rows[0]["Sumery"]);


            //            if (Dt_Menu.Rows[0]["KeyWord"] != DBNull.Value)
            //            {
            //                this.MetaKeywords = Dt_Menu.Rows[0]["KeyWord"].ToString();

            //            }

            //        }
            //        else
            //            Response.Redirect("~\\");

            //    }
            //    else
            //        Response.Redirect("~\\");
            //}
            //else
            // {
            // this.Master.FindControl("ContentPlaceHolder3").Visible = false;
            if (RouteData.Values.Count > 0)
            {


                DataTable dtSetting = PageSetting.SelectAll(null, null, new object[] { "PageType", EnumHelper.EnumTableType.Menu, "FkId", Function.GetNullString(RouteData.Values["Id"]) });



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
                        Menumain.Attributes.Add("class", "col-md-" + colum + " col-sm-" + colum + " col-xs-12");

                    else
                    {
                        if (colum < 0)
                            colum = 12;

                        Menumain.Attributes.Add("class", "main-menu  col-md-" + colum + " col-sm-" + colum + " col-xs-12");

                    }

                }



                DataTable Dt_Menu = Portal.Menu.SelectRow(Convert.ToInt32(RouteData.Values["Id"]));

                BindKeyword(Convert.ToInt32(RouteData.Values["Id"]));
                if (Dt_Menu.Rows.Count > 0)
                {
                    //    bool ShowShow = true;




                    //if (dtsetting.Rows.Count > 0)
                    //{
                    //    if (dtsetting.Rows[0]["Value"].ToString() == "1")
                    //    {
                    //        Categorydiv.Visible = false;
                    //        ShowShow = false;
                    //        Menumain.Attributes.Add("class", "col-md-12 main-menu");
                    //    }


                    //}
                    //if(ShowShow==true)      
                    //{
                    //    LblCategory.Text = Function.GetNullString(Dt_Menu.Rows[0]["Title"]);
                    //    CategoryWithSubCategory.CategoryId = Convert.ToInt32(RouteData.Values["Id"]);

                    //}



                    BindMap();
                    //LsitMenu.PublicId = Convert.ToInt16 (Dt_Menu.Rows[0]["PositionId"]);
                    //LsitMenu.ParentId = Convert.ToInt32(RouteData.Values["Id"]);
                    //LsitMenu.CategoryId = Convert.ToInt32(RouteData.Values["Id"]);
                    //LsitMenu.Type = 4;

                    if (Convert.ToInt16(Dt_Menu.Rows[0]["Type"]) == 1)
                    {
                        Module_Image Image = (Module_Image)Page.LoadControl("~/Module/Image.ascx");
                        // Module_Image Image = new Module_Image();
                        Image.PublicId = 25;
                        Image.FkId = Function.GetIntegerValue(RouteData.Values["Id"]);
                        bannerDiv.Controls.Add(Image);
                    }

                    if (Convert.ToInt16(Dt_Menu.Rows[0]["Type"]) == 3)
                    {
                        if (Convert.ToBoolean(Dt_Menu.Rows[0]["OpenIframe"]))
                        {
                            menuouter.Visible = false;
                            plcifram.Visible = true;

                            Module_Image Image = (Module_Image)Page.LoadControl("~/Module/Image.ascx");
                            // Module_Image Image =new  Module_Image();
                            Image.PublicId = 25;
                            Image.FkId = Function.GetIntegerValue(RouteData.Values["Id"]);
                            Image.Top = 5;
                            bannerDiv.Controls.Add(Image);
                            plcifram.InnerHtml = "<meta http-equiv='Content-Security-Policy' content='upgrade-insecure-requests'/><iframe id='I1' frameborder='0'  name='I1' style='width:100%;height:100%;min-height:1000px;'  src=" + Dt_Menu.Rows[0]["PageId"] + " onload = 'setIframeHeight2( this.id )'   ></iframe>";//style='float:right;min-height:500px;width:100%; '

                            // plcifram.InnerHtml = "<meta http-equiv='Content-Security-Policy' content='upgrade-insecure-requests'/><iframe id='I1' frameborder='0' scrolling='no' name='I1' style='width:100%;height:100%;min-height:2750px;'  src=" + Dt_Menu.Rows[0]["PageId"] + " onload = 'setIframeHeight2( this.id )'   ></iframe>";//style='float:right;min-height:500px;width:100%; '
                        }
                    }
                    else
                        LblDescription.Text = Function.GetNullString(Dt_Menu.Rows[0]["Description"]);
                    //////////////////////////////////////////////
                    DataTable dt = Portal.Menu.SelectChild(Int32.Parse(RouteData.Values["Id"].ToString()), true);
                    DataTable dtp = dt.Clone();
                    if (dt.Rows.Count > 0)
                    {
                        divSubcategory.Visible = true;
                        repListCategory.DataSource = dt;
                        repListCategory.DataBind();
                    }
                    else
                        divSubcategory.Visible = false;


                    //foreach (RepeaterItem itemEquipment in repListCategory.Items)
                    //{
                    //    HiddenField hfid = (HiddenField)itemEquipment.FindControl("hfId");
                    //    //to get the dropdown of each line
                    //    Repeater rp = (Repeater)itemEquipment.FindControl("repListCategoryChild");
                    //    dtp.Clear();
                    //    rp.DataSource = GetDataTable(dt.Select("IdParent=" + hfid.Value), dtp);
                    //    rp.DataBind();
                    //}


                    //////////////////////////////////////////////



                    lblTitle.Text = Function.GetNullString(Dt_Menu.Rows[0]["Title"]);
                    lblTitle2.Text = Function.GetNullString(Dt_Menu.Rows[0]["Title"]);

                    this.Title = Function.GetNullString(Dt_Menu.Rows[0]["Title"]);
                    this.MetaDescription = Function.GetNullString(Dt_Menu.Rows[0]["MetaDescription"]) != null ? Dt_Menu.Rows[0]["MetaDescription"].ToString() : Function.GetNullString(Dt_Menu.Rows[0]["Sumery"]);


                    if (Dt_Menu.Rows[0]["KeyWord"] != DBNull.Value)
                    {
                        this.MetaKeywords = Dt_Menu.Rows[0]["KeyWord"].ToString();
                        //  BindKeyword(Dt_Menu.Rows[0]["KeyWord"].ToString(), Convert.ToInt32(RouteData.Values["Id"]));
                    }
                    //else
                    //    plcKeyword.Visible = false;
                    //    if (Dt_Menu.Rows[0]["Image"] != DBNull.Value)
                    //    ImgMenu.ImageUrl = "~/Upload/Menu/small/" + Dt_Menu.Rows[0]["Image"].ToString();
                    //else
                    //    ImgMenu.Visible = false;
                }
                else
                    Response.Redirect("~\\");

            }
            else
                Response.Redirect("~\\");
            // }


        }
    }
    public string GetUrlRss()
    {
        string url = (Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("http") ? (Request.Url.GetLeftPart(UriPartial.Authority)) : ("http://" + Request.Url.GetLeftPart(UriPartial.Authority)));
        return url;
    }
    private DataTable GetDataTable(DataRow[] Dr, DataTable Dt)
    {


        foreach (DataRow thisRow in Dr)
        {
            Dt.Rows.Add(thisRow.ItemArray);
        }
        Dt.AcceptChanges();
        return Dt;
    }


    public int? GetId()
    {

        int? Id = null;
        if (RouteData.Values.Count > 0)
        {
            Id = Convert.ToInt32(RouteData.Values["Id"]);
        }
        return Id;
    }
    public void BindMap()
    {


        DataTable items = Portal.Menu.SelectParent(Convert.ToInt32(RouteData.Values["Id"]));
        for (int i = 0; i < items.Rows.Count; i++)
        {
            HtmlGenericControl div = new HtmlGenericControl("span");
            HyperLink hf = new HyperLink();
            hf.NavigateUrl = GetRouteUrl("Menu", new { Title = Encrypt.EncodeText(items.Rows[i]["Title"].ToString()), Id = items.Rows[i]["Id"] });
            hf.Text = items.Rows[i]["Title"].ToString();
            if (i == items.Rows.Count - 1)
            {
                div.Attributes.Add("class", "TitleDiv");
                HtmlGenericControl h2 = new HtmlGenericControl("h2");
                h2.Controls.Add(hf);
                div.Controls.Add(h2);
                LblSiteMap.Controls.Add(div);
            }
            HtmlGenericControl span = new HtmlGenericControl("span");
            span.InnerHtml = "»";
            //hf.CssClass = "Title";
            span.Attributes.Add("class", "Sp");
            if (i != items.Rows.Count - 1)
            {
                div.Attributes.Add("class", "TitleDiv");
                div.Controls.Add(hf);
                LblSiteMap.Controls.Add(div);
                LblSiteMap.Controls.Add(span);
            }


        }

    }

    //public void BindMapHolder3()
    //{


    //    DataTable items = Portal.Menu.SelectParent(Convert.ToInt32(RouteData.Values["Id"]));
    //    for (int i = 0; i < items.Rows.Count; i++)
    //    {
    //        HtmlGenericControl div = new HtmlGenericControl("span");
    //        HyperLink hf = new HyperLink();
    //        hf.NavigateUrl = GetRouteUrl("Menu", new { Title = Encrypt.EncodeText(items.Rows[i]["Title"].ToString()), Id = items.Rows[i]["Id"] });
    //        hf.Text = items.Rows[i]["Title"].ToString();
    //        if (i == items.Rows.Count - 1)
    //        {
    //            div.Attributes.Add("class", "TitleDiv");
    //            HtmlGenericControl h2 = new HtmlGenericControl("h2");
    //            h2.Controls.Add(hf);
    //            div.Controls.Add(h2);
    //            LblSiteMapHolder3.Controls.Add(div);
    //        }
    //        HtmlGenericControl span = new HtmlGenericControl("span");
    //        span.InnerHtml = "»";
    //        //hf.CssClass = "Title";
    //        span.Attributes.Add("class", "Sp");
    //        if (i != items.Rows.Count - 1)
    //        {
    //            div.Attributes.Add("class", "TitleDiv");
    //            div.Controls.Add(hf);
    //            LblSiteMapHolder3.Controls.Add(div);
    //            LblSiteMapHolder3.Controls.Add(span);
    //        }


    //    }

    //}
    #region BindKeyword

    public void BindKeyword(int Id)
    {
        DataTable dt = Portal.Keyword.SelectAllReletedKeyword((int)EnumHelper.EnumTableType.Menu, Id);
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

            //  hf.NavigateUrl = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString().ToLower().StartsWith("http") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString() : ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString().ToLower().StartsWith("/") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString() : "http://" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();



        }
    }

    #endregion BindKeyword
}
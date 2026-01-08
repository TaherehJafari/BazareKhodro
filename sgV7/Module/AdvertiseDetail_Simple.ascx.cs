using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Web.UI.HtmlControls;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Web.Services;
using System.Collections.Specialized;
using System.Net;
using System.Text;

public partial class Module_AdvertiseDetail_Simple : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (HttpContext.Current.Request.RequestContext.RouteData.Values.Count > 0)
        {
            if (HttpContext.Current.Request.RequestContext.RouteData.Values["AdvertiseId"] != null)
            {
                if (ScriptManager.GetCurrent(Page) == null)
                {
                    ScriptManager sMgr = new ScriptManager();
                    Page.Form.Controls.AddAt(0, sMgr);
                }
                int AdvId = Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["AdvertiseId"]);
                Module_Favorites Favorites = (Module_Favorites)Page.LoadControl("~/Module/Favorites.ascx");
                Favorites.CheckAddscript = true;
                Favorites.TableId = AdvId;
                Favorites.TableType = (Int16)Portal.EnumHelper.EnumTableType.Advertisment;
                Favorites.UserId = Session["UserId"] != null ? Int32.Parse(Session["UserId"].ToString()) : 0;
                Favorites.DataBind();
                plcFavorite.Controls.Add(Favorites);
            }
        }

        DataTable Dt_Advertise = null;
        //if (!IsPostBack)
        {
            hfVerificationCode.Value = GeneratePassword();
            if (HttpContext.Current.Request.RequestContext.RouteData.Values.Count > 0)
            {
                if (HttpContext.Current.Request.RequestContext.RouteData.Values["AdvertiseId"] != null)
                {
                    int AdvertiseId = Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["AdvertiseId"]);

                    Dt_Advertise = Advertisment.SelectAll(null, null, null, new object[] { "Id", AdvertiseId });
                    if (Dt_Advertise.Rows.Count > 0)
                    {
                        try
                        {
                            if (Session["Admin"] == null || Session["Admin"].ToString() == string.Empty)
                                if (Convert.ToBoolean(Dt_Advertise.Rows[0]["IsSpecial"]))
                                {
                                    if (Session["UserId"] == null || Session["UserId"].ToString() == string.Empty)
                                    {
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "notLogedIn", "SendToLogin();", true);
                                        return;
                                    }
                                    if (!Advertisment.VisitSpecialAdv(Convert.ToInt32(HttpContext.Current.Session["UserId"]), AdvertiseId))
                                    {
                                        ScriptManager.RegisterStartupScript(this, typeof(Page), "MaximumVisit", "SendToList();", true);
                                        return;
                                    }
                                }
                            //----------------------insert visiteAdvertis-------------
                            DataRow Dr_visit = Advertisment.UpdateVisit(AdvertiseId, new object[] { "UserId", Session["UserId"] });

                            //----------------------productProperty-----------------------------
                            divsummery.InnerHtml = Dt_Advertise.Rows[0]["Description"].ToString().Replace("\n\r", "<br />").Replace("\n", "<br />");

                            if (Dt_Advertise.Rows[0]["Description"].ToString().Length <= 160)
                                Page.MetaDescription = Dt_Advertise.Rows[0]["Description"].ToString();
                            else
                                Page.MetaDescription = Dt_Advertise.Rows[0]["Description"].ToString().Substring(0, 160);

                            Page.Title = Dt_Advertise.Rows[0]["Title"].ToString();

                            #region  add Open Graph (Facebook)
                            HtmlMeta taggraph = new HtmlMeta();
                            taggraph.Name = "og:title";
                            taggraph.Content = Dt_Advertise.Rows[0]["Title"].ToString();
                            Page.Header.Controls.Add(taggraph);

                            HtmlMeta tag = new HtmlMeta();
                            tag.Name = "og:description ";
                            tag.Content = Dt_Advertise.Rows[0]["Description"].ToString();
                            Page.Header.Controls.Add(tag);

                            HtmlMeta tagurl = new HtmlMeta();
                            tagurl.Name = "og:url";
                            tagurl.Content = Request.Url.ToString();
                            Page.Header.Controls.Add(tagurl);

                            HtmlMeta tagtype = new HtmlMeta();
                            tagtype.Name = "og:type";
                            tagtype.Content = "product";
                            Page.Header.Controls.Add(tagtype);

                            #region  add twitter
                            //twitter tag
                            HtmlMeta twitter = new HtmlMeta();
                            twitter.Name = "twitter:card";
                            twitter.Content = "Description";
                            this.Page.Header.Controls.Add(tagtype);
                            #endregion  add Open Graph (Facebook)

                            HtmlMeta twittertitle = new HtmlMeta();
                            twittertitle.Name = "twitter:title";
                            twittertitle.Content = Dt_Advertise.Rows[0]["Title"].ToString();
                            this.Page.Header.Controls.Add(twittertitle);

                            HtmlMeta twitterDes = new HtmlMeta();
                            twitterDes.Name = "twitter:description";
                            twitterDes.Content = Dt_Advertise.Rows[0]["Description"].ToString();
                            Page.Header.Controls.Add(twitterDes);
                            #endregion add twitter

                            HtmlLink seoTag = new HtmlLink();
                            seoTag.Attributes.Add("rel", "canonical");
                            seoTag.Href = Request.Url.AbsoluteUri;
                            Page.Header.Controls.Add(seoTag);

                            divPrice.Attributes["style"] = "visibility: visible";
                            if (Convert.ToBoolean(Dt_Advertise.Rows[0]["PriceType"]))
                            {
                                lblprice.Text = Function.GetNullString(Dt_Advertise.Rows[0]["PriceTypeDesc"]);
                                divFPrice.Visible = false;
                            }
                            else
                            {
                                LabelPrice.Visible = false;
                            }
                            lblTitle.Text = Function.GetNullString(Dt_Advertise.Rows[0]["Title"]);
                            if (Dt_Advertise.Rows[0]["ShortUrl"] != null && Dt_Advertise.Rows[0]["ShortUrl"].ToString() != string.Empty)
                                lblShortLink.Text = Request.Url.GetLeftPart(UriPartial.Authority).Replace("http://", "").Replace("https://", "") + "/" + Function.GetNullString(Dt_Advertise.Rows[0]["ShortUrl"]);
                            else
                                lblShortLink.Text = "ندارد";
                            lblProvinceName.Text = Function.GetNullString(Dt_Advertise.Rows[0]["ProvinceName"]);
                            lblCityName.Text = Function.GetNullString(Dt_Advertise.Rows[0]["CityName"]);
                            lblRegion.Text = Function.GetNullString(Dt_Advertise.Rows[0]["RegionName"]);
                            lblPhoneNumber.Text = Function.GetNullString(Dt_Advertise.Rows[0]["Mobile"]);//"09139064317";//

                            //-----------------------------------------
                            string Keyword = ",";
                            if (Convert.ToBoolean(Dt_Advertise.Rows[0]["IsSpecial"]))
                            {
                                dvSepecial.Visible = true;
                            }

                            //------------------------detail & detailValue-----------------------
                            ViewState["CategoryId"] = Dt_Advertise.Rows[0]["CategoryId"];
                            ViewState["ATypeId"] = Dt_Advertise.Rows[0]["ATypeId"];
                            btnHidden_Click(null, null);
                            DataTable dtValues = AdvertiseFValues.SelectAll(new object[] { "AdvertiseId", AdvertiseId });
                            if (dtValues.Rows.Count > 0)
                            {
                                foreach (DataRow dr in dtValues.Rows)
                                {
                                    Label txt = divFields.FindControl("txt_" + dr["SpecialFieldId_fk"]) as Label;
                                    if (txt != null)
                                    {
                                        switch (Convert.ToInt16(dr["Type"]))
                                        {
                                            case 1:
                                                if (Convert.ToInt16(dr["TextType"]) == 1)
                                                    txt.Text = SplitMoney(dr["Value"].ToString());
                                                else
                                                    txt.Text = dr["Value"].ToString();
                                                break;
                                            case 2:
                                                if (Convert.ToBoolean(dr["Value"].ToString()))
                                                    txt.Text = "<i class='fa fa-check'></i>";
                                                else
                                                    txt.Text = "<i class='fa fa-times'></i>";
                                                break;
                                            case 3:
                                            case 5:
                                                txt.Text = dr["ValueName"].ToString();
                                                break;
                                            case 6:
                                                txt.Text = SplitMoney(dr["Value"].ToString()) + " " + dr["PriceUnit"].ToString(); ;
                                                break;
                                        }
                                    }
                                    else
                                    {
                                        HyperLink hl = divFields.FindControl("Hl_" + dr["SpecialFieldId_fk"]) as HyperLink;
                                        if (hl != null)
                                        {
                                            hl.NavigateUrl = dr["Value"].ToString();
                                            hl.Target = "_blank";
                                            hl.Text = dr["Value"].ToString();
                                        }
                                    }
                                }
                            }

                            //--------------------Gallery--------------------------------------------
                            string DefualImage = "";
                            try
                            {
                                BindImage(AdvertiseId, ref DefualImage);
                            }
                            catch { }

                            zoom_03f.Alt = Function.GetNullString(Dt_Advertise.Rows[0]["Title"]);
                            if (DefualImage != string.Empty)
                            {
                                zoom_03f.Src = "~/Upload/Image/large/" + DefualImage;
                                zoom_03f.Attributes.Add("data-zoom-image", "../../Upload/Image/large/" + DefualImage);
                            }
                            else
                            {
                                zoom_03f.Src = "../Themes/Public/img/melk-default.jpg";
                            }

                            HtmlMeta imgtag = new HtmlMeta();
                            imgtag.Name = "og:image";
                            imgtag.Content = Request.Url.GetLeftPart(UriPartial.Authority) + "/Upload/Image/Small/" + DefualImage;
                            Page.Header.Controls.Add(imgtag);

                            HtmlMeta twittertag = new HtmlMeta();
                            twittertag.Name = "twitter:image:src";
                            twittertag.Content = Request.Url.GetLeftPart(UriPartial.Authority) + "/Upload/Image/Small/" + DefualImage;
                            Page.Header.Controls.Add(twittertag);

                            //-------------------------------------------------------------------
                            DataTable items = AdvCategory.GetParent(Convert.ToInt32(Dt_Advertise.Rows[0]["CategoryId"]));
                            rpSiteMap.DataSource = items;
                            rpSiteMap.DataBind();
                            HyperLink hfAdv = (HyperLink)rpSiteMap.Controls[rpSiteMap.Controls.Count - 1].Controls[0].FindControl("hfAdvertise");
                            hfAdv.Text = Dt_Advertise.Rows[0]["Title"].ToString();
                            hfAdv.NavigateUrl = Page.GetRouteUrl("AdvertiseDetail", new { Name = Encrypt.EncodeText(Dt_Advertise.Rows[0]["Title"].ToString()), AdvertiseId = Dt_Advertise.Rows[0]["Id"].ToString() });

                            IEnumerable<string> Key = items.AsEnumerable().Select(r => string.Format("{0}", r.Field<string>("Title")));
                            Page.MetaKeywords = string.Join(",", Key) + Keyword;

                            if (Dt_Advertise.Rows[0]["RegionId"] != null && Convert.ToInt32(Dt_Advertise.Rows[0]["RegionId"]) > 0)
                            {
                                HtmlGenericControl div = new HtmlGenericControl("div");
                                div.Attributes.Add("class", "panel panel-info");
                                HtmlGenericControl divTitle = new HtmlGenericControl("div");
                                divTitle.InnerText = "آگهی های مشابه";
                                divTitle.Attributes.Add("class", "panel-heading");
                                div.Controls.Add(divTitle);
                                HtmlGenericControl divAdvertiseList = new HtmlGenericControl("div");
                                divAdvertiseList.Attributes.Add("class", "panel-body");
                                Module_Advertise AdvertisesListOfRegion = (Module_Advertise)Page.LoadControl("~/Module/Advertise.ascx");
                                AdvertisesListOfRegion.RegionId = Convert.ToInt32(Dt_Advertise.Rows[0]["RegionId"]);
                                AdvertisesListOfRegion.CategoryId = Convert.ToInt32(Dt_Advertise.Rows[0]["CategoryId"]);
                                AdvertisesListOfRegion.count = 8;
                                AdvertisesListOfRegion.Mode = 2;
                                AdvertisesListOfRegion.ShowCompare = false;
                                divAdvertiseList.Controls.Add(AdvertisesListOfRegion);

                                div.Controls.Add(divAdvertiseList);
                                pnlRelatedAdv.Controls.Add(div);
                            }
                        }
                        catch (Exception ex)
                        { }
                    }
                }
            }
        }
    }
    protected string GeneratePassword()
    {
        Random rand = new Random();
        return rand.Next(100000, 999999).ToString();
    }
    protected void btnHidden_Click(object sender, EventArgs e)
    {
        DataTable dt = AdvCategory.GetCategoryFields(Convert.ToInt32(ViewState["CategoryId"]));
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                if (dr["Type"].ToString() == "7")
                {
                    DataTable dtType = AdvType.ParamSelectAll(new object[] { "TypeId", Convert.ToInt32(ViewState["ATypeId"]), "SpecialFieldId", dr["SpecialFieldId_fk"] });
                    if (dtType != null && dtType.Rows.Count > 0)
                    {
                        HtmlGenericControl dvContainer = new HtmlGenericControl("div");
                        dvContainer.Attributes.Add("class", "col-md-12 col-sm-12 col-xs-12 noPad");

                        Label lblTitle = new Label();
                        lblTitle.Attributes.Add("class", "lbl-right");
                        lblTitle.Text = dr["Title"].ToString() + " :";
                        dvContainer.Controls.Add(lblTitle);

                        HyperLink hl = new HyperLink();
                        hl.Attributes.Add("class", "lbl-left");
                        hl.ID = "Hl_" + dr["SpecialFieldId_fk"].ToString();
                        dvContainer.Controls.Add(hl);

                        divFields.Controls.Add(dvContainer);
                    }
                }
                else
                {
                    HtmlGenericControl dvContainer = new HtmlGenericControl("div");
                    dvContainer.Attributes.Add("class", "col-md-12 col-sm-12 col-xs-12 noPad");
                    Label lblTitle = new Label();
                    lblTitle.Attributes.Add("class", "lbl-right");
                    lblTitle.Text = dr["Title"].ToString() + " :";
                    dvContainer.Controls.Add(lblTitle);
                    Label txt = new Label();
                    txt.Attributes.Add("class", "lbl-left");
                    txt.ID = "txt_" + dr["SpecialFieldId_fk"].ToString();
                    dvContainer.Controls.Add(txt);


                    if (dr["Type"].ToString() == "6")
                        divFPrice.Controls.Add(dvContainer);
                    else
                        divFields.Controls.Add(dvContainer);
                }
            }
        }
    }
    public void BindImage(int AdvId, ref string DefualImage)
    {
        DataTable dtTabImage = Portal.Image.SelectAll(null, null, new object[] { "AvdertiseId", AdvId, "MasterPage", ConfigurationManager.AppSettings["Master"] });

        repGallery.DataSource = dtTabImage;
        repGallery.DataBind();

        if (dtTabImage.Rows.Count > 0)
        {
            DefualImage = dtTabImage.Rows[0]["Image"].ToString();
            zoom_03f.Src = "~/Upload/Image/large/" + DefualImage;
            zoom_03f.Alt = Function.GetNullString(dtTabImage.Rows[0]["Title"]);
            zoom_03f.Attributes.Add("data-zoom-image", "../../Upload/Image/large/" + DefualImage);
            string myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" >\n";
            myScript += "  $(window).load(function () { rb0101(); });";
            myScript += "\n\n </script>";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "myKey", myScript, false);
        }
    }
    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
    {
        string Value = "";
        string[] splitedMoney = Money.Split('.');
        while (splitedMoney[0].Length > 3)
        {
            Value = splitedMoney[0].Substring(splitedMoney[0].Length - 3, 3) + Value;
            Value = ',' + Value;

            splitedMoney[0] = splitedMoney[0].Substring(0, splitedMoney[0].Length - 3);
        }
        if (splitedMoney[0].Length != 0)
        {
            Value = splitedMoney[0] + Value;
            if (splitedMoney.Length > 1 && splitedMoney[1] != null && splitedMoney[1] != string.Empty)
                Value = Value + "." + splitedMoney[1];
        }
        return Value;
    }
    #endregion splitMoney

    protected void btnOK_Click(object sender, EventArgs e)
    {
        int AdvertiseId = Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["AdvertiseId"]);
        DataRow drRet = AdvReportProblem.InsertRow(txtPhone.Text, false, txtProTitle.Text, AdvertiseId, txtProDesc.Text, new object[] { "UserId", Session["UserId"] });
        if (drRet != null && Convert.ToBoolean(drRet["Valid"]))
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "ProblemReport", "CloseProblemReport();", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "msgErr", "SuccessSubmit('عملیات انجام نشد.');", true);
        }
    }

    protected void btnOK2_Click(object sender, EventArgs e)
    {
        int AdvertiseId = Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["AdvertiseId"]);
        DataRow drRet = AdvVisitRequest.InsertRow(txtFullName.Text, txtDesc.Text, txtNCode.Text, txtMobile.Text, txtAddress.Text, txtPhoneNum.Text,
            dpVisitDate.Text, AdvertiseId, new object[] { "UserId", Session["UserId"] });
        if (drRet != null && Convert.ToBoolean(drRet["Valid"]))
        {
            txtFullName.Text = txtDesc.Text = txtNCode.Text = txtMobile.Text = txtAddress.Text = txtPhoneNum.Text = string.Empty;
            chbConditions.Checked = false;
            //btnCallOk.Visible = false;
            dpVisitDate.Text = string.Empty;
            ScriptManager.RegisterStartupScript(this, typeof(Page), "AlertVisitSaved", "CloseRequestModal();", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "msgErr", "SuccessSubmit('عملیات انجام نشد.');", true);
        }
    }

    //protected void chbConditions_CheckedChanged(object sender, EventArgs e)
    //{
    //    if (chbConditions.Checked)
    //        btnCallOk.Visible = true;
    //    else
    //        btnCallOk.Visible = false;
    //}
}
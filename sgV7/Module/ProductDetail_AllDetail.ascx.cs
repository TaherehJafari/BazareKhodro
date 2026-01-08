using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Web.UI.HtmlControls;
using System.Web.Services;
using System.Text.RegularExpressions;
using System.Xml;
using System.Text;
using Tools.GetLocation;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;

public partial class Module_ProductDetail_AllDetail : System.Web.UI.UserControl
{
    private static int? color = null;
    private static int? size = null;
    private static DataTable dtGenerate;
    public static string latitude = "";
    public static string longitude = "";

    protected void Page_Init(object sender, EventArgs e)//به خاطر مقدار دهی ماژول کامنت گذاری اطلااعات به جای پیج لود در پیری لود ،لود می شوند
    {
        Session["startConversion"] = false;//رفع خطای The state information is invalid for this page and might be corrupted.


        DataTable Dt_Product = null;
        //  ----------------------------comment------------------
        if (HttpContext.Current.Request.RequestContext.RouteData.Values.Count > 0)
        {
            if (HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"] != null)
            {
                int ProductId = Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]);

                Dt_Product = Portal.Product.Product_SelectOne(ProductId);
                if (Dt_Product.Rows.Count > 0)
                {
                    ViewState["ProducerId"] = Dt_Product.Rows[0]["CreatBy"].ToString();
                    hfProducerId.Value = Dt_Product.Rows[0]["CreatBy"].ToString();
                    lblProducer.Text = Dt_Product.Rows[0]["CompanyName"].ToString();
                    imgLogo.ImageUrl = "~/Upload/Concert/Manager/" + Dt_Product.Rows[0]["CompanyLogo"].ToString();
                    CommentType.Value = Dt_Product.Rows[0]["ComentId"].ToString();

                    if (Function.GetNullString(Dt_Product.Rows[0]["ComentId"]) == "3" || Function.GetNullString(Dt_Product.Rows[0]["ComentId"]) == "2")
                    {
                        Boolean? IsShow = true;
                        if (Function.GetNullString(Dt_Product.Rows[0]["ComentId"]) == "2")//نظر سنجی یدون تائید فعال باشد
                            IsShow = null;
                        Module_Comments Comments = (Module_Comments)Page.LoadControl("~/Module/Comments.ascx");
                        Comments.TableId = ProductId;
                        Comments.TypeTable = (Int16)Portal.EnumHelper.EnumTableType.Product;
                        Comments.UserId = Session["UserId"] != null ? Int32.Parse(Session["UserId"].ToString()) : 0;
                        Comments.AdminId = Session["Admin"] != null ? Int32.Parse(Session["Admin"].ToString()) : 0;
                        Comments.IsShow = IsShow;
                        Comments.DataBind();
                        plcComment.Controls.Add(Comments);
                        //Licom.Visible = true;
                        //Tabcom.Visible = true;
                    }
                    else
                    {
                        Licom.Visible = false;
                        Tabcom.Visible = false;
                    }
                    //hfProducerId.Text = Dt_Product.Rows[0]["CreatBy"].ToString();
                    //--------------------------RelatedProduct----------------------------
                    ProductsListOfCategories.Mode = 2;
                    if (Dt_Product.Rows[0]["TypeRelated"] != null && Dt_Product.Rows[0]["TypeRelated"].ToString() != string.Empty)
                    {
                        if (Dt_Product.Rows[0]["TypeRelated"].ToString() == "2")
                        {
                            DataTable dtr = Portal.RelatedProduct.SelectRelatedProduct(ProductId);
                            if (dtr.Rows.Count > 0)
                            {
                                ProductsListOfCategories.Search = dtr.Rows[0]["SearchData"].ToString();
                                ProductsListOfCategories.CountSearch = Function.GetIntegerValue(dtr.Rows[0]["SearchCn"].ToString());
                            }
                        }
                        else
                            ProductsListOfCategories.ProductId = ProductId;
                    }
                    else
                    {
                        ProductsListOfCategories.CategoryId = Convert.ToInt32(Dt_Product.Rows[0]["CategoryId"].ToString());
                        ProductsListOfCategories.ProductId = ProductId;
                        ProductsListOfCategories.CheckForRelated = true;
                    }
                    ProductsListOfCategories.DataBind();
                }
                else
                {
                    ProductsListOfCategories.CategoryId = -1;
                    ProductsListOfCategories.ProductId = -1;
                    ProductsListOfCategories.CheckForRelated = true;
                }

                //----------------------------------------Favorite---------------------------------
                //if (ScriptManager.GetCurrent(Page) == null)
                //{
                //    ScriptManager sMgr = new ScriptManager();
                //    Page.Form.Controls.AddAt(0, sMgr);
                //}

                Module_Favorites Favorites = (Module_Favorites)Page.LoadControl("~/Module/Favorites.ascx");
                Favorites.CheckAddscript = true;
                Favorites.TableId = ProductId;
                Favorites.TableType = (Int16)Portal.EnumHelper.EnumTableType.Product;
                Favorites.UserId = Session["UserId"] != null ? Int32.Parse(Session["UserId"].ToString()) : 0;
                Favorites.DataBind();
                plcFavorite.Controls.Add(Favorites);

                if (Request.Cookies["RefererBackCookie"] == null)
                {
                    HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
                    MyCookie.Expires = DateTime.Now.AddHours(1);
                    Response.Cookies.Add(MyCookie);
                }
            }
        }
        //////////////////////////////
        if (!IsPostBack)
        {



            dtGenerate = new DataTable();
            if (HttpContext.Current.Request.RequestContext.RouteData.Values.Count > 0)
            {
                if (HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"] != null)
                {
                    int ProductId = Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]);
                    DataTable dtRet = Product.GetUserAccess(Function.GetIntegerValue(Session["UserId"]), ProductId);
                    if (Convert.ToBoolean(dtRet.Rows[0]["Valid"]))
                    {
                        BindKeyword(ProductId);
                        //txtQuantity.Attributes.Add("readonly", "readonly");

                        if (Dt_Product.Rows.Count > 0)
                        {
                            if (bool.Parse(Dt_Product.Rows[0]["ComingSoon"].ToString()))
                                divshop.Visible = false;
                            else
                                divshop.Visible = true;

                            try
                            {
                                int minValue = 0;

                                //--------------------------------fileupload------------
                                DataTable Dt_FileUpload = Portal.FileUpload.ProductSelectRow(ProductId, 1);
                                if (Dt_FileUpload.Rows.Count != 0)
                                {
                                    LiUpload.Visible = true;
                                    TabUpload.Visible = true;
                                    repFileUpload.DataSource = Dt_FileUpload;
                                    repFileUpload.DataBind();
                                }

                                //----------------------insert visiteProduct-------------
                                DataRow Dr_visit = Portal.Product.UpdateVisit(ProductId);
                                //----------------------productProperty-----------------------------
                                divsummery.InnerHtml = Dt_Product.Rows[0]["Summery"].ToString().Replace("\r\n", "</br>");

                                if (Dt_Product.Rows[0]["Summery"].ToString().Length <= 160)
                                    Page.MetaDescription = Dt_Product.Rows[0]["Summery"].ToString();
                                else
                                    Page.MetaDescription = Dt_Product.Rows[0]["Summery"].ToString().Substring(0, 160);

                                Page.Title = string.IsNullOrEmpty(Dt_Product.Rows[0]["Tag"].ToString()) ? Dt_Product.Rows[0]["Title"].ToString() : Dt_Product.Rows[0]["Tag"].ToString();

                                #region  add Open Graph (Facebook)
                                HtmlMeta taggraph = new HtmlMeta();
                                taggraph.Name = "og:title";
                                taggraph.Content = string.IsNullOrEmpty(Dt_Product.Rows[0]["Tag"].ToString()) ? Dt_Product.Rows[0]["Title"].ToString() : Dt_Product.Rows[0]["Tag"].ToString();
                                Page.Header.Controls.Add(taggraph);

                                HtmlMeta tag = new HtmlMeta();
                                tag.Name = "og:description ";
                                tag.Content = Dt_Product.Rows[0]["Summery"].ToString();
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
                                twitter.Content = "summary";
                                this.Page.Header.Controls.Add(tagtype);
                                #endregion  add Open Graph (Facebook)

                                HtmlMeta twittertitle = new HtmlMeta();
                                twittertitle.Name = "twitter:title";
                                twittertitle.Content = Dt_Product.Rows[0]["Title"].ToString();
                                this.Page.Header.Controls.Add(twittertitle);

                                HtmlMeta twitterDes = new HtmlMeta();
                                twitterDes.Name = "twitter:description";
                                twitterDes.Content = Dt_Product.Rows[0]["Summery"].ToString();
                                Page.Header.Controls.Add(twitterDes);
                                #endregion add twitter

                                HtmlLink seoTag = new HtmlLink();
                                seoTag.Attributes.Add("rel", "canonical");
                                seoTag.Href = Request.Url.AbsoluteUri;
                                Page.Header.Controls.Add(seoTag);

                                //---------------------price--------------
                                if (!string.IsNullOrEmpty(Function.GetNullString(Dt_Product.Rows[0]["Price"])))
                                {
                                    // divPrice.Style.Clear();
                                    divPrice.Attributes["style"] = "visibility: visible";
                                    // divPrice.Visible = true;
                                    lblprice.Text = Function.GetNullString(Dt_Product.Rows[0]["Price"]);
                                    lblPriceUnit.Text = Function.GetNullString(Dt_Product.Rows[0]["PriceName"]);
                                    lblPriceUnitOff.Text = Function.GetNullString(Dt_Product.Rows[0]["PriceName"]);
                                }
                                //-----------------------------------------
                                lblUnitOfProduct.Text = Function.GetNullString(Dt_Product.Rows[0]["UnitTitle"]);
                                string Keyword = ",";
                                if (Convert.ToBoolean(Dt_Product.Rows[0]["IsSpecial"]))
                                {
                                    dvSepecial.Visible = true;
                                }

                                if (Convert.ToBoolean(Dt_Product.Rows[0]["ComingSoon"]))
                                {
                                    dvCommingSoon.Visible = true;
                                }
                                OnlineShop_LabelProductName.Text = Function.GetNullString(Dt_Product.Rows[0]["Descriptin"]);

                                //------------------------detail & detailValue-----------------------
                                ViewState["CategoryId"] = Dt_Product.Rows[0]["CategoryId"];
                                DataTable dt = Portal.ProductDetail.SelectProductDetailParentResult(Convert.ToInt32(ViewState["CategoryId"]));
                                rpParent.DataSource = dt;
                                rpParent.DataBind();

                                //-------------------------ImpactBuy------------------------------------------
                                rpPImpactBuy.DataSource = Product.Product_ImpactBuy(Convert.ToInt32(ViewState["CategoryId"]), ProductId);
                                rpPImpactBuy.DataBind();
                                //-------------------------ImpactBuy------------------------------------------

                                //--------------------Gallery--------------------------------------------
                                string DefualImage = "";
                                try
                                {
                                    BindImage(ProductId, ref DefualImage);
                                }
                                catch { }

                                zoom_03f.Src = "~/Upload/Image/large/" + DefualImage;
                                zoom_03f.Alt = Function.GetNullString(Dt_Product.Rows[0]["Title"]);
                                zoom_03f.Attributes.Add("data-zoom-image", "../../Upload/Image/large/" + DefualImage);

                                HtmlMeta imgtag = new HtmlMeta();
                                imgtag.Name = "og:image";
                                imgtag.Content = Request.Url.GetLeftPart(UriPartial.Authority) + "/Upload/Image/Small/" + DefualImage;
                                Page.Header.Controls.Add(imgtag);

                                HtmlMeta twittertag = new HtmlMeta();
                                twittertag.Name = "twitter:image:src";
                                twittertag.Content = Request.Url.GetLeftPart(UriPartial.Authority) + "/Upload/Image/Small/" + DefualImage;
                                Page.Header.Controls.Add(twittertag);

                                //--------------------------RelatedProduct----------------------------
                                //ProductsListOfCategories.Mode = 2;
                                //if (Dt_Product.Rows[0]["TypeRelated"].ToString() == "2")
                                //{
                                //    DataTable dtr = Portal.RelatedProduct.SelectRelatedProduct(ProductId);
                                //    if (dtr.Rows.Count > 0)
                                //    {
                                //        ProductsListOfCategories.Search = dtr.Rows[0]["SearchData"].ToString();
                                //        ProductsListOfCategories.CountSearch = Function.GetIntegerValue(dtr.Rows[0]["SearchCn"].ToString());
                                //    }
                                //}
                                //else
                                //    ProductsListOfCategories.ProductId = ProductId;
                                //ProductsListOfCategories.DataBind();

                                //--------------------------------basket button-----------------------
                                if (Convert.ToBoolean(Dt_Product.Rows[0]["IsActiveBuy"]) == true)
                                {
                                    if (Dt_Product.Rows[0]["ProductCount"].ToString() != "")
                                    {
                                        if (Convert.ToInt32(Dt_Product.Rows[0]["ProductCount"].ToString()) > 0)
                                        {
                                            OnlineShop_btnAdd.Visible = true;
                                        }
                                        else
                                        {
                                            if (!Convert.ToBoolean(Dt_Product.Rows[0]["OrderIsActive"]))
                                            {
                                                OnlineShop_btnAdd.Text = Resources.Resource.NoProduct;
                                                OnlineShop_btnAdd.Enabled = false;
                                                dvOrder.Style.Add("display", "none");

                                                hfOrderType.Value = "1";
                                            }
                                            else
                                            {
                                                dvOrder.Style.Add("display", "block");

                                                lblPriceOrder.Text = string.Format(Resources.Resource.MinimomOrder, Dt_Product.Rows[0]["MinOrder"].ToString(), Dt_Product.Rows[0]["prepareTime"]);
                                                OnlineShop_btnAdd.Text = Resources.Resource.Order;
                                                hfOrderType.Value = "2";
                                                minValue = Dt_Product.Rows[0]["MinOrder"].ToString() == string.Empty ? 0 : Convert.ToInt32(Dt_Product.Rows[0]["MinOrder"]);
                                            }

                                            DivAlarm.Style.Add("display", "block");
                                            if (Session["UserId"] != null)
                                            {
                                                DataTable dtChk = ProductAvailableInfo.SelectAll(new object[] { "UserId", Session["UserId"], "IsSent", 0, "ProductId", ProductId });
                                                if (dtChk != null && dtChk.Rows.Count > 0)
                                                    ScriptManager.RegisterStartupScript(this, typeof(Page), "SetAlarmProduct", "SetAlarmProduct();", true);
                                            }
                                        }
                                    }
                                    else
                                        OnlineShop_btnAdd.Visible = true;
                                }
                                else
                                {
                                    PanelBuy.Visible = false;
                                    OnlineShop_btnAdd.Visible = false;
                                }
                                //-------------------------------------------------------------------
                                DataTable items = Portal.Category.GetParent(Convert.ToInt32(Dt_Product.Rows[0]["CategoryId"]));
                                DataTable dtSort = items.Clone();
                                string prevPId = "0";
                                Int32 CategoryId = 0;
                                for (int i = 0; i < items.Rows.Count; i++)
                                {
                                    DataRow dr = items.Select("IdParent = " + prevPId).FirstOrDefault();
                                    prevPId = dr["Id"].ToString();
                                    CategoryId = Int32.Parse(dr["Id"].ToString());
                                    dtSort.Rows.Add(dr.ItemArray);
                                }
                                rpSiteMap.DataSource = dtSort;
                                rpSiteMap.DataBind();
                                if (dtGenerate.Rows.Count == 0)
                                    dtGenerate = GeneratePages.SelectAllWithCategory(null, null, "CategoryId", CategoryId);
                                HyperLink hfp = (HyperLink)rpSiteMap.Controls[rpSiteMap.Controls.Count - 1].Controls[0].FindControl("hfProduct");
                                hfp.Text = Dt_Product.Rows[0]["Title"].ToString();
                                hfp.NavigateUrl = Page.GetRouteUrl("ProductDetail", new { Name = Encrypt.EncodeText(Dt_Product.Rows[0]["Title"].ToString()), ProductId = Dt_Product.Rows[0]["Id"].ToString() });

                                IEnumerable<string> Key = items.AsEnumerable().Select(r => string.Format("{0}", r.Field<string>("Title")));
                                Page.MetaKeywords = string.Join(",", Key) + Keyword;

                                OnlineShop_imbUp.Attributes.Add("onclick", string.Format("return upto('{0}','{1}');", txtCountPtoduct.ClientID, 1));
                                OnlineShop_imbDown.Attributes.Add("onclick", string.Format("return upto('{0}','{1}','{2}');", txtCountPtoduct.ClientID, 0, minValue));

                                DataTable dtSenfSetting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SenfSetting" });
                                DataRow[] drSetting = dtSenfSetting.Select("Value1=True");
                                if (drSetting[0]["Value"].ToString() == "1")
                                {
                                    divSetProducer.Visible = true;
                                    DataTable dtSPro = SenfProducerProduct.SelectAll(null, null, new object[] { "ProductId", ProductId, "Status", true, "CheckTime", true });
                                    rptSelller.DataSource = dtSPro;
                                    rptSelller.DataBind();





                                    if (Request.Cookies["ProvIdCookie"] != null && Request.Cookies["ProvIdCookie"].Value != null)
                                    {

                                        DataTable dtProducerbyCity = senfProducer.GetProducersByCategory(CategoryId, new object[] { "ProvienceId", Request.Cookies["ProvIdCookie"].Value, "SearchProperty", ViewState["Search"], "CheckTime", true, "CheckExistsProducer", true });
                                        if (dtProducerbyCity.Rows.Count > 0)
                                        {
                                            dtProducerbyCity.Columns.Add("ProductId", typeof(System.Int32));
                                            foreach (DataRow row in dtProducerbyCity.Rows)
                                            {

                                                row["ProductId"] = ProductId.ToString();
                                            }
                                            rptSelllerbyCity.DataSource = dtProducerbyCity;
                                            rptSelllerbyCity.DataBind();
                                            lblSellerByCityName.Text = "لیست فروشندگان " + dtProducerbyCity.Rows[0]["CategoryName"] + "در استان " + dtProducerbyCity.Rows[0]["ProvienceName"];
                                            divSenfProducersByCity.Visible = true;
                                        }
                                    }
                                    else
                                    {
                                        if (Request.Cookies["LocationCookie"] == null || Request.Cookies["LocationCookie"].Value == "")
                                            ScriptManager.RegisterStartupScript(this, GetType(), "Javascript", "javascript:getLocation(); ", true);
                                        else
                                        {
                                            ServicePointManager.Expect100Continue = true;
                                            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls |
                                                                           SecurityProtocolType.Tls11 |
                                                                           SecurityProtocolType.Tls12;

                                            string Ostan = "";
                                            string latitude = Request.Cookies["LocationCookie"].Value.Split('~')[0];
                                            string longitude = Request.Cookies["LocationCookie"].Value.Split('~')[1];
                                            using (var client = new WebClient() { Encoding = Encoding.UTF8 })
                                            {
                                                client.Headers.Clear();
                                                client.Headers.Add("Api-Key", "service.a4142174a6e84214965b6f7defb6f18c");
                                                var json = client.DownloadString("https://api.neshan.org/v5/reverse?lat=" + latitude + "&lng=" + longitude);
                                                var results = JsonConvert.DeserializeObject<WebServiceOutput>(json);
                                                string[] state = results.state.Split(' ');
                                                Ostan = state[1];

                                            }
                                            DataTable dtOstan = SenfProcedures.SelectAllParent(0, 1);
                                            var dValue = from row in dtOstan.AsEnumerable()
                                                         where row.Field<string>("Title") == Ostan
                                                         select row.Field<int>("Id");
                                            var result = dValue.ToArray();
                                            string d = result[0].ToString();

                                            DataTable dtProducerbyCity = senfProducer.GetProducersByCategory(CategoryId, new object[] { "ProvienceId", result[0].ToString(), "SearchProperty", ViewState["Search"], "CheckTime", true, "CheckExistsProducer", true });
                                            if (dtProducerbyCity.Rows.Count > 0)
                                            {
                                                rptSelllerbyCity.DataSource = dtProducerbyCity;
                                                rptSelllerbyCity.DataBind();
                                                divSenfProducersByCity.Visible = true;
                                                lblSellerByCityName.Text = "لیست فروشندگان " + dtProducerbyCity.Rows[0]["CategoryName"] + "در استان " + dtProducerbyCity.Rows[0]["ProvienceName"];
                                            }


                                        }
                                    }
                                    hlSetProducer.NavigateUrl = "~/SenfProducer.aspx?ProId=" + ProductId;
                                }
                                else
                                {
                                    divSenfProducers.Visible = false;
                                    divSetProducer.Visible = false;
                                }
                            }
                            catch (Exception ex) { }
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "NotAllowed", "NoAccessAlert('" + dtRet.Rows[0]["Msg"].ToString() + "'," + ProductId + ");", true);
                    }
                    ProductComapreLink.HRef = "../Compare/" + ProductId;

                    if (Dt_Product != null && Dt_Product.Rows.Count > 0)
                    {
                        if (Category.GetCompareStatus(Int32.Parse(Dt_Product.Rows[0]["CategoryId"].ToString())))
                            divShowCompare.Visible = true;
                        else
                            divShowCompare.Visible = false;
                        hlTelegram.NavigateUrl = "https://telegram.me/share/url?url=" + Request.Url.ToString() + "&text=" + Dt_Product.Rows[0]["Title"].ToString();
                    }

                    hlWhatsApp.NavigateUrl = "https://api.whatsapp.com/send?text=" + Request.Url.ToString();

                }
                if (ViewState["ShowopPage"] != null)
                {
                    DataTable dt = (DataTable)ViewState["ShowopPage"];

                    DataView dv = dt.DefaultView;
                    dv.Sort = "Number asc";
                    DataTable sortedDT = dv.ToTable();

                    //string MainAddess = sortedDT.Rows[0]["Value"].ToString();////////////////////////////////////////////
                    //int index0 = MainAddess.IndexOf("?");
                    //int Endindex = MainAddess.Length - index0;
                    //string SubAddress = MainAddess.Substring(index0, Endindex);
                    //int Pos2 = MainAddess.IndexOf("_");
                    // string FinalString = dd.Substring(Pos1, Pos2 - Pos1);


                    DataTable dtdynamicMap = new DataTable();
                    dtdynamicMap.Columns.Add("Title");
                    dtdynamicMap.Columns.Add("Value");
                    if (dtGenerate != null && dtGenerate.Rows.Count > 0)
                    {
                        dtGenerate.DefaultView.Sort = "ProductDetailId desc";

                        for (int i = 0; i < dtGenerate.Rows.Count; i++)
                        {
                            for (int j = 0; j < sortedDT.Rows.Count; j++)
                            {
                                if ((sortedDT.Rows[j]["DynamicValueId"] != null && sortedDT.Rows[j]["DynamicValueId"].ToString().Length > 0 && Int32.Parse(dtGenerate.Rows[i]["ProductDetailId"].ToString()) == Int32.Parse(sortedDT.Rows[j]["DynamicValueId"].ToString())) && bool.Parse(dtGenerate.Rows[i]["UsedForSiteMap"].ToString()) == true)
                                {


                                    string[] lst = sortedDT.Rows[j]["DynamicValue"].ToString().Trim().Split(',');
                                    string address = "";
                                    if (lst.Count() > 0)
                                    {
                                        int index = 0;
                                        for (int k = 0; k < lst.Count(); k++)
                                        {
                                            if (k == lst.Count() - 1)
                                            {
                                                if (k == 0 && dtdynamicMap.Rows.Count > 0)
                                                    address = "<a target='_blank'  href='" + Page.GetRouteUrl("ListProducts", new { ListProductId = Dt_Product.Rows[0]["CategoryId"].ToString(), DyanamicId = dtGenerate.Rows[i]["ProductDetailId"].ToString(), SearchDyanamicName = Regex.Replace(lst[k].Trim().ToString(), @"\s+", " "), cnDyanamic = "1" }) + "'>" + "»" + dtGenerate.Rows[i]["PageTitle"].ToString().Replace("cccc", Regex.Replace(lst[k].Trim(), @"\s+", " ")) + "</a>";
                                                else
                                                    address = "<a target='_blank'  href='" + Page.GetRouteUrl("ListProducts", new { ListProductId = Dt_Product.Rows[0]["CategoryId"].ToString(), DyanamicId = dtGenerate.Rows[i]["ProductDetailId"].ToString(), SearchDyanamicName = Regex.Replace(lst[k].Trim().ToString(), @"\s+", " "), cnDyanamic = "1" }) + "'>" + dtGenerate.Rows[i]["PageTitle"].ToString().Replace("cccc", Regex.Replace(lst[k].Trim(), @"\s+", " ")) + "</a>";
                                            }
                                            else if (k == 0 && dtdynamicMap.Rows.Count > 0)
                                                address = "<a target='_blank'  href='" + Page.GetRouteUrl("ListProducts", new { ListProductId = Dt_Product.Rows[0]["CategoryId"].ToString(), DyanamicId = dtGenerate.Rows[i]["ProductDetailId"].ToString(), SearchDyanamicName = Regex.Replace(lst[k].Trim().ToString(), @"\s+", " "), cnDyanamic = "1" }) + "'>" + dtGenerate.Rows[i]["PageTitle"].ToString().Replace("cccc", Regex.Replace(lst[k].Trim(), @"\s+", " ")) + "»" + "</a>";
                                            else
                                                address = "<a target='_blank'  href='" + Page.GetRouteUrl("ListProducts", new { ListProductId = Dt_Product.Rows[0]["CategoryId"].ToString(), DyanamicId = dtGenerate.Rows[i]["ProductDetailId"].ToString(), SearchDyanamicName = Regex.Replace(lst[k].Trim().ToString(), @"\s+", " "), cnDyanamic = "1" }) + "'>" + dtGenerate.Rows[i]["PageTitle"].ToString().Replace("cccc", Regex.Replace(lst[k].Trim(), @"\s+", " ")).Trim() + "»" + "</a>";
                                            dtdynamicMap.Rows.Add(dtGenerate.Rows[i]["PageTitle"].ToString().Replace("cccc", lst[k].Trim()), address);
                                        }
                                    }
                                    else
                                    {
                                        address = Page.GetRouteUrl("ListProducts", new { ListProductId = Dt_Product.Rows[0]["CategoryId"].ToString(), DyanamicId = dtGenerate.Rows[i]["ProductDetailId"].ToString(), SearchDyanamicName = Regex.Replace(dtGenerate.Rows[i]["PageTitle"].ToString().Trim().Replace("cccc", sortedDT.Rows[j]["DynamicValue"].ToString()), @"\s+", " "), cnDyanamic = "1" });
                                        dtdynamicMap.Rows.Add(dtGenerate.Rows[i]["PageTitle"].ToString().Replace("cccc", sortedDT.Rows[j]["DynamicValue"].ToString()), address);
                                    }
                                }


                            }
                        }
                    }
                    if (dtdynamicMap.Rows.Count > 0)
                    {
                        divdynamic.Visible = true;
                        rpDynamicValue.DataSource = dtdynamicMap;
                        rpDynamicValue.DataBind();
                    }
                    else
                    {
                        divdynamic.Visible = false;
                    }                    
                    rpShowTopPage.DataSource = sortedDT;
                    rpShowTopPage.DataBind();
                }
            }
        }
    }

    

    public class WebServiceOutput
    {
        public string status { get; set; }
        public string neighbourhood { get; set; }
        public string municipality_zone { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public bool in_traffic_zone { get; set; }
        public bool in_odd_even_zone { get; set; }
        public string route_name { get; set; }
        public string route_type { get; set; }
        public string place { get; set; }
        public string formatted_address { get; set; }
        public string village { get; set; }
        public string county { get; set; }

    }
    protected string ShowButton(string contactWays, int State)
    {
        string showBtn = "none";
        string[] strSplit = contactWays.Split('-');
        foreach (string str in strSplit)
            if (str == State.ToString())
                showBtn = "inline";

        return showBtn;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (ViewState["ProducerId"] != null)
            hfProducerId.Value = ViewState["ProducerId"].ToString();


    }

    #region BindKeyword
    public void BindKeyword(int Id)
    {
        DataTable dt = Portal.Keyword.SelectAllReletedKeyword((int)EnumHelper.EnumTableType.Product, Id);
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

    protected void btnSend_Click(object sender, EventArgs e)
    {
        //bool Show = true;
        //if (CommentType.Value.ToString() == "3")
        //    Show = false;

        //DataRow Dr_Save = Comment.InsertRow(txtContactModule.Text, Convert.ToInt32(Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"])), txtEmailModule.Text, txtNameModule.Text, Show, new object[] { "TypeTable",(Int16) EnumHelper.EnumTableType.Product, "Title", txtTitleModule.Text });

        //// DataRow Dr_Save = Portal.ProductComment.InsertRow(txtNameModule.Text,Convert.ToInt32(productId), txtEmailModule.Text, null, txtTitleModule.Text, txtContactModule.Text, new object[] { });
        //if (Dr_Save != null)
        //{
        //    if (Convert.ToBoolean(Dr_Save[0]))
        //    {
        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", Resources.Resource.RegistrationWasSuccessful), true);
        //        txtContactModule.Text = "";
        //        txtEmailModule.Text = "";
        //        txtNameModule.Text = "";
        //        txtTitleModule.Text = "";
        //        if (CommentType.Value.ToString() == "2")
        //        {
        //            BibdComment(Convert.ToInt32(Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"])));
        //        }
        //    }
        //}
    }

    public void BibdComment(int ProductId)
    {
        //DataTable Dt_Command = Comment.SelectAll(null, null, new object[] { "NewsId", Convert.ToInt32(ProductId), "IsShow", true });
        //repProductCommand.DataSource = Dt_Command;
        //repProductCommand.DataBind();
    }

    protected void rpParent_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataTable dt = Portal.ProductDetail.SelectProductDetailResultClient(Convert.ToInt32(ViewState["CategoryId"]), Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]));

            if (dt.Rows.Count > 0)
            {
                //// DataRow[] dr = dt.Select(" TextValue <> ''");
                // if (dr.Count() > 0)
                // {
                HtmlGenericControl lblParent = (HtmlGenericControl)e.Item.FindControl("lblParent");
                lblParent.Visible = true;

                Repeater rp = (Repeater)e.Item.FindControl("rpPChield");

                rp.DataSource = dt;
                rp.DataBind();
                // }
            }
        }
    }

    protected void rpPChield_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            string value = "";
            string dynamicVal = "";
            string ProductDetailId = "";
            switch (Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Type")))
            {
                case 1:
                    Label txtValue = (Label)e.Item.FindControl("lblValue");
                    //if (!string.IsNullOrEmpty(txtValue.Text))
                    txtValue.Visible = true;
                    value = txtValue.Text;
                    break;

                case 2:
                    System.Web.UI.WebControls.Image img = (System.Web.UI.WebControls.Image)e.Item.FindControl("imgValue");
                    img.Visible = true;
                    if (DataBinder.Eval(e.Item.DataItem, "ChbValue").ToString() == "True")
                        value = Resources.Resource.HasProduct;
                    else
                        value = Resources.Resource.doesNotHaveProduct;
                    break;
                case 3:
                case 5:
                    Label rep = (Label)e.Item.FindControl("lblValueDetail");
                    DataTable dt = Portal.ProductDetail.DetailValuesClient_SelectAll(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]), Convert.ToInt32(hfProducerId.Value));
                    if (dt.Rows.Count > 0)
                    {
                        IEnumerable<string> Key = dt.AsEnumerable().Select(r => (r.Field<string>("Link") != null ? "<a target='_blank'  href=" + string.Format("'{0}'", (r.Field<string>("Link")).ToLower().StartsWith("http") ? r.Field<string>("Link").ToString() : ("http://" + r.Field<string>("Link")).ToString()) + ">" + string.Format("{0}", r.Field<string>("ValueName")) + "</a>" : string.Format("{0}", r.Field<string>("ValueName"))));
                        IEnumerable<string> Key2 = dt.AsEnumerable().Select(r => (string.Format("{0}", r.Field<string>("ValueName"))));
                        List<string> Key3 = dt.AsEnumerable().Select(r => (string.Format("{0}", r.Field<Int32>("ProductDetailId_Fk")))).ToList();

                        value = string.Join(" ، ", Key);
                        rep.Text = value;
                        dynamicVal = string.Join(",", Key2);
                        ProductDetailId = Key3[0];
                    }
                    break;

            }

            if (value == "" && Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "ShowTopPage")))
            {
                HtmlGenericControl dvMain = (HtmlGenericControl)e.Item.FindControl("dvMain");
                dvMain.Visible = false;
            }
            if (Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "ShowTopPage")))
            {
                if (ViewState["ShowopPage"] == null)
                {
                    DataTable dtshowtoppage = new DataTable();
                    dtshowtoppage.Columns.Add("Title");
                    dtshowtoppage.Columns.Add("Value");
                    dtshowtoppage.Columns.Add("Number");
                    dtshowtoppage.Columns.Add("DynamicValue");
                    dtshowtoppage.Columns.Add("DynamicValueId");
                    dtshowtoppage.Rows.Add(DataBinder.Eval(e.Item.DataItem, "Title").ToString(), value, DataBinder.Eval(e.Item.DataItem, "Number").ToString(), dynamicVal, ProductDetailId);
                    ViewState["ShowopPage"] = dtshowtoppage;
                }
                else
                {
                    ((DataTable)ViewState["ShowopPage"]).Rows.Add(DataBinder.Eval(e.Item.DataItem, "Title").ToString(), value, DataBinder.Eval(e.Item.DataItem, "Number").ToString(), dynamicVal, ProductDetailId);
                }
            }
        }
    }

    protected void OnlineShop_btnAdd_Click(object sender, EventArgs e)
    {
        string selectedValue = null;
        bool showMsg = false;
        foreach (RepeaterItem item in rpPImpactBuy.Items)
        {
            if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
            {
                var dropDownList = (DropDownList)item.FindControl("drp");
                foreach (ListItem value in dropDownList.Items)
                {
                    if (value.Selected)
                        selectedValue = selectedValue + "<i><Id>" + value.Value + "</Id></i>";
                }
                var radioButtonList = (RadioButtonList)item.FindControl("rpValue");
                foreach (ListItem value in radioButtonList.Items)
                {
                    if (value.Selected)
                        selectedValue = selectedValue + "<i><Id>" + value.Value + "</Id></i>";
                }
            }
        }
        if (Session["UserId"] != null)
        {
            DataRow Dr_Save = TempOrder.InsertRow(Convert.ToInt32(Session["UserId"]), Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]), Convert.ToInt32(txtCountPtoduct.Text), selectedValue == null ? null : "<r>" + selectedValue + "</r>", Convert.ToInt16(hfOrderType.Value), Convert.ToInt32(hfProducerId.Value));

            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                {
                    ((Label)Page.Master.FindControl("lblCountAll")).Text = (Convert.ToInt32(((Label)Page.Master.FindControl("lblCountAll")).Text) + Convert.ToInt32(txtCountPtoduct.Text)).ToString();
                    showMsg = Dr_Save[1].ToString() == string.Empty ? false : true;
                    Session["ErorrMsg"] = Dr_Save[1].ToString();
                }
                else
                {
                    PlcError.Visible = true;
                    lblError.Text = Dr_Save[1].ToString();
                }
            }
            else
            {
                PlcError.Visible = true;
                lblError.Text = Dr_Save[1].ToString();
            }
        }
        else
        {
            SateManagment stateManagement = new SateManagment();
            if (selectedValue != null)
                selectedValue = "<r>" + selectedValue + "</r>";
            string Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");

            int minOrder = 0;
            if (hfOrderType.Value == "2")
            {
                minOrder = Product.GetMinOrder(Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]));
            }

            if (Xml != null && Xml != string.Empty && Xml.Replace("\r\n", "").Replace(" ", "").Contains("<IdP>" +
                HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"] + "</IdP><ProId>" + hfProducerId.Value + "</ProId>" + selectedValue) &&
                Xml.Replace("\r\n", "").Replace(" ", "").Contains("<oTy>" + hfOrderType.Value + "</oTy>"))
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(Xml);
                XmlNodeList lstNodes = xmlDoc.GetElementsByTagName("Info");
                foreach (XmlNode nd in lstNodes)
                {
                    if (nd.InnerXml.Contains("<IdP>" + HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"] + "</IdP><ProId>" + hfProducerId.Value + "</ProId>" + selectedValue) &&
                        nd.InnerXml.Contains("<oTy>" + hfOrderType.Value + "</oTy>"))
                    {
                        string[] splited = nd.InnerXml.Split(new string[] { "<Cn>" }, StringSplitOptions.None);
                        string[] splited2 = splited[1].Split(new string[] { "</Cn>" }, StringSplitOptions.None);
                        int xmlCnt = Convert.ToInt32(splited2[0]) + Convert.ToInt32(txtCountPtoduct.Text);
                        if (hfOrderType.Value == "1")
                        {
                            int count = Product.GetCountProduct(Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]), Convert.ToInt32(hfProducerId.Value));
                            if (xmlCnt > count)
                            {
                                xmlCnt = count;
                                showMsg = true;
                                Session["ErorrMsg"] = "تعداد بیشتر از موجودی است";
                            }
                        }
                        else
                        {
                            if (xmlCnt < minOrder)
                            {
                                xmlCnt = minOrder;
                                showMsg = true;
                                Session["ErorrMsg"] = "تعداد کمتر از حداقل تعداد تعریف شده برای سفارش است، سیستم بصورت اتوماتیک حداقل مقدار را اعمال کرد";
                            }
                        }

                        nd.InnerXml = splited[0] + "<Cn>" + xmlCnt.ToString() + "</Cn>" + splited2[1];
                    }
                }

                stateManagement.SetMultipleUsingSingleKeyCookies("Basket", xmlDoc.InnerXml);
            }
            else
            {
                int cnt = Convert.ToInt32(txtCountPtoduct.Text);
                if (cnt < minOrder)
                {
                    cnt = minOrder;
                    showMsg = true;
                    Session["ErorrMsg"] = "تعداد کمتر از حداقل تعداد تعریف شده برای سفارش است، سیستم بصورت اتوماتیک حداقل مقدار را اعمال کرد";
                }
                stateManagement.SetMultipleUsingSingleKeyCookies("Basket", Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]),
                    cnt.ToString(), hfOrderType.Value, Convert.ToInt32(hfProducerId.Value), selectedValue);
                ((Label)Page.Master.FindControl("lblCountAll")).Text = (Convert.ToInt32(((Label)Page.Master.FindControl("lblCountAll")).Text) + Convert.ToInt32(txtCountPtoduct.Text)).ToString();
            }
        }
        Response.Redirect("~/ProductOrder.aspx" + (showMsg ? "?sh=1" : ""));
    }
    protected void linkfileName_Click(object sender, EventArgs e)
    {
        try
        {
            Button btn = (Button)sender;
            string strURL = btn.CommandArgument;
            string _exeption = Path.GetExtension(strURL);
            //string fileName = btn.CommandName+ _exeption;
            string fileName = "FileExcel" + _exeption;
            WebClient req = new WebClient();
            HttpResponse response = HttpContext.Current.Response;
            response.Clear();
            response.ClearContent();
            response.ClearHeaders();
            response.Buffer = true;
            if (_exeption == ".xls")
                Response.ContentType = "application/vnd.ms-excel";
            else if (_exeption == ".xlsx")
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            response.AddHeader("Content-Disposition", "attachment;filename=" + fileName);
            byte[] data = req.DownloadData(Server.MapPath(@"~\Upload\FileUpload\" + strURL));
            response.BinaryWrite(data);
            response.End();
        }
        catch (Exception ex)
        {
        }

    }
    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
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
        while (Money.Length > 3)
        {
            Value = Money.Substring(Money.Length - 3, 3) + Value;
            Value = ',' + Value;

            Money = Money.Substring(0, Money.Length - 3);
        }
        if (Money.Length != 0)
            Value = Money + Value;
        return Value;

    }
    #endregion splitMoney
    protected void rpPImpactBuy_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            string type = DataBinder.Eval(e.Item.DataItem, "Type").ToString();
            RadioButtonList rd = (RadioButtonList)e.Item.FindControl("rpValue");
            DropDownList drp = (DropDownList)e.Item.FindControl("drp");

            DataTable dt = Portal.ProductDetail.DetailValuesClient_SelectAll(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]), Convert.ToInt32(hfProducerId.Value));
            string item = string.Empty;
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (type == "3")
                    {
                        if (dt.Rows[i]["Image"] != string.Empty)
                            item = string.Format("<img alt='{0}' class='img-radio' src='{1}'/>", dt.Rows[i]["ValueName"].ToString(), "../../Upload/Image/Small/" + dt.Rows[i]["Image"]);
                        else
                            item = dt.Rows[i]["ValueName"].ToString();
                        rd.Items.Add(new ListItem(item, dt.Rows[i]["Id"].ToString()));
                    }
                    else if (type == "5")
                        drp.Items.Add(new ListItem(dt.Rows[i]["ValueName"].ToString(), dt.Rows[i]["Id"].ToString()));
                }

                DataRow[] dr = dt.Select(" price is null ");
                if (dr.Count() > 0)
                {
                    ViewState["ImageDetailSelect"] = ViewState["ImageDetailSelect"] + "<it><DId>" + dr[0]["Id"].ToString() + "</DId></it>";

                    if (type == "3")
                        rd.SelectedValue = dr[0]["Id"].ToString();
                    else if (type == "5")
                        drp.SelectedValue = dr[0]["Id"].ToString();
                    if (ViewState["Idvalue"] == null)
                        ViewState["Idvalue"] = "<i><Id>" + dr[0]["Id"].ToString() + "</Id></i>";
                    else
                        ViewState["Idvalue"] = ViewState["Idvalue"] + "<i><Id>" + dr[0]["Id"].ToString() + "</Id></i>";
                }
                else
                {
                    ViewState["ImageDetailSelect"] = ViewState["ImageDetailSelect"] + "<it><DId>" + dt.Rows[0]["Id"].ToString() + "</DId></it>";

                    if (type == "3")
                        rd.SelectedValue = dt.Rows[0]["Id"].ToString();
                    else if (type == "5")
                        drp.SelectedValue = dt.Rows[0]["Id"].ToString();

                    if (ViewState["Idvalue"] == null)
                        ViewState["Idvalue"] = "<i><Id>" + dt.Rows[0]["Id"].ToString() + "</Id></i>";
                    else
                        ViewState["Idvalue"] = ViewState["Idvalue"] + "<i><Id>" + dt.Rows[0]["Id"].ToString() + "</Id></i>";
                }
            }
            if (dt.Rows.Count == 0 && type == "5")
                drp.Items.Add(new ListItem("---", "-1"));
        }


        if (e.Item.ItemType == ListItemType.Footer)
        {
            DataTable dt = Product.ProductCheck(ViewState["Idvalue"] != null ? "<r>" + ViewState["Idvalue"].ToString() + "</r>" : null, 1,
                Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]), null);
            lblprice.Text = SplitMoney(dt.Rows[0]["Price"].ToString());

            if (dt.Rows[0]["PriceOff"].ToString() != "" && dt.Rows[0]["Price"].ToString() != "0")
            {
                if (dt.Rows[0]["PriceOff"].ToString() != "0")
                {
                    lblprice.Style.Add("text-decoration", "line-through");
                    lblprice.Style.Add("color", "#f31d1d");
                    if (Convert.ToInt64(dt.Rows[0]["Price"].ToString()) > Convert.ToInt64(dt.Rows[0]["PriceOff"].ToString()))
                        lblOff.Text = SplitMoney((Convert.ToInt64(dt.Rows[0]["Price"].ToString()) - Convert.ToInt64(dt.Rows[0]["PriceOff"].ToString())).ToString());
                    else
                        lblOff.Text = "0";
                    divoff.Style.Add("display", "block");
                }
            }
            else
                PlcPrice.Visible = false;

            if (!Convert.ToBoolean(dt.Rows[0]["CheckCount"]))
            {
                if (!Convert.ToBoolean(dt.Rows[0]["OrderIsActive"]))
                {
                    OnlineShop_btnAdd.Enabled = false;
                    OnlineShop_btnAdd.Text = Resources.Resource.NoProduct;
                    dvOrder.Style.Add("display", "none");
                    hfOrderType.Value = "1";
                }
                else
                {
                    dvOrder.Style.Add("display", "block");
                    lblPriceOrder.Text = string.Format(Resources.Resource.MinimomOrder, dt.Rows[0]["MinOrder"].ToString(), dt.Rows[0]["prepareTime"]);

                    OnlineShop_btnAdd.Text = Resources.Resource.Order;
                    hfOrderType.Value = "2";
                }
                //OnlineShop_btnAdd.Enabled = false;
                //OnlineShop_btnAdd.Text = "کالا موجود نیست";
            }
            else
                dvOrder.Style.Add("display", "none");
        }
    }
    protected void rpValue_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ViewState["ProducerId"].ToString() != string.Empty)
            hfProducerId.Value = ViewState["ProducerId"].ToString();
        int ProductId = Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]);
        ViewState["ImageDetailSelect"] = null;
        //string AttributeSelect = "";
        foreach (RepeaterItem item in rpPImpactBuy.Items)
        {
            RadioButtonList rpValue = (RadioButtonList)item.FindControl("rpValue");
            if (rpValue.SelectedValue != string.Empty)
            {
                //AttributeSelect += rpValue.SelectedValue + "~";
                ViewState["ImageDetailSelect"] = ViewState["ImageDetailSelect"] + "<it><DId>" + rpValue.SelectedValue + "</DId></it>";
            }
            DropDownList drp = (DropDownList)item.FindControl("drp");
            if (drp.SelectedValue != string.Empty)
            {
                ViewState["ImageDetailSelect"] = ViewState["ImageDetailSelect"] + "<it><DId>" + drp.SelectedValue + "</DId></it>";
            }
        }
        string DefualImage = "";

        BindImage(ProductId, ref DefualImage);
    }

    protected void drp_SelectedIndexChanged(object sender, EventArgs e)
    {
        int ProductId = Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]);
        ViewState["ImageDetailSelect"] = null;
        foreach (RepeaterItem item in rpPImpactBuy.Items)
        {
            RadioButtonList rpValue = (RadioButtonList)item.FindControl("rpValue");
            if (rpValue.SelectedValue != string.Empty)
                ViewState["ImageDetailSelect"] = ViewState["ImageDetailSelect"] + "<it><DId>" + rpValue.SelectedValue + "</DId></it>";
            DropDownList drp = (DropDownList)item.FindControl("drp");
            if (drp.SelectedValue != string.Empty)
                ViewState["ImageDetailSelect"] = ViewState["ImageDetailSelect"] + "<it><DId>" + drp.SelectedValue + "</DId></it>";
        }

        string DefualImage = "";
        BindImage(ProductId, ref DefualImage);
    }

    public void BindImage(int ProductId, ref string DefualImage)
    {
        DataTable dtTabImage = ProductDetail.SelectImageProductDetailResult(ProductId, Function.GetNullString(ViewState["ImageDetailSelect"]), 13);

        //select from image

        repGallery.DataSource = dtTabImage;
        repGallery.DataBind();

        if (dtTabImage.Rows.Count > 0)
        {
            //    if (dtTabImage.Rows[0]["ImageId"].ToString()!="")
            //    {
            //        repGallery.DataSource = dtTabImage;
            //        repGallery.DataBind();
            //        DataRow[] dr = dtTabImage.Select("Id="+ dtTabImage.Rows[0]["ImageId"]+" or IsShow=true");
            //        DefualImage = dr[0]["Image"].ToString();
            //    }
            //    else
            //    {  if (dtTabImage.Select("IsShow=true").Length > 0)
            //            repGallery.DataSource = dtTabImage.Select("IsShow=true").CopyToDataTable();
            //        else
            //            repGallery.DataSource = dtTabImage;
            //        repGallery.DataBind();

            DataRow[] dr = dtTabImage.Select("IsShow=true");
            if (dr.Count() > 0)
                DefualImage = dr[0]["Image"].ToString();
            else
                DefualImage = dtTabImage.Rows[0]["Image"].ToString();
            //    }

            zoom_03f.Src = "~/Upload/Image/large/" + DefualImage;
            zoom_03f.Alt = Function.GetNullString(dtTabImage.Rows[0]["Title"]);
            zoom_03f.Attributes.Add("data-zoom-image", "../../Upload/Image/large/" + DefualImage);
            string myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" >\n";
            myScript += "  $(window).load(function () { rb0101(); });";
            myScript += "\n\n </script>";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "myKey", myScript, false);
        }
    }




    //protected void btnGetAlarmProduct_Click(object sender, EventArgs e)
    //{
    //    btnGetAlarmProduct.Attributes.Add("class", "AlarmProduct");
    //    btnGetAlarmProduct.Enabled = false;
    //    Product.InsertProductAvailableInfo(Convert.ToInt32(RouteData.Values["ProductId"]) , Convert.ToInt32(Session["UserId"]));
    //}
}
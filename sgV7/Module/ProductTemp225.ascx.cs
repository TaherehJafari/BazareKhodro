using Portal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq; 
 

public partial class Module_ProductTemp225 : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack || IsReload)
        {
            BindData();
           
            if (Mode == 2|| Mode == 4 || Mode == 5 || Mode == 6)
            {
                string myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" >\n";
                myScript += "  $(document).ready(function () { $('.owl-carousel').owlCarousel({items: " + columcount + ",itemsDesktop: [1199,  " + columcount + "],itemsDesktopSmall: [980, 1],itemsTablet: [600, 1],itemsMobile: [550, 1],pagination: false,autoPlay: true,});});";
                myScript += "\n\n </script>";
                ////string myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" >\n";
                ////myScript += "  $(document).ready(function () { $('#MultiSlide" + ((BoxId != null) ? BoxId.ToString() : (Type == null ? "" : Type.ToString())) + "').owlCarousel({lazyLoad:true,items: " + columcount + ",itemsDesktop: [1199,  " + columcount + "],itemsDesktopSmall: [980, 1],itemsTablet: [600, 1],itemsMobile: [550, 1],pagination: false,autoPlay: true ,navigation: true,}); $(\".owl-prev\").html('<i class=\"fa fa-chevron-left\"></i>');$(\".owl-next\").html('<i class=\"fa fa-chevron-right\"></i>') }); ";
                ////myScript += "\n\n </script>";
                //myScript += "<script src='../Themes/slider/owl-carousel/owl.carousel.min.js' type='text/javascript'></script>";

             
                Page.ClientScript.RegisterStartupScript(this.GetType(), "myKey" + ((BoxId != null) ? BoxId.ToString() : Type.ToString()), myScript, false);
            }

        }
    }
    public void BindData()
    {
        try
        {
            int? UserID = null;

            if (Session["UserId"] != null && Function.GetNullString(Session["UserId"]) != string.Empty)
                UserID = Function.GetNotNullIntegerValue(Session["UserId"]);
            DataTable dt = null;
            ViewState["Start"] = Start;
            ViewState["End"] = count;
            if (BoxId == null)
            {
                if (_CheckForRelated)
                {
                    dt = RelatedProductByCategory.ListByCategory(Convert.ToInt32(CategoryId), ProductId, new object[] { "UserID", UserID, "From", Start, "SortType", Type,
                        "Sort", Sort, "showALL", IsShow, "SearchProperty", Search, "Count", CountSearch, "ProducerId", ProducerId, "Status", 1, "End", count});
                }
                else
                    dt = Portal.Product.SelectListSortType(UserID, CategoryId, Start, Type, Sort, IsShow, Search, CountSearch, ProducerId, 1, count, null, ProductId, ProductDetailIddy, DetailValueIddy);
            }
            else
            {
                Int16 PublicIdBox = 0;
                dt = BoxSettings.SelectAllTableClient(BoxId, Start, ref PublicIdBox);
            }

            if (dt.Rows.Count > 0)
            {
                count = dt.Rows.Count;
                repListProduct.DataSource = dt;
                repListProduct.DataBind();
            }
            else
            {
                Plc_Product_All.Visible = false;
                PlaceHolder plc = (PlaceHolder)Parent.FindControl("Plc_Product");
                if (plc != null)
                    plc.Visible = false;
            }
            IsReload = false;
        }
        catch (Exception ex)
        {
        }
    }
    public bool IsReload { get; set; }
    public bool GetAllDetail { get; set; }
    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#\ ]", RegexOptions.IgnoreCase); return r.Replace(html, "-");
    }
    public int? CategoryId { get; set; }
    public int? count { get; set; }
    public int? BoxId { get; set; }
    public int? ProductId { get; set; }
    public int? ProducerId { get; set; }
    [DefaultValue(0)]
    public int Start { get; set; }
    private Int16 mode = 1;//حالت  اول کل محصولات بدون اسلاید حالت دوم به صورت اسلایدی
    public Int16 Mode
    {
        get
        {
            return mode;
        }
        set
        {
            mode = value;
        }
    }
    private Int16? type = 4;
    public Int16? Type
    {
        get
        {
            return type;
        }
        set
        {
            type = value;
        }
    }
    private Int16 sort = 2;
    public Int16 Sort
    {
        get
        {
            return sort;
        }
        set
        {
            sort = value;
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
    private bool _CheckForRelated = false;
    public bool CheckForRelated
    {
        get
        {
            return _CheckForRelated;
        }
        set
        {
            _CheckForRelated = value;
        }
    }
    private bool isShow = false;
    public bool IsShow
    {
        get
        {
            return isShow;
        }
        set
        {
            isShow = value;
        }
    }
    private bool showcompare = false;
    public bool ShowCompare
    {
        get
        {
            return showcompare;
        }
        set
        {
            showcompare = value;
        }
    }
    public string Search { get; set; }
    public string productCssclass { get; set; }
    public int? CountSearch { get; set; }
    public int? ProductDetailIddy { get; set; }
    public int? DetailValueIddy { get; set; }
    protected void repListProduct_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            string ID = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString();
            //string CreateBy = ((System.Data.DataRowView)(e.Item.DataItem)).Row["CreatBy"].ToString();//////
            string CreateBy = "";
            //ImageButton btnAddProduct = (ImageButton)e.Item.FindControl("btnAddProduct");
            HtmlInputButton OnlineShop_btnAdd = (HtmlInputButton)e.Item.FindControl("OnlineShop_btnAdd");
            HtmlControl divShopCnt = e.Item.FindControl("divShopCnt") as HtmlControl;
            HiddenField hfIsActiveBuy = (HiddenField)e.Item.FindControl("hfIsActiveBuy");
            HiddenField hfProductCount = (HiddenField)e.Item.FindControl("hfProductCount");
            HiddenField hfOrderIsActive = (HiddenField)e.Item.FindControl("hfOrderIsActive");
            if (Convert.ToBoolean(hfIsActiveBuy.Value) == true)
            {
                HtmlInputImage OnlineShop_imbUp = (HtmlInputImage)e.Item.FindControl("OnlineShop_imbUp");
                HtmlInputImage OnlineShop_imbDown = (HtmlInputImage)e.Item.FindControl("OnlineShop_imbDown");
                TextBox lblCountPtoduct = (TextBox)e.Item.FindControl("txtCountPtoduct");
                if (hfProductCount.Value.ToString() != "")
                {
                    if (Convert.ToInt32(hfProductCount.Value.ToString()) > 0)
                    {
                        OnlineShop_btnAdd.Attributes.Add("onclick", string.Format("return addto('{0}','{1}','{2}','{3}','{4}');", lblCountPtoduct.ClientID, ID, CreateBy, divShopCnt.ClientID, OnlineShop_btnAdd.ClientID));
                        OnlineShop_imbUp.Attributes.Add("onclick", string.Format("return upto('{0}','{1}','{2}','{3}','{4}');", lblCountPtoduct.ClientID, 1, string.Empty, ID, CreateBy));
                        OnlineShop_imbDown.Attributes.Add("onclick", string.Format("return upto('{0}','{1}','{2}','{3}','{4}');", lblCountPtoduct.ClientID, 0, 0, ID, CreateBy));
                    }
                    else
                    {
                        //btnAddProduct.Visible = false;
                        OnlineShop_btnAdd.Visible = false;
                    }
                }
                else
                {
                    OnlineShop_btnAdd.Attributes.Add("onclick", string.Format("return addto('{0}','{1}','{2}','{3}','{4}');", lblCountPtoduct.ClientID, ID, CreateBy, divShopCnt.ClientID, OnlineShop_btnAdd.ClientID));
                    OnlineShop_imbUp.Attributes.Add("onclick", string.Format("return upto('{0}','{1}','{2}','{3}','{4}');", lblCountPtoduct.ClientID, 1, string.Empty, ID, CreateBy));
                    OnlineShop_imbDown.Attributes.Add("onclick", string.Format("return upto('{0}','{1}','{2}','{3}','{4}');", lblCountPtoduct.ClientID, 0, 0, ID, CreateBy));
                }
            }
            else
            {
               // btnAddProduct.Visible = false;
                OnlineShop_btnAdd.Visible = false;
            }

            HyperLink hfImg = (HyperLink)e.Item.FindControl("hfImg");
            string Title = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString();
            hfImg.Attributes.Add("CssClass", productCssclass);
            string NavigateUrl = Page.GetRouteUrl("ProductDetail", new { Name = Encrypt.EncodeText(Title.Replace("\t", "").Replace("\n","")), ProductId = ID });
            hfImg.NavigateUrl = NavigateUrl;

            #region HoverImages
            string HoverImages = ((System.Data.DataRowView)(e.Item.DataItem)).Row["HoverImages"].ToString();
            if (HoverImages != string.Empty)
            {
                XDocument xmlAPDP = new XDocument(XDocument.Parse(HoverImages));
                System.Web.UI.WebControls.Image imgProduct = (System.Web.UI.WebControls.Image)e.Item.FindControl("imgProduct");
                var queryImage = (from i in xmlAPDP.Root.Elements("it")
                                  select new { image = i.Element("img").Value, IsShow = i.Element("IsShow").Value });
                bool hover = false;
                string mouseover = null, mouseout = null;
                foreach (var item in queryImage)
                {
                    if (item.IsShow.ToString() == "1")
                    {
                        imgProduct.ImageUrl = "~/Upload/Image/Small/" + item.image;
                        mouseout = item.image;
                    }
                    if (item.IsShow.ToString() == "0")
                    {
                        mouseover = item.image;
                        hover = true;
                    }
                }

                if (hover == true)
                {
                    imgProduct.Attributes.Add("onmouseover", "changeImageOver('" + mouseover + "',this)");
                    imgProduct.Attributes.Add("onmouseout", "changeImageOver('" + mouseout + "',this)");
                }
            }
            #endregion

            #region DetailValuesImage
            string DetailValuesImage = ((System.Data.DataRowView)(e.Item.DataItem)).Row["DetailValuesImage"].ToString();
            if (DetailValuesImage != string.Empty)
            {
                Repeater rpPImpactBuy = (Repeater)e.Item.FindControl("rpPImpactBuy");
                Repeater rpPNotImpactBuy = (Repeater)e.Item.FindControl("rpPNotImpactBuy");
                XDocument xmlAPDP = new XDocument(XDocument.Parse(DetailValuesImage));

                var table = new DataTable();
                table.Columns.Add("Id", typeof(string));
                table.Columns.Add("Title", typeof(string));
                table.Columns.Add("value", typeof(object));

                DataTable queryImage = (from i in xmlAPDP.Root.Elements("item")
                                        select new
                                        {
                                            Id = i.Element("Id").Value,
                                            Title = i.Element("Title").Value,
                                            value = i.Elements("value").Elements("r").Elements("i")
                                                    //.Where(r => (string)r.Element("ImpactBuy").Value == "1")
                                                    .Select(r => new
                                                    {
                                                        txt = (string)r.Element("txt").Value,
                                                        img = (string)r.Element("img").Value,
                                                        typ = (string)r.Element("typ").Value,
                                                        ImpactBuy = (string)r.Element("ImpactBuy").Value
                                                    })
                                        })
                                        .Aggregate(table, (dt, r) =>
                                        {
                                            dt.Rows.Add(r.Id, r.Title, r.value); return dt;
                                        });
                rpPImpactBuy.DataSource = queryImage;
                rpPImpactBuy.DataBind();

                //DataTable queryImage1 = (from i in xmlAPDP.Root.Elements("item")
                //                        select new
                //                        {
                //                            Id = i.Element("Id").Value,
                //                            Title = i.Element("Title").Value,
                //                            value = i.Elements("value").Elements("r").Elements("i")
                //                                    .Where(r => (string)r.Element("ImpactBuy").Value == "0")
                //                                    .Select(r => new
                //                                    {
                //                                        txt = (string)r.Element("txt").Value,
                //                                        img = (string)r.Element("img").Value,
                //                                        typ = (string)r.Element("typ").Value,
                //                                        ImpactBuy = (string)r.Element("ImpactBuy").Value
                //                                    })
                //                        })
                //                        .Aggregate(table, (dt, r) =>
                //                        {
                //                            dt.Rows.Add(r.Id, r.Title, r.value); return dt;
                //                        });

                rpPNotImpactBuy.DataSource = queryImage;
                rpPNotImpactBuy.DataBind();
            }
            #endregion DetailValuesImage

            HtmlGenericControl divCompare = e.Item.FindControl("divCompare") as HtmlGenericControl;
            //ShowCompare  برای اینکه مشخص کنیم چه جاهایی در صورت فعال بودن قابلیت مقایسه(در جدول دسته بندی محصولات مشخص می شود) چک باکس مقایسه نمایش داده شود
            if (((CategoryId != null) && (Category.GetCompareStatus(CategoryId.GetValueOrDefault()))) && ShowCompare)
                divCompare.Visible = true;
            else
                divCompare.Visible = false;

            if(OnlineShop_btnAdd.Visible)
            {
                DataTable dtOrder = new DataTable();
                if (Session["UserId"] != null)
                {
                    dtOrder = TempOrder.SelectRow(Convert.ToInt32(Session["UserId"].ToString()), new object[] { "ProductId", ID });
                }
                else
                {
                    SateManagment stateManagement = new SateManagment();
                    string Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");
                    if (Xml != null)
                    {
                        dtOrder = TempOrder.SelectRowCooki(Xml, new object[] { "ProductId", ID });
                    }
                }
                if (dtOrder.Rows.Count > 0)
                {
                    //OnlineShop_btnAdd.Visible = false;
                    OnlineShop_btnAdd.Style.Add("display", "none");
                    //HtmlControl divShopCnt = e.Item.FindControl("divShopCnt") as HtmlControl;
                    divShopCnt.Style.Remove("display");
                    divShopCnt.Style.Add("display", "block ruby");
                    TextBox txtCountPtoduct = e.Item.FindControl("txtCountPtoduct") as TextBox;
                    txtCountPtoduct.Text = dtOrder.Rows[0]["Count"].ToString();
                }
            }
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
            RadioButtonList rd = (RadioButtonList)e.Item.FindControl("rpValue");
            Label lblTitle = (Label)e.Item.FindControl("lblTitle");

            IEnumerable<object> valueList = ((IEnumerable<object>)(((System.Data.DataRowView)(e.Item.DataItem)).Row["value"]));
            string item = string.Empty;
            try
            {
                foreach (object itm in valueList)
                {
                    string txt = itm.GetType().GetProperty("txt").GetValue(itm, null).ToString();
                    string img = itm.GetType().GetProperty("img").GetValue(itm, null).ToString();
                    string type = itm.GetType().GetProperty("typ").GetValue(itm, null).ToString();
                    string ImpactBuy = itm.GetType().GetProperty("ImpactBuy").GetValue(itm, null).ToString();
                    if (txt != string.Empty && ImpactBuy == "1")
                    {
                        //ImageButton btnAddProduct = (ImageButton)e.Item.NamingContainer.NamingContainer.FindControl("btnAddProduct");
                        HtmlInputButton OnlineShop_btnAdd = (HtmlInputButton)e.Item.NamingContainer.NamingContainer.FindControl("OnlineShop_btnAdd");
                       // btnAddProduct.Visible = true;
                        OnlineShop_btnAdd.Visible = false;
                        switch (type)
                        {
                            case "1":
                                item = txt;
                                break;
                            case "2":
                                item = string.Format("<img alt='{0}' class='img-radio' src='{1}'/>", txt, txt == "1" ? "../../Themes/Admin/Image/checked.png" : "../../Themes/Admin/Image/uncheck.png");
                                break;
                            case "3":
                            case "5":
                                if (img != null && img != string.Empty)
                                    if (ProductDetailIddy != null && ProductDetailIddy.ToString().Length > 0)
                                        item = string.Format("<img alt='{0}' class='img-radio' src='{1}'/>", txt, "../../../../Upload/Image/Small/" + img);
                                    else
                                        item = string.Format("<img alt='{0}' class='img-radio' src='{1}'/>", txt, "../../Upload/Image/Small/" + img);
                                else
                                    item = txt;
                                break;

                        }
                        lblTitle.Text = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString();
                        rd.Items.Add(new ListItem(item, ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()));
                    }
                }
            }
            catch (Exception ex) { }
        }
    }
    protected void rpPNotImpactBuy_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            RadioButtonList rd = (RadioButtonList)e.Item.FindControl("rpValue");
            Label lblTitle = (Label)e.Item.FindControl("lblTitle");

            IEnumerable<object> valueList = ((IEnumerable<object>)(((System.Data.DataRowView)(e.Item.DataItem)).Row["value"]));
            string item = string.Empty;
            try
            {
                if (valueList != null)
                    foreach (object itm in valueList)
                    {
                        string txt = itm.GetType().GetProperty("txt").GetValue(itm, null).ToString();
                        string img = itm.GetType().GetProperty("img").GetValue(itm, null).ToString();
                        string type = itm.GetType().GetProperty("typ").GetValue(itm, null).ToString();
                        string ImpactBuy = itm.GetType().GetProperty("ImpactBuy").GetValue(itm, null).ToString();
                        if (txt != string.Empty && ImpactBuy == "0")
                        {
                            switch (type)
                            {
                                case "1":
                                    item = txt;
                                    break;
                                case "2":
                                    item = string.Format("<img alt='{0}' class='img-radio' src='{1}'/>", txt, txt == "1" ? "../../Themes/Admin/Image/checked.png" : "../../Themes/Admin/Image/uncheck.png");
                                    break;
                                case "3":
                                case "5":
                                    if (img != null && img != string.Empty)
                                        if (ProductDetailIddy != null && ProductDetailIddy.ToString().Length > 0)
                                            item = string.Format("<img alt='{0}' class='img-radio' src='{1}'/>", txt, "../../../../Upload/Image/Small/" + img);
                                        else
                                            item = string.Format("<img alt='{0}' class='img-radio' src='{1}'/>", txt, "../../Upload/Image/Small/" + img);
                                    else
                                        item = txt;
                                    break;

                            }
                            lblTitle.Text = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString();
                            rd.Items.Add(new ListItem(item, ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()));
                        }
                    }
            }
            catch (Exception ex)
            {
            }
        }
    }
    protected void repListProduct_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
       

        //if (e.CommandName == "Shop")
        //{
        //    string selectedValue = null;
        //    bool showMsg = false;
        //    HiddenField hfProducerId = e.Item.FindControl("hfCreatBy") as HiddenField;
        //    HiddenField hfProductId = e.Item.FindControl("hfProductId") as HiddenField;
        //    HtmlControl divShopCnt = e.Item.FindControl("divShopCnt") as HtmlControl;
        //    Button OnlineShop_btnAdd = e.Item.FindControl("OnlineShop_btnAdd") as Button;
        //    if (Session["UserId"] != null)
        //    {
        //        DataRow Dr_Save = TempOrder.InsertRow(Convert.ToInt32(Session["UserId"]), Convert.ToInt32(hfProductId.Value),
        //            1, selectedValue == null ? null : "<r>" + selectedValue + "</r>", 1, Convert.ToInt32(hfProducerId.Value));

        //        if (Dr_Save != null)
        //        {
        //            if (Convert.ToBoolean(Dr_Save[0]))
        //            {
        //                ((Label)Page.Master.FindControl("lblCountAll")).Text = (Convert.ToInt32(((Label)Page.Master.FindControl("lblCountAll")).Text) + 1).ToString();
        //                showMsg = Dr_Save[1].ToString() == string.Empty ? false : true;
        //                Session["ErorrMsg"] = Dr_Save[1].ToString();
        //            }
        //            else
        //            {
        //                //PlcError.Visible = true;
        //                //lblError.Text = Dr_Save[1].ToString();
        //            }
        //        }
        //        //else
        //        //{
        //        //    PlcError.Visible = true;
        //        //    lblError.Text = Dr_Save[1].ToString();
        //        //}
        //    }
        //    else
        //    {
        //        SateManagment stateManagement = new SateManagment();
        //        if (selectedValue != null)
        //            selectedValue = "<r>" + selectedValue + "</r>";
        //        string Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");

        //        if (Xml != null && Xml != string.Empty && Xml.Replace("\r\n", "").Replace(" ", "").Contains("<IdP>" + hfProductId.Value + "</IdP><ProId>" + hfProducerId.Value + "</ProId>" + selectedValue) &&
        //            Xml.Replace("\r\n", "").Replace(" ", "").Contains("<oTy>1</oTy>"))
        //        {
        //            XmlDocument xmlDoc = new XmlDocument();
        //            xmlDoc.LoadXml(Xml);
        //            XmlNodeList lstNodes = xmlDoc.GetElementsByTagName("Info");
        //            foreach (XmlNode nd in lstNodes)
        //            {
        //                if (nd.InnerXml.Contains("<IdP>" + hfProductId.Value + "</IdP><ProId>" + hfProducerId.Value + "</ProId>" + selectedValue) &&
        //                    nd.InnerXml.Contains("<oTy>1</oTy>"))
        //                {
        //                    string[] splited = nd.InnerXml.Split(new string[] { "<Cn>" }, StringSplitOptions.None);
        //                    string[] splited2 = splited[1].Split(new string[] { "</Cn>" }, StringSplitOptions.None);
        //                    int xmlCnt = Convert.ToInt32(splited2[0]) + 1;
        //                    //if (hfOrderType.Value == "1")
        //                    {
        //                        int count = Product.GetCountProduct(Convert.ToInt32(hfProductId.Value), Convert.ToInt32(hfProducerId.Value));
        //                        if (xmlCnt > count)
        //                        {
        //                            xmlCnt = count;
        //                            showMsg = true;
        //                            Session["ErorrMsg"] = "تعداد بیشتر از موجودی است";
        //                        }
        //                    }
        //                    nd.InnerXml = splited[0] + "<Cn>" + xmlCnt.ToString() + "</Cn>" + splited2[1];
        //                }
        //            }

        //            stateManagement.SetMultipleUsingSingleKeyCookies("Basket", xmlDoc.InnerXml);
        //            ((Label)Page.Master.FindControl("lblCountAll")).Text = stateManagement.GetCount("Basket").ToString();
        //        }
        //        else
        //        {
        //            int cnt = 1;
        //            stateManagement.SetMultipleUsingSingleKeyCookies("Basket", Convert.ToInt32(hfProductId.Value),
        //                cnt.ToString(), "1", Convert.ToInt32(hfProducerId.Value), selectedValue);
        //            ((Label)Page.Master.FindControl("lblCountAll")).Text = (Convert.ToInt32(((Label)Page.Master.FindControl("lblCountAll")).Text) + 1).ToString();
        //        }
        //    }
        //    //OnlineShop_btnAdd.Visible = false;
        //    OnlineShop_btnAdd.Style.Add("display", "none");
        //    divShopCnt.Style.Remove("display");
        //    divShopCnt.Style.Add("display", "block ruby");
        //    //BindData();
        //    if(hfCheck.Value == "1")
        //    {
        //        hfCheck.Value = string.Empty;
        //        Start = Convert.ToInt32(ViewState["Start"].ToString());
        //        count = Convert.ToInt32(ViewState["End"].ToString());
        //        BindData();
        //    }
        //}
        //else 
        if (e.CommandName == "ImpactBuy")
        {
            string strScript = "OpenImpactBuy(" + e.CommandArgument.ToString().Split('-')[0] + "," + e.CommandArgument.ToString().Split('-')[1] + ")";
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "newPro", strScript, true);
          
        }
    }
}
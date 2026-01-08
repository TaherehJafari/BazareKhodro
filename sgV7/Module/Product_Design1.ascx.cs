using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml.Linq;

public partial class Module_Product_Design1 : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindData();
            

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
            dt = Portal.Product.SelectListSortType(UserID, CategoryId, Start, Type, Sort, IsShow,null, null, ProducerId, 1, count, null, ProductId, null, null);
         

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
           
        }
        catch (Exception ex)
        {
        }
    }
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
   
    protected void repListProduct_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            string ID = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString();

            //string CreateBy = "";
            //ImageButton btnAddProduct = (ImageButton)e.Item.FindControl("btnAddProduct");
            //HtmlInputButton OnlineShop_btnAdd = (HtmlInputButton)e.Item.FindControl("OnlineShop_btnAdd");
            //HtmlControl divShopCnt = e.Item.FindControl("divShopCnt") as HtmlControl;
            //HiddenField hfIsActiveBuy = (HiddenField)e.Item.FindControl("hfIsActiveBuy");
            //HiddenField hfProductCount = (HiddenField)e.Item.FindControl("hfProductCount");
            //HiddenField hfOrderIsActive = (HiddenField)e.Item.FindControl("hfOrderIsActive");
            //if (Convert.ToBoolean(hfIsActiveBuy.Value) == true)
            //{
            //    HtmlInputImage OnlineShop_imbUp = (HtmlInputImage)e.Item.FindControl("OnlineShop_imbUp");
            //    HtmlInputImage OnlineShop_imbDown = (HtmlInputImage)e.Item.FindControl("OnlineShop_imbDown");
            //    TextBox lblCountPtoduct = (TextBox)e.Item.FindControl("txtCountPtoduct");
            //    if (hfProductCount.Value.ToString() != "")
            //    {
            //        if (Convert.ToInt32(hfProductCount.Value.ToString()) > 0)
            //        {
            //            OnlineShop_btnAdd.Attributes.Add("onclick", string.Format("return addto('{0}','{1}','{2}','{3}','{4}');", lblCountPtoduct.ClientID, ID, CreateBy, divShopCnt.ClientID, OnlineShop_btnAdd.ClientID));
            //            OnlineShop_imbUp.Attributes.Add("onclick", string.Format("return upto('{0}','{1}','{2}','{3}','{4}');", lblCountPtoduct.ClientID, 1, string.Empty, ID, CreateBy));
            //            OnlineShop_imbDown.Attributes.Add("onclick", string.Format("return upto('{0}','{1}','{2}','{3}','{4}');", lblCountPtoduct.ClientID, 0, 0, ID, CreateBy));
            //        }
            //        else
            //        {
            //            btnAddProduct.Visible = false;
            //            OnlineShop_btnAdd.Visible = false;
            //        }
            //    }
            //    else
            //    {
            //        OnlineShop_btnAdd.Attributes.Add("onclick", string.Format("return addto('{0}','{1}','{2}','{3}','{4}');", lblCountPtoduct.ClientID, ID, CreateBy, divShopCnt.ClientID, OnlineShop_btnAdd.ClientID));
            //        OnlineShop_imbUp.Attributes.Add("onclick", string.Format("return upto('{0}','{1}','{2}','{3}','{4}');", lblCountPtoduct.ClientID, 1, string.Empty, ID, CreateBy));
            //        OnlineShop_imbDown.Attributes.Add("onclick", string.Format("return upto('{0}','{1}','{2}','{3}','{4}');", lblCountPtoduct.ClientID, 0, 0, ID, CreateBy));
            //    }
            //}
            //else
            //{
            //    btnAddProduct.Visible = false;
            //    OnlineShop_btnAdd.Visible = false;
            //}

            HyperLink hfImg = (HyperLink)e.Item.FindControl("hfImg");
            //string Title = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString();
            //string NavigateUrl = Page.GetRouteUrl("ProductDetail", new { Name = Encrypt.EncodeText(Title.Replace("\t", "").Replace("\n","")), ProductId = ID });
            //hfImg.NavigateUrl = NavigateUrl;
           
            #region HoverImages
            string HoverImages = ((System.Data.DataRowView)(e.Item.DataItem)).Row["HoverImages"].ToString();
            if (HoverImages != string.Empty)
            {
                XDocument xmlAPDP = new XDocument(XDocument.Parse(HoverImages));
                System.Web.UI.WebControls.Image imgProduct = (System.Web.UI.WebControls.Image)e.Item.FindControl("imgProduct");
                System.Web.UI.WebControls.Image imgProductover = (System.Web.UI.WebControls.Image)e.Item.FindControl("imgProductover");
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
                        hfImg.Attributes.Add("data-image", "/Upload/Image/Small/" + item.image);
                    }
                    if (item.IsShow.ToString() == "0")
                    {
                        imgProductover.ImageUrl = "~/Upload/Image/Small/" + item.image;
                        mouseover = item.image;
                        hover = true;
                    }
                }

                if (hover == true)
                {
                    // imgProductover
                    // imgProduct.Attributes.Add("onmouseover", "changeImageOver('" + mouseover + "',this)");
                    //imgProduct.Attributes.Add("onmouseout", "changeImageOver('" + mouseout + "',this)");
                }
            }
            #endregion

            //#region DetailValuesImage
            //string DetailValuesImage = ((System.Data.DataRowView)(e.Item.DataItem)).Row["DetailValuesImage"].ToString();
            //if (DetailValuesImage != string.Empty)
            //{
            //    Repeater rpPImpactBuy = (Repeater)e.Item.FindControl("rpPImpactBuy");
            //    Repeater rpPNotImpactBuy = (Repeater)e.Item.FindControl("rpPNotImpactBuy");
            //    XDocument xmlAPDP = new XDocument(XDocument.Parse(DetailValuesImage));

            //    var table = new DataTable();
            //    table.Columns.Add("Id", typeof(string));
            //    table.Columns.Add("Title", typeof(string));
            //    table.Columns.Add("value", typeof(object));

            //    DataTable queryImage = (from i in xmlAPDP.Root.Elements("item")
            //                            select new
            //                            {
            //                                Id = i.Element("Id").Value,
            //                                Title = i.Element("Title").Value,
            //                                value = i.Elements("value").Elements("r").Elements("i")
            //                                        //.Where(r => (string)r.Element("ImpactBuy").Value == "1")
            //                                        .Select(r => new
            //                                        {
            //                                            txt = (string)r.Element("txt").Value,
            //                                            img = (string)r.Element("img").Value,
            //                                            typ = (string)r.Element("typ").Value,
            //                                            ImpactBuy = (string)r.Element("ImpactBuy").Value
            //                                        })
            //                            })
            //                            .Aggregate(table, (dt, r) =>
            //                            {
            //                                dt.Rows.Add(r.Id, r.Title, r.value); return dt;
            //                            });
            //    rpPImpactBuy.DataSource = queryImage;
            //    rpPImpactBuy.DataBind();

            //    //DataTable queryImage1 = (from i in xmlAPDP.Root.Elements("item")
            //    //                        select new
            //    //                        {
            //    //                            Id = i.Element("Id").Value,
            //    //                            Title = i.Element("Title").Value,
            //    //                            value = i.Elements("value").Elements("r").Elements("i")
            //    //                                    .Where(r => (string)r.Element("ImpactBuy").Value == "0")
            //    //                                    .Select(r => new
            //    //                                    {
            //    //                                        txt = (string)r.Element("txt").Value,
            //    //                                        img = (string)r.Element("img").Value,
            //    //                                        typ = (string)r.Element("typ").Value,
            //    //                                        ImpactBuy = (string)r.Element("ImpactBuy").Value
            //    //                                    })
            //    //                        })
            //    //                        .Aggregate(table, (dt, r) =>
            //    //                        {
            //    //                            dt.Rows.Add(r.Id, r.Title, r.value); return dt;
            //    //                        });

            //    rpPNotImpactBuy.DataSource = queryImage;
            //    rpPNotImpactBuy.DataBind();
            //}
            //#endregion DetailValuesImage

            //HtmlGenericControl divCompare = e.Item.FindControl("divCompare") as HtmlGenericControl;
            ////ShowCompare  برای اینکه مشخص کنیم چه جاهایی در صورت فعال بودن قابلیت مقایسه(در جدول دسته بندی محصولات مشخص می شود) چک باکس مقایسه نمایش داده شود
            //if (((CategoryId != null) && (Category.GetCompareStatus(CategoryId.GetValueOrDefault()))) && ShowCompare)
            //    divCompare.Visible = true;
            //else
            //    divCompare.Visible = false;

            //if(OnlineShop_btnAdd.Visible)
            //{
            //    DataTable dtOrder = new DataTable();
            //    if (Session["UserId"] != null)
            //    {
            //        dtOrder = TempOrder.SelectRow(Convert.ToInt32(Session["UserId"].ToString()), new object[] { "ProductId", ID });
            //    }
            //    else
            //    {
            //        SateManagment stateManagement = new SateManagment();
            //        string Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");
            //        if (Xml != null)
            //        {
            //            dtOrder = TempOrder.SelectRowCooki(Xml, new object[] { "ProductId", ID });
            //        }
            //    }
            //    if (dtOrder.Rows.Count > 0)
            //    {
            //        //OnlineShop_btnAdd.Visible = false;
            //        OnlineShop_btnAdd.Style.Add("display", "none");
            //        //HtmlControl divShopCnt = e.Item.FindControl("divShopCnt") as HtmlControl;
            //        divShopCnt.Style.Remove("display");
            //        divShopCnt.Style.Add("display", "block ruby");
            //        TextBox txtCountPtoduct = e.Item.FindControl("txtCountPtoduct") as TextBox;
            //        txtCountPtoduct.Text = dtOrder.Rows[0]["Count"].ToString();
            //    }
            //}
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
   
    protected void repListProduct_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
      if (e.CommandName == "ImpactBuy")
        {
            string strScript = "OpenImpactBuy(" + e.CommandArgument.ToString().Split('-')[0] + "," + e.CommandArgument.ToString().Split('-')[1] + ")";
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "newPro", strScript, true);
          
        }
    }
}
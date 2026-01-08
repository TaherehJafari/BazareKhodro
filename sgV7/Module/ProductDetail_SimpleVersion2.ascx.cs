using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Text.RegularExpressions;

public partial class Module_ProductDetail_SimpleVersion2 : System.Web.UI.UserControl
{
    private static int? color = null;
    private static int? size = null;

    protected void Page_Init(object sender, EventArgs e)//به خاطر مقدار دهی ماژول کامنت گذاری اطلااعات به جای پیج لود در پیری لود ،لود می شوند
    {
        Session["startConversion"] = false;//رفع خطای The state information is invalid for this page and might be corrupted.

        DataTable Dt_Product = null;
        ////  ----------------------------comment------------------
        if (HttpContext.Current.Request.RequestContext.RouteData.Values.Count > 0)
        {
            if (HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"] != null)
           {
                int ProductId = Convert.ToInt32(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]);

                Module_ImageWithCarouselbtn Module_ImageWithCarouselbtn = (Module_ImageWithCarouselbtn)Page.LoadControl("~/Module/ImageWithCarouselbtn.ascx");
                Module_ImageWithCarouselbtn.FkId = ProductId;
                Module_ImageWithCarouselbtn.PublicId = 13;
                Module_ImageWithCarouselbtn.DataBind();
                plcimage.Controls.Add(Module_ImageWithCarouselbtn);

                Dt_Product = Portal.Product.Product_SelectOne(ProductId);
            if (Dt_Product.Rows.Count > 0)
            {
                    ViewState["ProducerId"] = Dt_Product.Rows[0]["CreatBy"].ToString();
                    hfProducerId.Value = Dt_Product.Rows[0]["CreatBy"].ToString();
                    lblTitle.Text= Dt_Product.Rows[0]["Title"].ToString();
                    lblDescription.Text = Dt_Product.Rows[0]["Summery"].ToString();
                    ltrDescription.Text= Dt_Product.Rows[0]["Descriptin"].ToString();
              
                    //            //--------------------------RelatedProduct----------------------------
                    ProductsListOfCategories.Mode = 2;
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
                    ProductsListOfCategories.DataBind();
                    if (Dt_Product.Rows[0]["TypeRelated"] != null && Dt_Product.Rows[0]["TypeRelated"].ToString().Length > 0)
                        divRelated.Visible = true;
                    else
                        divRelated.Visible = false;


                }

       
          }
        }
        ////////////////////////////////


        if (!IsPostBack)
        {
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
                        if (Dt_Product.Rows[0]["ShowImageProduct"].ToString() == "1")
                        {
                            divProsuctImage.Visible = true;
                            Image.FkId = ProductId;
                            Image.PublicId = 78;
                            Image.Cssclass = "item-bg";
                            Image.ShowTitle = true;
                            //Image.CustomDesign = "1";
                            Image.DataBind();
                        }
                        else
                            divProsuctImage.Visible = false;
                        if (Dt_Product.Rows.Count > 0)
                        {
                            
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "NotAllowed", "NoAccessAlert('" + dtRet.Rows[0]["Msg"].ToString() + "'," + ProductId + ");", true);
                    }
                  
                }
             
            }
        }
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
    

    #region BindKeyword
    public void BindKeyword(int Id)
    {
        //DataTable dt = Portal.Keyword.SelectAllReletedKeyword((int)EnumHelper.EnumTableType.Product, Id);
        //if (dt.Rows.Count > 0)
        //{
        //    plcKeyword.Visible = true;
        //    rpKeyword.DataSource = dt;
        //    rpKeyword.DataBind();

        //}
        //else
        //    plcKeyword.Visible = false;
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
    


}
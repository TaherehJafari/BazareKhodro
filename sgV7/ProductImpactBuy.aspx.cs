using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class ProductImpactBuy : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            OnlineShop_imbUp.Attributes.Add("onclick", string.Format("return upto('{0}','{1}');", txtCountPtoduct.ClientID, 1));
            OnlineShop_imbDown.Attributes.Add("onclick", string.Format("return upto('{0}','{1}','{2}');", txtCountPtoduct.ClientID, 0, 0));

            DataTable dt = Product.Product_ImpactBuy(Convert.ToInt32(Request["CatId"].ToString()), Convert.ToInt32(Request["Id"].ToString()));
            rpPImpactBuy.DataSource = dt;
            rpPImpactBuy.DataBind();
            hfProducerId.Value = dt.Rows[0]["UserID"].ToString();
            bindProduct();
        }
    }
    protected void rpValue_SelectedIndexChanged(object sender, EventArgs e)
    {
        int ProductId = Convert.ToInt32(Request["Id"]);
        ViewState["ImageDetailSelect"] = null;
        foreach (RepeaterItem item in rpPImpactBuy.Items)
        {
            RadioButtonList rpValue = (RadioButtonList)item.FindControl("rpValue");
            if (rpValue.SelectedValue != string.Empty)
            {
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
    protected void rpPImpactBuy_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            string type = DataBinder.Eval(e.Item.DataItem, "Type").ToString();
            RadioButtonList rd = (RadioButtonList)e.Item.FindControl("rpValue");
            DropDownList drp = (DropDownList)e.Item.FindControl("drp");

            DataTable dt = Portal.ProductDetail.DetailValuesClient_SelectAll(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(Request["Id"]), 
                Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "UserID")));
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
            DataTable dt = Product.ProductCheck(ViewState["Idvalue"] != null ? "<r>" + ViewState["Idvalue"].ToString() + "</r>" : null, 1, Convert.ToInt32(Request["Id"]), null);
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
        }
    }
    protected void drp_SelectedIndexChanged(object sender, EventArgs e)
    {
        int ProductId = Convert.ToInt32(Request["Id"]);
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
            DataRow Dr_Save = TempOrder.InsertRow(Convert.ToInt32(Session["UserId"]), Convert.ToInt32(Request["Id"]), Convert.ToInt32(txtCountPtoduct.Text), selectedValue == null ? null : "<r>" + selectedValue + "</r>", 1, Convert.ToInt32(hfProducerId.Value));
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

            if (Xml != null && Xml != string.Empty && Xml.Replace("\r\n", "").Replace(" ", "").Contains("<IdP>" +
                Request["Id"] + "</IdP><ProId>" + hfProducerId.Value + "</ProId>" + selectedValue) &&
                Xml.Replace("\r\n", "").Replace(" ", "").Contains("<oTy>1</oTy>"))
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(Xml);
                XmlNodeList lstNodes = xmlDoc.GetElementsByTagName("Info");
                foreach (XmlNode nd in lstNodes)
                {
                    if (nd.InnerXml.Contains("<IdP>" + Request["Id"] + "</IdP><ProId>" + hfProducerId.Value + "</ProId>" + selectedValue) &&
                        nd.InnerXml.Contains("<oTy>1</oTy>"))
                    {
                        string[] splited = nd.InnerXml.Split(new string[] { "<Cn>" }, StringSplitOptions.None);
                        string[] splited2 = splited[1].Split(new string[] { "</Cn>" }, StringSplitOptions.None);
                        int xmlCnt = Convert.ToInt32(splited2[0]) + Convert.ToInt32(txtCountPtoduct.Text);

                        int count = Product.GetCountProduct(Convert.ToInt32(Request["Id"]), Convert.ToInt32(hfProducerId.Value));
                        if (xmlCnt > count)
                        {
                            xmlCnt = count;
                            showMsg = true;
                            Session["ErorrMsg"] = "تعداد بیشتر از موجودی است";
                        }

                        nd.InnerXml = splited[0] + "<Cn>" + xmlCnt.ToString() + "</Cn>" + splited2[1];
                    }
                }

                stateManagement.SetMultipleUsingSingleKeyCookies("Basket", xmlDoc.InnerXml);
            }
            else
            {
                int cnt = Convert.ToInt32(txtCountPtoduct.Text);
                stateManagement.SetMultipleUsingSingleKeyCookies("Basket", Convert.ToInt32(Request["Id"]),
                    cnt.ToString(), "1", Convert.ToInt32(hfProducerId.Value), selectedValue);
                //((Label)Page.Master.FindControl("lblCountAll")).Text = (Convert.ToInt32(((Label)Page.Master.FindControl("lblCountAll")).Text) + Convert.ToInt32(txtCountPtoduct.Text)).ToString();
            }
        }
        bindProduct();
    }
    public void BindImage(int ProductId, ref string DefualImage)
    {
        //DataTable dtTabImage = ProductDetail.SelectImageProductDetailResult(ProductId, Function.GetNullString(ViewState["ImageDetailSelect"]), 13);

        ////select from image

        //repGallery.DataSource = dtTabImage;
        //repGallery.DataBind();

        //if (dtTabImage.Rows.Count > 0)
        //{
        //    //    if (dtTabImage.Rows[0]["ImageId"].ToString()!="")
        //    //    {
        //    //        repGallery.DataSource = dtTabImage;
        //    //        repGallery.DataBind();
        //    //        DataRow[] dr = dtTabImage.Select("Id="+ dtTabImage.Rows[0]["ImageId"]+" or IsShow=true");
        //    //        DefualImage = dr[0]["Image"].ToString();
        //    //    }
        //    //    else
        //    //    {  if (dtTabImage.Select("IsShow=true").Length > 0)
        //    //            repGallery.DataSource = dtTabImage.Select("IsShow=true").CopyToDataTable();
        //    //        else
        //    //            repGallery.DataSource = dtTabImage;
        //    //        repGallery.DataBind();

        //    DataRow[] dr = dtTabImage.Select("IsShow=true");
        //    if (dr.Count() > 0)
        //        DefualImage = dr[0]["Image"].ToString();
        //    else
        //        DefualImage = dtTabImage.Rows[0]["Image"].ToString();
        //    //    }

        //    zoom_03f.Src = "~/Upload/Image/large/" + DefualImage;
        //    zoom_03f.Alt = Function.GetNullString(dtTabImage.Rows[0]["Title"]);
        //    zoom_03f.Attributes.Add("data-zoom-image", "../../Upload/Image/large/" + DefualImage);
        //    string myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" >\n";
        //    myScript += "  $(window).load(function () { rb0101(); });";
        //    myScript += "\n\n </script>";
        //    Page.ClientScript.RegisterStartupScript(this.GetType(), "myKey", myScript, false);
        //}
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
    protected void GridViewBasket_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteOrder")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            if (Session["UserId"] != null)
            {
                TempOrder.DeleteRow(Convert.ToInt32(Session["UserId"]), Convert.ToInt32(GridViewBasket.DataKeys[row.RowIndex].Values[0]));
            }
            else
            {
                SateManagment stateManagement = new SateManagment();
                stateManagement.DeleteRecord("Basket", Convert.ToInt32(GridViewBasket.DataKeys[row.RowIndex].Values[0]));
                //((Label)Page.Master.FindControl("lblCountAll")).Text = stateManagement.GetCount("Basket").ToString();
            }
            ViewState.Remove("PriceAllRed");
            ViewState.Remove("AllPrice");

            bindProduct();
        }
    }
    #region  bindProduct
    /// <summary>
    /// بایند سبد خرید از جدول temp
    /// </summary>
    public void bindProduct()
    {
        try
        {
            DataTable dtOrder = new DataTable();
            if (Session["UserId"] != null)
            {
                dtOrder = TempOrder.SelectRow(Convert.ToInt32(Session["UserId"].ToString()), new object[] { "ProductId", Request["Id"] });
            }
            else
            {
                SateManagment stateManagement = new SateManagment();
                string Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");
                if (Xml != null)
                {

                    dtOrder = TempOrder.SelectRowCooki(Xml, new object[] { "ProductId", Request["Id"] });
                }
            }
            if (dtOrder.Rows.Count > 0)
            {
                GridViewBasket.DataSource = dtOrder;
                GridViewBasket.DataBind();
            }
            else
            {
                lblError.Text = " این محصول در سبد خرید موجود نمی باشد";
            }
        }
        catch (Exception ex) { }
    }
    #endregion
    protected void GridViewBasket_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //چک کردن  محصول از نوع خدماتی
            if (!Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsServices")))
                HfService.Value = false.ToString();

            HiddenField hfCount = e.Row.FindControl("hfCount") as HiddenField;
            TextBox txtCountProduct = e.Row.FindControl("txtCountProduct") as TextBox;
            txtCountProduct.Text = hfCount.Value;

            if (ViewState["PriceAllRed"] == null)
            {
                ViewState["PriceAllRed"] = Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "Price")) * Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "Count"));
                ViewState["priceType"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "priceType"));
            }
            else
                ViewState["PriceAllRed"] = Convert.ToInt64(ViewState["PriceAllRed"]) + (Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "Price")) * Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Count")));

            if (ViewState["AllPrice"] == null)
            {
                ViewState["AllPrice"] = Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "OrderPrice")) * Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Count"));
            }
            else
                ViewState["AllPrice"] = Convert.ToInt64(ViewState["AllPrice"]) + (Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "OrderPrice")) * Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Count")));
        }

        if (e.Row.RowType == DataControlRowType.Footer)
        {
            Label LblAllPriceRed = (Label)e.Row.FindControl("LblAllPriceRed");
            LblAllPriceRed.Text = SplitMoney(ViewState["PriceAllRed"].ToString()) + " " + ViewState["priceType"].ToString();

            Label LblAllPrice = (Label)e.Row.FindControl("LblAllPrice");
            LblAllPrice.Text = SplitMoney(ViewState["AllPrice"].ToString()) + " " + ViewState["priceType"].ToString();
        }
    }
}
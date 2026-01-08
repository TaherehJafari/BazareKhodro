using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.Text;

public partial class Admin_ProductOrderInfo : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", ("SuccessSubmit()"), true);
            return;
        }
        //PageDrop();
        if (!IsPostBack)
        {
            if (Request.QueryString["Id"] != "")
            {
                int Id = Convert.ToInt32(Request.QueryString["Id"]);

                //bind Sabad Kala
                DataTable dtDetail = OrderDetail.SelectAll(Id);
                GridViewBasket.DataSource = dtDetail;
                GridViewBasket.DataBind();

                //Portal.Payment
                //bind Online

                if (ViewState["PayStatus"] == "1")
                {
                    for (int i = 0; i < grdOrderPayment.Rows.Count; i++)
                    {
                        DropDownList drpStatus = (DropDownList)grdOrderPayment.Rows[i].FindControl("drpStatus");
                        ImageButton btnEdit = (ImageButton)grdOrderPayment.Rows[i].FindControl("btnEdit");

                        drpStatus.Enabled = false;
                        btnEdit.Enabled = false;
                    }
                }

                DataTable dtTransfer = Portal.Transfer.Select(Id);
                if (dtTransfer != null && dtTransfer.Rows.Count > 0)
                {
                    grdTransfer.DataSource = dtTransfer;
                    grdTransfer.DataBind();

                    lblCuDesc.Text = dtTransfer.Rows[0]["CusDescription"].ToString();
                }
                //BindCustomer
                BindProvince();
                DataTable Dt_CustomerDetail = CustomerDetail.SelectRow(Id);
                if (Dt_CustomerDetail.Rows.Count > 0)
                {
                    grdOrderPayment.DataSource = OrderPayment.SelectRowPayment(Id, Convert.ToInt32(Dt_CustomerDetail.Rows[0]["UserId"].ToString()));
                    grdOrderPayment.DataBind();

                    hfId.Value = Dt_CustomerDetail.Rows[0]["Id"].ToString();
                    txtName.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Name"]);
                    txtLastName.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["LastName"]);

                    btnuser.Text = Dt_CustomerDetail.Rows[0]["UserName"].ToString();
                    if (Dt_CustomerDetail.Rows[0]["ProvinceId"].ToString() != "")
                    {
                        drpProvince.SelectedValue = Function.GetNullString(Dt_CustomerDetail.Rows[0]["ProvinceId"]);
                        var City = Province.SelectParent(Convert.ToInt32(drpProvince.SelectedValue));
                        drpCity.DataSource = City;
                        drpCity.DataTextField = "Name";
                        drpCity.DataValueField = "Id";
                        drpCity.DataBind();
                        drpCity.SelectedValue = Function.GetNullString(Dt_CustomerDetail.Rows[0]["CityId"]);
                    }
                    txtEmail.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Email"]);
                    txtMobile.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Mobile"]);
                    txtTell.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Tell"]);
                    txtAdress.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Adress"]);
                    txtPostalCode.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["PostalCode"]);
                    txtDescription.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Description"]);

                }
                //BindCustomer
            }
        }
    }
    public void BindProvince()
    {
        try
        {
            var ProvinceVar = Province.SelectParent(0);
            drpProvince.DataSource = ProvinceVar;
            drpProvince.DataTextField = "Name";
            drpProvince.DataValueField = "Id";
            drpProvince.DataBind();
            drpProvince.Items.Insert(0, new ListItem("انتخاب کنید", ""));

        }
        catch { }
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

    protected void grdOrderPayment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
             
           DropDownList  drpStatus= (DropDownList)e.Row.FindControl("drpStatus");
           drpStatus.DataSource = TbPublic.SelectAll(null, null, null, null, "TypePaymentorder", true);
           drpStatus.DataTextField = "Name";
           drpStatus.DataValueField = "Value";

           drpStatus.DataBind();

           drpStatus.SelectedValue = DataBinder.Eval(e.Row.DataItem, "PStatus").ToString();
           if (drpStatus.SelectedValue == "1" )//اگر یکی از پرداخت ها تائید شده بقیه هم غیر قعال
           {
               ViewState["PayStatus"] = "1";
               //drpStatus.Enabled = false;
           }       
        }
    }
    protected void btnEditCustomer_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = Portal.CustomerDetail.InsertRow(txtName.Text, txtLastName.Text, Function.GetIntegerValue(drpCity.SelectedValue), txtEmail.Text, txtMobile.Text, txtTell.Text, txtAdress.Text, txtPostalCode.Text, true, DateTime.Now, txtDescription.Text, null, null, new object[] { "Id", Convert.ToInt32(hfId.Value) });

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                string myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" id=\"EventScriptBlock\">\n";
                myScript += "alert('ثبت با موفقیت انجام شد');";
                myScript += "\n\n </script>";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "myKey", myScript, false);
            }
        }
    }
    protected void grdOrderPayment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DropDownList drpStatus = (DropDownList)row.FindControl("drpStatus");
            TextBox txtDesc = (TextBox)row.FindControl("txtDescription");

            DataRow Dr_Save = Portal.OrderPayment.Update(Convert.ToInt32(grdOrderPayment.DataKeys[row.RowIndex].Value), Convert.ToInt16(drpStatus.SelectedValue), txtDesc.Text);

            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                {
                    string myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" id=\"EventScriptBlock\">\n";
                    myScript += "alert('ثبت با موفقیت انجام شد');";
                    myScript += "\n\n </script>";
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "myKey", myScript, false);
                   
                    if (drpStatus.SelectedValue == "1" )//اگر یکی از پرداخت ها تائید شده بقیه هم غیر قعال
                    {
                        for (int i = 0; i < grdOrderPayment.Rows.Count; i++)
                        {
                            DropDownList drpStatuses = (DropDownList)grdOrderPayment.Rows[i].FindControl("drpStatus");
                            ImageButton btnEdit = (ImageButton)grdOrderPayment.Rows[i].FindControl("btnEdit");

                            drpStatuses.Enabled = false;
                            btnEdit.Enabled = false;
                        }
                    }
                }
            }
        }
    }
    protected void GridViewBasket_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (ViewState["SumPriceRed"] == null)
                ViewState["SumPriceRed"] = DataBinder.Eval(e.Row.DataItem, "Price");
            else
                ViewState["SumPriceRed"] = Convert.ToInt64(ViewState["SumPriceRed"]) + Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "Price"));
        
        }

        if(e.Row.RowType == DataControlRowType.Footer)
        {
            Label lblSumPriceRed = (Label)e.Row.FindControl("LblAllPriceRed");
            lblSumPriceRed.Text = SplitMoney(ViewState["SumPriceRed"].ToString());
        }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label LabelPrice = (Label)e.Row.FindControl("LabelPrice");

            if (ViewState["SumPrice"] == null)
                ViewState["SumPrice"] = LabelPrice.Text.Replace(",","");
            else
                ViewState["SumPrice"] = Convert.ToInt64(ViewState["SumPrice"]) + Convert.ToInt64(LabelPrice.Text.Replace(",", ""));
        }

        if (e.Row.RowType == DataControlRowType.Footer)
        {
            Label lblSumPrice = (Label)e.Row.FindControl("LblAllPrice");
            lblSumPrice.Text = SplitMoney(ViewState["SumPrice"].ToString());
        }

    }
}
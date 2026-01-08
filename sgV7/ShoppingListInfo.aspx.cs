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
using System.IO;

public partial class Admin_ShoppingListInfo : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("Login.aspx");
        }
        if (!IsPostBack)
        {            
            if (Request.QueryString["Id"] != "" && Request.QueryString["Id"] !=null)
            {                
                int Id=Convert.ToInt32(SettingSite.Decrypt(Request.QueryString["Id"]));

                //bind Sabad Kala
                GridViewBasket.DataSource = Portal.OrderDetail.SelectAll(Id);
                GridViewBasket.DataBind();




               //Portal.Payment
                //bind Online
                DataTable dtOrderPayment = OrderPayment.SelectRowPayment(Id, Convert.ToInt32(Session["UserId"]));
                grdOrderPayment.DataSource = dtOrderPayment;
                grdOrderPayment.DataBind();

                DataRow[] dr= dtOrderPayment.Select("PStatus=1");
                if (dr.Length > 0)
                {

                    DataTable dtDownload = Portal.FileUpload.SelectDownload(Id, Convert.ToInt32(Session["UserId"]));

                    if (dtDownload.Rows.Count > 0)
                    {
                        PlcDownload.Visible = true;
                        rpDownload.DataSource = dtDownload;
                        rpDownload.DataBind();
                    }
                    btnPayment.Visible = false;
                }
                grdTransfer.DataSource=Portal.Transfer.Select(Id);
                grdTransfer.DataBind();

                DataTable Dt_CustomerDetail = CustomerDetail.SelectRow(Id);
                if (Dt_CustomerDetail.Rows.Count > 0)
                {
                    hfId.Value = Dt_CustomerDetail.Rows[0]["Id"].ToString();
                    txtName.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Name"]);
                    txtLastName.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["LastName"]);
                    txtuser.Text = Dt_CustomerDetail.Rows[0]["UserName"].ToString();

                    // txtEmail.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Email"]);
                    txtMobile.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Mobile"]);
                    txtTell.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Tell"]);
                    txtAdress.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Adress"]);
                    txtPostalCode.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["PostalCode"]);

                }
                    //BindCustomer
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

    protected void btnPayment_Click(object sender, EventArgs e)
    {
        Response.Redirect("Payment.aspx?Id="+Request["Id"]);
    }

    private void Download_File(string FilePath)
    {
        Response.ContentType = ContentType;
        Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(FilePath));
        Response.WriteFile(FilePath);
        Response.End();
    }
    protected void rpDownload_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Download")
        {
            Download_File(Server.MapPath(@"~\Upload\FileUpload\Product\\" + e.CommandArgument.ToString()));
        }
    }
    protected void GridViewBasket_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //چک کردن  محصول از نوع خدماتی
            //if (!Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsServices")))
            //    ViewState["IsServices"] = false;

            Label lbl = (Label)e.Row.FindControl("LabelPriceRed");
            if (ViewState["PriceAll"] == null)
            {
                ViewState["PriceAll"] = Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "Price"));
                ViewState["priceType"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "priceType"));
            }
            else
                ViewState["PriceAll"] = Convert.ToInt64(ViewState["PriceAll"]) + Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "Price"));
        }

        if (e.Row.RowType == DataControlRowType.Footer)
        {
            Label LblAllPrice = (Label)e.Row.FindControl("LblAllPrice");
            LblAllPrice.Text = SplitMoney(ViewState["PriceAll"].ToString()) + " " + ViewState["priceType"].ToString();

        }
    }   
}
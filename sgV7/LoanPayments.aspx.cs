using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class LoanPayments : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataTable dtLoan = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "LoanPayment" });
            rblTypePayment.DataSource = dtLoan; 
            rblTypePayment.DataTextField = "Name";
            rblTypePayment.DataValueField = "Value";
            rblTypePayment.DataBind();
           
            DataTable dtPrice = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Price", "Value1", "True" });
            lblPriceType.Text = dtPrice.Rows[0]["Name"].ToString();
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = LoanPayment.InsertRow(new object[] { "Price", Convert.ToDecimal(txtPrice.Text), "TypePayment", rblTypePayment.SelectedValue});
        if (Dr_Save != null)
        {
            Response.Redirect("~/LoanPaymentsOnlineAdd.aspx?pi=" + Dr_Save["LoanId"].ToString());
        }
    }
}
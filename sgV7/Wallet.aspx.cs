
using Portal;
using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

public partial class Wallet : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] != null)
            {
                BindPayment();
                LoadBalance();
                LoadTransactions();
            }
            else
                Response.Redirect("Login.aspx");
        }
    }
    private void LoadBalance()
    {
        long balance = WalletOp.GetBalance(Int32.Parse(Session["UserId"].ToString().Split('~')[0]));
        lblBalance.Text = balance.ToString("N0") + " ریال";
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        gvTransactions.PageSize = e.CurrentPageSize;
        gvTransactions.PageIndex = e.CurrentPageNumber;
        LoadTransactions();
    }
    private void LoadTransactions(DateTime? from = null, DateTime? to = null)
    {
        int pageNumber = gvTransactions.PageIndex + 1;          // GridView.PageIndex از 0 شروع می‌شود
        int pageSize = gvTransactions.PageSize;
        int totalRows;
        var dt = WalletOp.GetTransactions( new object[] { "UserId", Int32.Parse(Session["UserId"].ToString().Split('~')[0]), "FromDate",from, "ToDate",to });
        totalRows = dt.Rows.Count > 0 ? (int)dt.Rows[0]["TotalRows"] : 0;
        int totalPages = (int)Math.Ceiling((double)totalRows / pageSize);
        custPager.TotalPages = totalPages;
        gvTransactions.DataSource = dt;
        gvTransactions.DataBind();
    }
    protected void btnFilter_Click(object sender, EventArgs e)
    {
        DateTime? from = Function.ConvertToMiladi(txtFrom.Text);
        DateTime? to = Function.ConvertToMiladi(txtTo.Text);
        LoadTransactions(from, to);
    }

    protected void btnRefresh_Click(object sender, EventArgs e)
    {
       txtFrom.Text=txtTo.Text="";
       LoadTransactions();
    }
    public void BindPayment()
    {

        #region Bindbank

        string TypeProject = ConfigurationManager.AppSettings["Type"].ToString();
        DataTable dtbank = Payment.SelectBank(1, new object[] { "TypeProject", TypeProject, "EventId", null });
        if (dtbank.Rows.Count > 0)
        {
            for (int i = 0; i < dtbank.Rows.Count; i++)
            {
                rdPayment.Items.Add(new ListItem("<img " + "alt='" + dtbank.Rows[i]["Text"].ToString() + "' src='" + "/Themes/Public/bankIcon/" + dtbank.Rows[i]["value1"] + "'/>", dtbank.Rows[i]["Id"].ToString()));

            }

            rdPayment.Items[0].Selected = true;

        }
               
        #endregion

    }
    
   
    protected void gvTransactions_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvTransactions.PageIndex = e.NewPageIndex;
        LoadTransactions();
    }
    /* -------- شارژ کیف پول -------- */

    protected void btnTopUp_Click(object sender, EventArgs e)
    {
        string val = txtTopUpAmount.Text.Replace(",", "").Trim();
        int amount;
        if (!int.TryParse(val, out amount) || amount < 10000 || amount > 100000000)
        {
            lblTopUpMessage.Text = "مبلغ باید بین ۱۰٬۰۰۰ تا ۱۰۰٬۰۰۰٬۰۰۰ ریال باشد.";
            return;
        }


    }
}
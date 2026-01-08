using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RequestExpertise : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadCars();
            LoadUserInfo();
            LoadExpertises();
            LoadPaymentTypes();
            BindPayment();
        }

    }
    void LoadUserInfo()
    {
        int userId = Int32.Parse(Session["UserId"].ToString().Split('~')[0]);
        var user = Portal.CustomerDetail.SelectRowByUserId(userId);

        lblName.Text = user.Rows[0]["Name"].ToString() + " " + user.Rows[0]["LastName"].ToString();
        lblMobile.Text = user.Rows[0]["Mobile"].ToString();
        lblcodeMeli.Text = user.Rows[0]["NationalCode"].ToString();
    }

    void LoadCars()
    {
        int userId =  Int32.Parse(Session["UserId"].ToString().Split('~')[0]);

        var dt = Portal.ConcertTicket.GetCarsNameForExpert(userId);

        // اگر هیچ رکوردی برنگشت:
        if (dt == null || dt.Rows.Count == 0)
        {
            // نمایش پیام به کاربر
            string script = "alert('🚗 خودرویی برای کارشناسی یافت نشد. لطفاً ابتدا خودروی خود را ثبت کنید.');";
            script += "window.location.href='Dashbord.aspx';";

            // ارسال اسکریپت به کلاینت
            ClientScript.RegisterStartupScript(this.GetType(), "noCars", script, true);
            return;
        }

        var cars = dt.AsEnumerable()
            .Select(row => new
            {
                Id = row.Field<int>("CarDetailId"),
                CarTitle = row.Field<string>("CarName")
                           
            })
            .ToList();

        ddlCars.DataSource = cars;
        ddlCars.DataTextField = "CarTitle";
        ddlCars.DataValueField = "Id";
        ddlCars.DataBind();

    }

    void LoadExpertises()
    {
        rptExpertises.DataSource = Portal.ConcertTicket.GetExpertises();
        rptExpertises.DataBind();
    }

    protected void Expertise_CheckedChanged(object sender, EventArgs e)
    {
        CalculateTotal();
    }

    void CalculateTotal()
    {
        long total = 0;

        foreach (RepeaterItem item in rptExpertises.Items)
        {
            var chk = (CheckBox)item.FindControl("chkExpertise");
            var price = (HiddenField)item.FindControl("hfPrice");

            if (chk != null && price != null && chk.Checked)
                total += Convert.ToInt64(price.Value);
        }

        lblTotalPrice.Text = total.ToString("N0");
    }
    void LoadPaymentTypes()
    {
        DataTable dt= Portal.TbPublic.SelectAll(null, null, null, null, "ConcertPayment", true);
        DataRow[] filteredRows = dt.Select("Value <> 7");
        rdPeymentType.DataSource = filteredRows.CopyToDataTable(); 
        rdPeymentType.DataValueField = "Value";
        rdPeymentType.DataTextField = "Name";
        rdPeymentType.DataBind();
        
    }
    public void BindPayment()
    {

        #region Bindbank

        string TypeProject = ConfigurationManager.AppSettings["Type"].ToString();
        DataTable dtbank = Payment.SelectBank(1, new object[] { "TypeProject", TypeProject });
        if (dtbank.Rows.Count > 0)
        {
            for (int i = 0; i < dtbank.Rows.Count; i++)
            {
                rdPayment.Items.Add(new ListItem("<img " + "alt='" + dtbank.Rows[i]["Text"].ToString() + "' src='" + "/Themes/Public/bankIcon/" + dtbank.Rows[i]["value1"] + "'/>", dtbank.Rows[i]["bankId"].ToString()));

            }

            rdPayment.Items[0].Selected = true;

        }
            
        #endregion

    }

   

    




}



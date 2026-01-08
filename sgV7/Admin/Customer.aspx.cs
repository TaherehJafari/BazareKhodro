using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;

public partial class Admin_Customer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        if (!IsPostBack)
        {
            PageLoad();
            if (Request.QueryString["Id"] != "")
                BindData();
        }
    }



    public void PageLoad()
    {
        DataTable Dt_Province = Province.SelectParent();
        drpProvince.DataSource = Dt_Province;
        drpProvince.DataTextField = "Name";
        drpProvince.DataValueField = "Id";
        drpProvince.DataBind();

    }

    public void BindData()
    {
        DataTable Dt_CustomerDetail = CustomerDetail.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_CustomerDetail.Rows.Count > 0)
        {
            txtName.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Name"]);
            txtLastName.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["LastName"]);
            drpProvince.SelectedValue = Function.GetNullString(Dt_CustomerDetail.Rows[0]["ProvinceId"]);
            txtEmail.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Email"]);
            txtMobile.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Mobile"]);
            txtTell.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Tell"]);
            txtAdress.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Adress"]);
            txtPostalCode.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["PostalCode"]);
            ChbActive.Checked = Function.GetNotNullBooleanValue(Dt_CustomerDetail.Rows[0]["Active"]);
            txtDescription.Text = Function.GetNullString(Dt_CustomerDetail.Rows[0]["Description"]);

            if (Dt_CustomerDetail.Rows[0]["UserId"].ToString() != "")
            {
                UserName.Visible = true;
                btnuser.Text = Dt_CustomerDetail.Rows[0]["UserName"].ToString();
                btnuser.Attributes.Add("onclick", "OpenUser(" + Dt_CustomerDetail.Rows[0]["UserId"] + ")");
               }
       
        }
    }



}
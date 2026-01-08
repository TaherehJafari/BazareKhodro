using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_CmsUserAdd : System.Web.UI.Page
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
        DataTable Dt_Province = Province.SelectParent(0);
        drpProvince.DataSource = Dt_Province;
        drpProvince.DataTextField = "Name";
        drpProvince.DataValueField = "Id";
        drpProvince.DataBind();

        drpProvince.Items.Insert(0, new ListItem("استان را انتخاب کنید", ""));
        drpCity.Items.Insert(0, new ListItem("استان را انتخاب کنید", ""));

        //-----------------UserType------------------
        //DataTable Price = Portal.TbPublic.SelectAll(null, null, new object[] { "Keyword", "UserType" });
        //rbUserType.DataSource = Price;
        //rbUserType.DataTextField = "Name";
        //rbUserType.DataValueField = "Value";
        //rbUserType.DataBind();

    }

    public void BindData()
    {
        DataTable Dt_ShopUser = CMSUser.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_ShopUser.Rows.Count > 0)
        {
            txtName.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Name"]);
            txtLastName.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["LastName"]);

            drpProvince.SelectedValue = Function.GetNullString(Dt_ShopUser.Rows[0]["ProvinceId"]);

            var ProvinceVar = Province.SelectParent(Convert.ToInt32(drpProvince.SelectedValue));
            drpCity.DataSource = ProvinceVar;
            drpCity.DataTextField = "Name";
            drpCity.DataValueField = "Id";
            drpCity.DataBind();
            drpCity.SelectedValue = Dt_ShopUser.Rows[0]["CityId"].ToString();

            txtPass.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Password"]);
            txtRPass.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Password"]);

            txtEmail.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Email"]);
            txtEmail.Enabled = false;
            txtMobile.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Mobile"]);
            txtTell.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Tell"]);
            txtAdress.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Adress"]);
            txtPostalCode.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["PostalCode"]);
            ChbActive.Checked = Function.GetNotNullBooleanValue(Dt_ShopUser.Rows[0]["Active"]);

            txtDescription.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Description"]);
            // rbUserType.SelectedValue = Dt_ShopUser.Rows[0]["UserType"].ToString();
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {


        //DataRow Dr_Save = ShopUser.InsertRow(Convert.ToInt32(rbUserType.SelectedValue),txtName.Text, txtLastName.Text, txtUserName.Text,txtPass.Text, Function.GetNotNullIntegerValue(drpProvince.SelectedValue), txtEmail.Text, txtMobile.Text, txtTell.Text, txtAdress.Text, txtPostalCode.Text, ChbActive.Checked,DateTime.Now, txtDescription.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
        DataRow Dr_Save = CMSUser.InsertRow(txtName.Text, txtLastName.Text, txtPass.Text, Function.GetNotNullIntegerValue(drpCity.SelectedValue), txtEmail.Text, txtMobile.Text, txtTell.Text, txtAdress.Text, txtPostalCode.Text, ChbActive.Checked, DateTime.Now, txtDescription.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "AdminId", Session["Admin"] });

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
            {

                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
            }
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }

    protected void drpProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpProvince.SelectedValue != "")
        {
            var ProvinceVar = Province.SelectParent(Convert.ToInt32(drpProvince.SelectedValue));
            drpCity.DataSource = ProvinceVar;
            drpCity.DataTextField = "Name";
            drpCity.DataValueField = "Id";
            drpCity.DataBind();
        }
        else
        {
            drpCity.Items.Clear();
        }

    }
}
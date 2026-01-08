using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_UserAmlakAdd : System.Web.UI.Page
{
    //------------------------ایجاد عضو جدید----------------------------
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

    }

    public void BindData()
    {
        DataTable user = UserRegister.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (user.Rows.Count > 0)
        {
            rbUserType.SelectedValue = user.Rows[0]["UserType"].ToString();
            txtAdress.Text = user.Rows[0]["Adress"].ToString();
            txtLastName.Text = user.Rows[0]["LastName"].ToString();
            txtMobile.Text = user.Rows[0]["Mobile"].ToString();
            txtName.Text = user.Rows[0]["Name"].ToString();
            drpProvince.SelectedValue = user.Rows[0]["ProvinceId"].ToString();
            drpProvince_SelectedIndexChanged(null, null);
            drpCity.SelectedValue = user.Rows[0]["CityId"].ToString();
            txtTell.Text = user.Rows[0]["Tell"].ToString();
            txtEmail.Text = user.Rows[0]["Email"].ToString();
            txtPostalCode.Text = user.Rows[0]["PostalCode"].ToString();
            txtBusiness.Text = user.Rows[0]["Business"].ToString();
            txtActiveType.Text = user.Rows[0]["ActiveType"].ToString();
            txtWebsite.Text = user.Rows[0]["Website"].ToString();
            ChbActive.Checked = Convert.ToBoolean(user.Rows[0]["Active"].ToString());
            txtUserName.Text = user.Rows[0]["UserName"].ToString();
            txtPass.Text = user.Rows[0]["Password"].ToString();
            pass.Attributes["style"] = "visibility: hidden";
            passtwo.Attributes["style"] = "visibility: hidden";
           
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        DataRow Dr_Save = UserRegister.InsertRow(Function.GetNotNullIntegerValue(rbUserType.SelectedValue), txtName.Text, txtLastName.Text, Function.GetNotNullIntegerValue(drpCity.SelectedValue),txtEmail.Text, txtMobile.Text, txtTell.Text, txtAdress.Text, txtPostalCode.Text, ChbActive.Checked, DateTime.Now,txtUserName.Text,txtPass.Text,txtBusiness.Text,txtActiveType.Text,txtWebsite.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
    protected void drpProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
        drpCity.Visible = true;
        DataTable dtcity = Portal.Province.SelectParent(Convert.ToInt32(drpProvince.SelectedValue));
        drpCity.DataSource = dtcity;
        drpCity.DataTextField = "Name";
        drpCity.DataValueField = "Id";
        drpCity.DataBind();
        drpCity.Items.Insert(0, new ListItem("شهر", "0"));
    }
}
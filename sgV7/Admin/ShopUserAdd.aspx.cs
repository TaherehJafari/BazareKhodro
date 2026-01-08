using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Collections.Generic;
using System.Linq;
public partial class Admin_ShopUser : System.Web.UI.Page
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
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 57))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 57);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3) && !Check(2))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            
            BindProvince();
            BindLevel();
            DataTable dtSiteSetting = SiteSetting.SelectRow();

            if (dtSiteSetting.Rows.Count > 0)
            {
                if (!Convert.ToBoolean(dtSiteSetting.Rows[0]["IsReagent"]))//اگر سیستم دارای معرف است
                    dvMarketersInfo.Visible = false;
                
                if (Convert.ToBoolean(dtSiteSetting.Rows[0]["ReagentIsRequired"]) && dvMarketersInfo.Visible && string.IsNullOrEmpty(cmbMarketersInfo.SelectedItem.Value))
                    RqReagentIsRequired.Visible = true;
                else
                    RqReagentIsRequired.Visible = false;

                cmbMarketersInfo.DataSource = Portal.User.SelectAll(null, null, new object[] { "IsMarketer", true });
                cmbMarketersInfo.DataTextField = "MarketerInfo";
                cmbMarketersInfo.DataValueField = "MarketerCode";
                cmbMarketersInfo.DataBind();
                cmbMarketersInfo.Items.Insert(0, new ListItem("---", ""));
            }

            if (Request.QueryString["Id"] != "")
                BindData();
            else
                txtUserName.Visible = true;
        }
    }

    private void BindLevel()
    {
        try
        {
            DataTable dtLevels = Levels.SelectAll(null, null);
            if (dtLevels.Rows.Count > 0)
            {
                divLevels.Visible = true;
                ddlLevel.DataSource = dtLevels;
                ddlLevel.DataTextField = "Title";
                ddlLevel.DataValueField = "Id";
                ddlLevel.DataBind();
            }
            else
            {
                divLevels.Visible = false;
            }
        }
        catch { }
    }

    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }

    public void BindProvince()
    {
        try
        {
            DataTable Dt_Province = Province.SelectParent(0);
            if (Dt_Province.Rows.Count > 0)
            {
                UpProvince.Visible = true;
                drpProvince.DataSource = Dt_Province;
                drpProvince.DataTextField = "Name";
                drpProvince.DataValueField = "Id";
                drpProvince.DataBind();
                drpProvince.Items.Insert(0, new ListItem("استان را انتخاب کنید", ""));
                drpCity.Items.Insert(0, new ListItem("استان را انتخاب کنید", ""));
            }
            else
            {
                UpProvince.Visible = false;

            }
        }
        catch { }
    }

    public void BindData()
    {
        DataTable Dt_ShopUser = ShopUser.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_ShopUser.Rows.Count > 0)
        {
            lblUserName.Visible = true;
            txtName.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Name"]);
            txtLastName.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["LastName"]);
            if (Dt_ShopUser.Rows[0]["ProvinceId"] != null && Dt_ShopUser.Rows[0]["ProvinceId"].ToString() != string.Empty)
            {
                drpProvince.SelectedValue = Function.GetNullString(Dt_ShopUser.Rows[0]["ProvinceId"]);
                var ProvinceVar = Province.SelectParent(Convert.ToInt32(drpProvince.SelectedValue));
                drpCity.DataSource = ProvinceVar;
                drpCity.DataTextField = "Name";
                drpCity.DataValueField = "Id";
                drpCity.DataBind();
                drpCity.SelectedValue = Dt_ShopUser.Rows[0]["CityId"].ToString();
            }
            lblUserName.Text = Dt_ShopUser.Rows[0]["UserName"].ToString();
            txtPass.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Password"]);
            txtRPass.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Password"]);
            txtEmail.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Email"]);
            txtMobile.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Mobile"]);
            txtTell.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Tell"]);
            txtAdress.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Adress"]);
            txtPostalCode.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["PostalCode"]);
            ChbActive.Checked = Function.GetNotNullBooleanValue(Dt_ShopUser.Rows[0]["Active"]);
            ddlLevel.SelectedValue = Function.GetNullString(Dt_ShopUser.Rows[0]["LevelId"]);
            txtDescription.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Description"]);
            txtMaxSpAdv.Text = SplitMoney(Dt_ShopUser.Rows[0]["MaxSpecialAdv"].ToString());
            if (dvMarketersInfo.Visible)
                cmbMarketersInfo.SelectedValue = Function.GetNullString(Dt_ShopUser.Rows[0]["MarketerCode"]);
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
        string[] splitedMoney = Money.Split('.');
        while (splitedMoney[0].Length > 3)
        {
            Value = splitedMoney[0].Substring(splitedMoney[0].Length - 3, 3) + Value;
            Value = ',' + Value;

            splitedMoney[0] = splitedMoney[0].Substring(0, splitedMoney[0].Length - 3);
        }
        if (splitedMoney[0].Length != 0)
        {
            Value = splitedMoney[0] + Value;
            if (splitedMoney.Length > 1 && splitedMoney[1] != null && splitedMoney[1] != string.Empty)
                Value = Value + "." + splitedMoney[1];
        }
        return Value;
    }
    #endregion splitMoney
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string strUserName = string.Empty;
        if (txtUserName.Visible)
            strUserName = txtUserName.Text;
        else
            strUserName = lblUserName.Text;

        string Xml = null;
        if (Session["UserId"] == null)
        {
            SateManagment stateManagement = new SateManagment();
            Xml = stateManagement.GetMultipleUsingSingleKeyCookies("Basket");
        }

        string MarketerCode = null;
        if (dvMarketersInfo.Visible)
            MarketerCode = cmbMarketersInfo.SelectedItem.Value;

        DataRow Dr_Save = ShopUser.InsertRow(txtName.Text, txtLastName.Text, txtPass.Text, Function.GetNotNullIntegerValue(drpCity.SelectedValue), txtEmail.Text, 
            txtMobile.Text, txtTell.Text, txtAdress.Text, txtPostalCode.Text, ChbActive.Checked, DateTime.Now, txtDescription.Text,null, 
           (ddlLevel.Visible==true?Function.GetIntegerValue(ddlLevel.SelectedItem.Value):null), Xml,
           new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "UserName", strUserName, "MarketerCode", MarketerCode,
               "MaxSpecialAdv", txtMaxSpAdv.Text.Replace(",","") });

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                SateManagment stateManagement = new SateManagment();
                stateManagement.DeleteCooki("Basket");
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            }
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
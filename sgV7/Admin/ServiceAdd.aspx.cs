using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_ServiceAdd : System.Web.UI.Page
{
    //-----------------------------ایجاد سرویس جدید---------------------
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        if (!IsPostBack)
        {
            DrpBind();

            if (Request.QueryString["ServicesId"] != "")
                BindData();
        }

    }

    public void BindData()
    {
        DataTable Dt_ShopUser = OrderSpecialService.SelectRow(Convert.ToInt32(Request.QueryString["ServicesId"]));
        if (Dt_ShopUser.Rows.Count > 0)
        {
            drpService.SelectedValue = Function.GetNullString(Dt_ShopUser.Rows[0]["SpecialServiceId"]);
          
            txtPrice.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Price"]);
            txtTime.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["DateDelivery"]);
            lblUnitPrice.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["UnitPrice"]);  

        }
    }

    public void DrpBind()
    {
        //-----------------------status---------------
        DataTable dtStatus = Portal.OrderSpecialService.SelectAllSpecial(new object[] { });
        drpService.DataSource = dtStatus;
        drpService.DataTextField = "Title";
        drpService.DataValueField = "Id";
        drpService.DataBind();
         //drpChangeStatus.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
         //drpChangeStatus.SelectedValue = "0";
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = OrderSpecialService.InsertRow(Convert.ToInt32(Request["Id"]), drpService.SelectedValue, Convert.ToDouble(txtPrice.Text), Convert.ToInt32(txtTime.Text), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["ServicesId"]) });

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
}
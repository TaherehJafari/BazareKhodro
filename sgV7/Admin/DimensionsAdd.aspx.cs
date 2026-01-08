using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_DimensionsAdd : System.Web.UI.Page
{
    //-----------------------------ایجاد ابعاد جدید--------------------
    protected void Page_Load(object sender, EventArgs e)
    {
       
            if (Session["Admin"] == null)
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                return;
            }
            if (!IsPostBack)
            {

                if (Request.QueryString["DimensionsId"] != "")
                    BindData();
            }
       
    }

    public void BindData()
    {
        DataTable Dt_ShopUser = OrderDimension.SelectRow(Convert.ToInt32(Request.QueryString["DimensionsId"]));
        if (Dt_ShopUser.Rows.Count > 0)
        {
            txtDimensionsName.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Dimensions"]);
            txtWidth.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Width"]);

            txtHeigth.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["height"]);
            txtPrice.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["Price"]);
            txtTime.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["DateDelivery"]);
            lblUnitPrice.Text = Function.GetNullString(Dt_ShopUser.Rows[0]["UnitPrice"]);  
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = OrderDimension.InsertRow(Convert.ToInt32(Request["Id"]), txtDimensionsName.Text, Convert.ToDouble(txtPrice.Text), Convert.ToInt32(txtTime.Text), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["DimensionsId"]), "Width", txtWidth.Text, "height", txtHeigth.Text });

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
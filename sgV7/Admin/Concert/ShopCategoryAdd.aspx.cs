using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing.Imaging;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_ShopCategoryAdd : System.Web.UI.Page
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
           
            if (Request.QueryString["Id"] != "0" && Request.QueryString["IsNew"] == "0")
                BindData();

        }
    }
    public void BindData()
    {
        DataTable Dt_Category = ShopCategory.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Category.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_Category.Rows[0]["Title"]);
            txtDescription.Text = Function.GetNullString(Dt_Category.Rows[0]["Description"]);
            chActive.Checked = Convert.ToBoolean(Dt_Category.Rows[0]["IsActive"]);
          

        }
    }
    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        try
        {

            string Id = "0";
            if (Request.QueryString["Id"] != "0" && Request.QueryString["IsNew"] == "1")

                Id = "0";
            else

                Id = Request.QueryString["Id"];

            DataRow Dr_Save = null;
            Dr_Save = ShopCategory.InsertRow(Convert.ToInt32(Request.QueryString["IdParent"]), txtTitle.Text, txtDescription.Text, Convert.ToInt32(Session["Admin"]),  chActive.Checked, new object[] { "Id", Id });

            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت رکورد با موفقیت انجام شد"), true);
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            return;
        }
    }
}
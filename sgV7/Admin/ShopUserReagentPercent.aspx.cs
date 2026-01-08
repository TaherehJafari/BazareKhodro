using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_ShopUserReagentPercent : System.Web.UI.Page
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
                    if (!Check(28))
                        Response.Redirect("NoAccess.aspx");


                }

            }
            if (Request["Id"] != null)
            {
                DataTable dt = Reagent.PercentSelectRow(Convert.ToInt32(Request["Id"]));

                if (dt.Rows.Count > 0)
                    txtReagentPercent.Text = dt.Rows[0]["ReagentPercent"].ToString();
                lblMSG.Text = "درصورتیکه مایلید درصدی که قبلا به این کاربر اختصاص داده اید حذف شود مقدار 0 وارد نمائید";
            }
        }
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
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            if (Request["Id"] != null)
            {
                DataRow Dr_Save = Reagent.UpdatePercent(txtReagentPercent.Text, Convert.ToInt32(Request["Id"]), Convert.ToInt32(Session["Admin"]), DateTime.Now);

                if (Dr_Save != null)
                {
                    if (Convert.ToBoolean(Dr_Save[0]))
                    {
                        //ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("Showalert('{0}')", "  ثبت رکورد با موفقیت انجام شده است"), true);
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                    }
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("Showalert('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("Showalert('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
    }
}
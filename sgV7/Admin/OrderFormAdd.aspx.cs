using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_OrderFormAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 72))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 72);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
                txtDescription.SettingsHtmlEditing.AllowFormElements = true;
            }
            if (Request.QueryString["Id"] != null)
                BindData();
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
    public void BindData()
    {
        DataTable Dt_OrderForm = OrderForm.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_OrderForm.Rows.Count > 0)
        {            
            txtTitle.Text = Function.GetNullString(Dt_OrderForm.Rows[0]["Title"]);
            chbIsAccess.Checked = Convert.ToBoolean(Dt_OrderForm.Rows[0]["IsAccess"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_OrderForm.Rows[0]["IsShow"]);
            chbIsShowIndex.Checked = Function.GetNotNullBooleanValue(Dt_OrderForm.Rows[0]["IsShowIndex"]);
            rdOrderType.SelectedValue = Function.GetNullString(Dt_OrderForm.Rows[0]["OrderType"]);
            txtDescription.Html = Function.GetNullString(Dt_OrderForm.Rows[0]["FormDescription"]);
        }
    }
           
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            DataRow Dr_Save = OrderForm.InsertRow(txtTitle.Text,chbIsShowIndex.Checked, ChbIsShow.Checked,chbIsAccess.Checked,Convert.ToInt16(rdOrderType.SelectedValue), Convert.ToInt32(Session["Admin"]), DateTime.Now, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]),"FormDescription",txtDescription.Html });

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
}
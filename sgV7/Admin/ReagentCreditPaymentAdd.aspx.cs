using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_ReagentCreditPaymentAdd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<script language='javascript'>window.parent.location='Login.aspx'</script>");
            if (!Page.ClientScript.IsClientScriptBlockRegistered(Page.GetType(), "redirect"))
                ClientScript.RegisterClientScriptBlock(Page.GetType(), "redirect", sb.ToString());
            return;
        }
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 50))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 50);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(47))
                        Response.Redirect("NoAccess.aspx");

                }
            }
            PageDrop();
            if (Request.QueryString["Id"] != "")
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
    public void PageDrop()
    {
        DataTable dt = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "TypeReagentPayment" });
        rblType.DataSource = dt;
        rblType.DataTextField = "Name";
        rblType.DataValueField = "Value";
        rblType.DataBind();
        rblType.SelectedValue = "1";
    }

    public void BindData()
    {
        DataTable Dt_Payment = ReagentPayment.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Payment.Rows.Count > 0)
        {
            txtDesc.Text = Function.GetNullString(Dt_Payment.Rows[0]["Description"]);
            txtPrice.Text = Function.GetNullString(Dt_Payment.Rows[0]["Price"]);
            rblType.SelectedValue = Function.GetNullString(Dt_Payment.Rows[0]["Type"]);
            txtDatePaymnt.Text = Function.GetNullString(Dt_Payment.Rows[0]["DatePaymnt"]);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            DataRow Dr_Save = ReagentPayment.InsertRow(Convert.ToInt64(txtPrice.Text), Convert.ToInt32(Request.QueryString["ReagentId"]), Convert.ToInt32(Session["Admin"]), DateTime.Now, (DateTime)Function.ConvertToMiladi(txtDatePaymnt.Text), Function.GetNullString(txtDesc.Text), Convert.ToInt16(rblType.SelectedValue), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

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
        else
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<script language='javascript'>window.parent.location='Login.aspx'</script>");
            if (!Page.ClientScript.IsClientScriptBlockRegistered(Page.GetType(), "redirect"))
                ClientScript.RegisterClientScriptBlock(Page.GetType(), "redirect", sb.ToString());
            return;
        }
    }
}
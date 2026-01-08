using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_TempOrderDelete : System.Web.UI.Page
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

    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            DataRow Dr_Delete = TempOrder.DeleteRowAdmin(new object[] { "StartDate", Function.GetNullString(txtStartDate.Text), "EndDate", Function.GetNullString(txtEndDate.Text) });

            string Message = "عملیات با موفقیت انجام شد";

            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                {
                    Message = "خطا : حذف انجام نشد";

                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("alert('{0}')", Message), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);

            }
        }
    }
}
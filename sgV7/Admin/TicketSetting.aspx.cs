using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_TicketSetting : System.Web.UI.Page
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
            try
            {
                BindDrp();
            }
            catch { }
           
            if (Request.QueryString["Id"] != "")
                BindData();
        }
    }

    public void BindDrp()
    {
        DataTable  ds = Portal.PublicTable.SelectTickList();
        //----------------
        DataTable dtTitle = Section.SelectActive();
        if (dtTitle.Rows.Count > 0)
        {
            drpTitle.DataSource = dtTitle;
            drpTitle.DataTextField = "Title";
            drpTitle.DataValueField = "Id";
            drpTitle.DataBind();
            Subject.Visible = true;
        }
        else
        {
            Subject.Visible = false;
        
        }
    }

    public void BindData()
    {
        DataTable Dt_Ticket = Portal.Ticket.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Ticket.Rows.Count > 0)
        {
            drpTitle.SelectedValue = Function.GetNullString(Dt_Ticket.Rows[0]["TitleId"]);
            txtKeyWord.Text = Function.GetNullString(Dt_Ticket.Rows[0]["KeyWord"]);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {      

        DataRow Dr_Save = Portal.Ticket.UpdateSection(Convert.ToInt32(Request.QueryString["Id"]),Function.GetIntegerValue(drpTitle.SelectedValue), txtKeyWord.Text);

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
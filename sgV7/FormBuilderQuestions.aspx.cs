using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class FormBuilderQuestions : System.Web.UI.Page
{
   
    protected void Page_Load(object sender, EventArgs e)
    {
      
        if (!IsPostBack)
        {
            if (Request.QueryString["Id"] != null)
            {
               
                BindRepeater();
            }
           

        }
    }
    protected void txtDescriprion_HtmlCorrecting(object sender, DevExpress.Web.ASPxHtmlEditor.HtmlCorrectingEventArgs e)
    {
        //e.Handled = false;
    }
    public void BindRepeater()
    {
        Module_FBRender Module_FBRender = (Module_FBRender)Page.LoadControl("~/Module/FBRender.ascx");
        Module_FBRender.IdForm = Int32.Parse(Request.QueryString["FBId"]);
        Module_FBRender.IdInfo = Int32.Parse(Request.QueryString["Id"]);
        Module_FBRender.EditableTextbox = false;
        Module_FBRender.CheckShowInBrief = true;
        Module_FBRender.DataBind();
        plcinfo.Controls.Add(Module_FBRender);
     
        rpQuestion.DataSource = FormBuilderQuestion.SelectAll(null, null, Int32.Parse(Request.QueryString["Id"]));
        rpQuestion.DataBind();



    }
    protected void Confirm_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = FormBuilderQuestion.InsertRow(Int32.Parse(Request.QueryString["Id"]), txtQuestion.Text, Int32.Parse(Session["UserId"].ToString().Split('~')[0]), 0);
        if (Dr_Save != null)
        {
            BindRepeater();
            txtQuestion.Text = "";
            //if (Convert.ToBoolean(Dr_Save[0]))
            //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            //else
            //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
}
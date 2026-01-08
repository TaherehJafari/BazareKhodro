using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;


public partial class UserControl_FormBuilderQuestions : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
       // if (!IsPostBack)
        //{
            if (IdForm != 0)
            {
               // Session["ola"] = null;
                BindRepeater();
            }


       // }
    }
    //protected void Confirm_PreRender(object sender, EventArgs e)
    //{
    //    Button btn = sender as Button;
    //    btn.Click += new EventHandler(Confirm_Click);
    //}
    protected void txtDescriprion_HtmlCorrecting(object sender, DevExpress.Web.ASPxHtmlEditor.HtmlCorrectingEventArgs e)
    {
        //e.Handled = false;
    }
    public void BindRepeater()
    {
        Module_FBRender Module_FBRender = (Module_FBRender)Page.LoadControl("~/Module/FBRender.ascx");
        Module_FBRender.IdForm = FBId;
        Module_FBRender.IdInfo = IdForm;
        Module_FBRender.EditableTextbox = false;
        Module_FBRender.CheckShowInBrief = true;
        Module_FBRender.DataBind();
        plcinfo.Controls.Clear();
        plcinfo.Controls.Add(Module_FBRender);
        rpQuestion.DataSource = FormBuilderQuestion.SelectAll(null, null, IdForm);
        rpQuestion.DataBind();



    }
    protected void Confirm_Click(object sender, EventArgs e)
    {

        DataRow Dr_Save = FormBuilderQuestion.InsertRow(IdForm, txtQuestion.Text, Int32.Parse(Session["UserId"].ToString().Split('~')[0]), 0);
        if (Dr_Save != null)
        {
            BindRepeater();
            txtQuestion.Text = "";
            Session["UserControl"] = null;
            //ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), "Pop", "alert(sss);", true);
            //if (Convert.ToBoolean(Dr_Save[0]))
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            UpdatePanel1.Update();
            //else
            //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
    public int IdForm { get; set; }
    public int FBId { get; set; }

    protected void rpQuestion_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (Session["UserId"] != null)
            {
                Label lblUser = (Label)e.Item.FindControl("lblUserId");

                if (lblUser.Text == Session["UserId"].ToString().Split('~')[0])
                    ((HtmlGenericControl)(e.Item.FindControl("divRoot"))).Attributes["class"] = "panel panel-info col-md-12 noPad";
                else
                    ((HtmlGenericControl)(e.Item.FindControl("divRoot"))).Attributes["class"] = "panel panel-success col-md-12 noPad";
            }

        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        string s = "";
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        string s = "";
    }
}
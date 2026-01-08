using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Collections.Generic;
using System.Linq;


public partial class Admin_Form_TypeSendAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 81))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 81);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            BindDrop(); 
            BindDropDefault();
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
    public void BindDrop()
    {

        drpForm.DataSource = FormBuilder.SelectAll((bool?)null, null);
        drpForm.DataTextField = "Title";
        drpForm.DataValueField = "Id";
        drpForm.DataBind();
        drpForm.Items.Insert(0, new ListItem("انتخاب کنید"));
    }
    public void BindDropDefault()
    {

        drptypeDefault.DataSource = TbPublic.SelectAll(null, null, null, null, "FormTypeSend", true);
        drptypeDefault.DataTextField = "Name";
        drptypeDefault.DataValueField = "Value";
        drptypeDefault.DataBind();
       // drptypeDefault.Items.Insert(0, new ListItem("انتخاب کنید"));
    }

    public void BindData()
    {
        DataTable Dt_Form_TypeSend = Form_TypeSend.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Form_TypeSend.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_Form_TypeSend.Rows[0]["Title"]);
            txtSmsText.Text= Function.GetNullString(Dt_Form_TypeSend.Rows[0]["SmsText"]);
            txtBodyEmail.Text= Function.GetNullString(Dt_Form_TypeSend.Rows[0]["BodyEmail"]); 
            txtSubjectEmail.Text= Function.GetNullString(Dt_Form_TypeSend.Rows[0]["SubjectEmail"]);
            chDefaultStatus.Checked=bool.Parse(Dt_Form_TypeSend.Rows[0]["IsDefaultStatus"].ToString());
            if (Function.GetNullString(Dt_Form_TypeSend.Rows[0]["FormBuilderId"]) != null)
                drpForm.SelectedValue = Function.GetNullString(Dt_Form_TypeSend.Rows[0]["FormBuilderId"]);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string title = txtTitle.Text;
        if (divdefault.Visible)
            title = drptypeDefault.SelectedItem.Text;

        int? value = null;
        if (drptypeDefault.SelectedValue != null)
            value =Int32.Parse(drptypeDefault.SelectedValue);
        DataRow Dr_Save = Form_TypeSend.InsertRow(title, Function.GetIntegerValue(drpForm.SelectedValue), txtSubjectEmail.Text, txtBodyEmail.Text, txtSmsText.Text,chDefaultStatus.Checked, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]),"Value", value });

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

    protected void rbType_SelectedIndexChanged(object sender, EventArgs e)
    {
        RadioButtonList rb = (RadioButtonList)sender;
        if (rb.Items[0].Selected)
        {
            divnew.Visible = false;
            divdefault.Visible = true;
        }
        else
        {
            divnew.Visible = true;
            divdefault.Visible = false;
        }
    }
}
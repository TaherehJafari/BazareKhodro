using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_FormBuilderAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 79))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 79);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            txtDescription.SettingsHtmlEditing.AllowFormElements = true;
            BindDrp();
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
    private void BindDrp()
    {
        DataTable dtLabelPlace = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword" , "FormBuilderLabelPlace" , "Value1", "1" });
        drpLabelPlace.DataSource = dtLabelPlace;
        drpLabelPlace.DataTextField = "Name";
        drpLabelPlace.DataValueField = "Value";
        drpLabelPlace.DataBind();
        drpLabelPlace.SelectedIndex = 0;

        DataTable dtDescPlace = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword" , "FormBuilderDescPlace" , "Value1", "1" });
        drpDescPlace.DataSource = dtDescPlace;
        drpDescPlace.DataTextField = "Name";
        drpDescPlace.DataValueField = "Value";
        drpDescPlace.DataBind();
        drpDescPlace.SelectedIndex = 0;


        DataTable dtRepeatColum = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "FormBuilderRepeatColumn", "Value1", "1" });
        ChbRepeatColumn.DataSource = dtRepeatColum;
        ChbRepeatColumn.DataTextField = "Name";
        ChbRepeatColumn.DataValueField = "Value";
        ChbRepeatColumn.DataBind();
        ChbRepeatColumn.SelectedIndex = 0;
    }

    public void BindData()
    {
        DataTable Dt_OrderForm = FormBuilder.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_OrderForm.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_OrderForm.Rows[0]["Title"]);
            txtDescription.Html = Function.GetNullString(Dt_OrderForm.Rows[0]["Description"]);
            txtClassNam.Text = Function.GetNullString(Dt_OrderForm.Rows[0]["Class"]);
            txtStyle.Text = Function.GetNullString(Dt_OrderForm.Rows[0]["Style"]);

            ChbRepeatColumn.SelectedValue = Function.GetNullString(Dt_OrderForm.Rows[0]["RepeatColumn"]);
            chquestion.Checked= Convert.ToBoolean(Dt_OrderForm.Rows[0]["IsQuestionForm"]);
            chbIsAccess.Checked = Convert.ToBoolean(Dt_OrderForm.Rows[0]["IsAccess"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_OrderForm.Rows[0]["IsShow"]);
            chbIsShowIndex.Checked = Function.GetNotNullBooleanValue(Dt_OrderForm.Rows[0]["IsShowIndex"]);
            chIsEditable.Checked = Function.GetNotNullBooleanValue(Dt_OrderForm.Rows[0]["Editable"]);

            drpDescPlace.SelectedValue = Function.GetNullString(Dt_OrderForm.Rows[0]["DescPlace"]);
            drpLabelPlace.SelectedValue = Function.GetNullString(Dt_OrderForm.Rows[0]["LabelPlace"]);

            
            txtStartDate.Text = Function.GetNullString(Dt_OrderForm.Rows[0]["SDate"]);
            txtEndDate.Text = Function.GetNullString(Dt_OrderForm.Rows[0]["EDate"]);
            txtStartTime.Text = Function.GetNullString(Dt_OrderForm.Rows[0]["StartTime"]);
            txtEndTime.Text = Function.GetNullString(Dt_OrderForm.Rows[0]["EndTime"]);
            rdType.SelectedValue = Function.GetNullString(Dt_OrderForm.Rows[0]["FormType"]);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {

            if(Convert.ToInt32(rdType.SelectedValue)==3 && chbIsAccess.Checked==false)
            { 
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  در صورتی که فرم از نوع سفارش باشد حتما باید  نمایش کاربران عضو فعال باشد"), true);
                return ;
            }


            DateTime? StartDate = txtStartDate.Text.Replace(" ","") != "" ? Function.ConvertToMiladi(txtStartDate.Text) : (DateTime?)null;
            DateTime? EndDate = txtEndDate.Text.Replace(" ", "") != "" ? Function.ConvertToMiladi(txtEndDate.Text) : (DateTime?)null;

            DataRow Dr_Save = FormBuilder.InsertRow(txtTitle.Text, txtDescription.Html, Convert.ToInt16(drpLabelPlace.SelectedValue), Convert.ToInt16(drpDescPlace.SelectedValue), txtClassNam.Text, ChbIsShow.Checked, Function.GetInteger16Value(ChbRepeatColumn.SelectedValue), chbIsAccess.Checked, chIsEditable.Checked, chbIsShowIndex.Checked, Convert.ToInt32(Session["Admin"]), DateTime.Now, Convert.ToInt16(rdType.SelectedValue),chquestion.Checked, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "Style", Function.GetNullString(txtStyle.Text), "StartDate", StartDate, "EndDate", EndDate, "StartTime", Function.GetNullString(txtStartTime.Text), "EndTime", Function.GetNullString(txtEndTime.Text), "ShowFormClient", ChbShowClient.Checked });
           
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
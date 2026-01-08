using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_FormBuilderOutput : System.Web.UI.Page
{
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            return false;
        }
        else
            return true;
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!ChecKUser())
        //  return;
        if (!IsPostBack)
        {
            txtDescroption.SettingsHtmlEditing.AllowFormElements = true;
            if (Convert.ToInt16(Request.QueryString["Type"]) == 2)//فرم فقط از نوع خرید
            {
                DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "ShowPriceForm" });
                rdPrice.DataSource = dtPosition;
                rdPrice.DataTextField = "Name";
                rdPrice.DataValueField = "Value";
                rdPrice.DataBind();
                rdPrice.SelectedIndex = 0;
                ShowPrice.Visible = true;

            }
            BindDrp();
            BindData();
        }
        if (Request.QueryString["Form"] != null)
        {
            btnback.PostBackUrl = "~/Admin/FormBuilder.aspx";
            btnFields.PostBackUrl = "~/Admin/FormBuilderFields.aspx?Form=" + Request["Form"];
        }
    }

    private void BindDrp()
    {
        int FormID = Convert.ToInt32(Request["Form"]);
        DataTable dt = FormBuilderOutput.selectOneType(FormID, 24);//mobile
        if (dt.Rows.Count > 0)
        {
            drpSendMob.DataTextField = "Label";
            drpSendMob.DataValueField = "Id";
            drpSendMob.DataSource = dt;
            drpSendMob.DataBind();
            //StepStatus
            drpStepStatusSendMob.DataTextField = "Label";
            drpStepStatusSendMob.DataValueField = "Id";
            drpStepStatusSendMob.DataSource = dt;
            drpStepStatusSendMob.DataBind();
            //Factor
            drpFactorSendMob.DataTextField = "Label";
            drpFactorSendMob.DataValueField = "Id";
            drpFactorSendMob.DataSource = dt;
            drpFactorSendMob.DataBind();
        }
        dt = FormBuilderOutput.selectOneType(FormID, 23);//email
        if (dt.Rows.Count > 0)
        {
            drpSendEmail.DataTextField = "Label";
            drpSendEmail.DataValueField = "Id";
            drpSendEmail.DataSource = dt;
            drpSendEmail.DataBind();
            //StepStatus
            drpStepStatusSendEmail.DataTextField = "Label";
            drpStepStatusSendEmail.DataValueField = "Id";
            drpStepStatusSendEmail.DataSource = dt;
            drpStepStatusSendEmail.DataBind();
            //Factor
            drpFactorSendEmail.DataTextField = "Label";
            drpFactorSendEmail.DataValueField = "Id";
            drpFactorSendEmail.DataSource = dt;
            drpFactorSendEmail.DataBind();
        }
    }

    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\FileUpload\FormBuilder\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\FileUpload\FormBuilder\" + hfImagename.Value));
        }

        hfImagename.Value = "";
        FormBuilderOutput.DeleteImage(Convert.ToInt32(Request.QueryString["Id"]));
        Image.ImageUrl = "";
        btnDeleteImage.Visible = false;
    }

    public void BindData()
    {
        DataTable Dt_FormBuilderOutput = FormBuilderOutput.SelectRow(Convert.ToInt32(Request.QueryString["Form"]));
        if (Dt_FormBuilderOutput.Rows.Count > 0)
        {
            txtText.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["Title"]);
            if (Dt_FormBuilderOutput.Rows[0]["FileName"] != DBNull.Value)
            {
                //hfImagename.Value = Dt_FormBuilderOutput.Rows[0]["FileName"].ToString();
                Image.ImageUrl = "~/Upload/FileUpload/FormBuilder//" + Dt_FormBuilderOutput.Rows[0]["FileName"].ToString();
                hfImagename.Value = Dt_FormBuilderOutput.Rows[0]["FileName"].ToString();
                Image.Visible = true;
                btnDeleteImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                Image.Visible = false;
            }
            ChMsgShow.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsMsgShow"]);
            txtMsgText.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["MsgShowText"]);
            chSendSms.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsSendSms"]);
            drpSendMob.SelectedValue = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["MobileFieldId"]);
            txtSendSmsText.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["SendSmsText"]);
            chSendEmail.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsSendEmail"]);
            drpSendEmail.SelectedValue = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["EmailFieldId"]);
            txtSendEmailSubject.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["SendEmailSubject"]);
            txtSendEmailText.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["SendEmailText"]);
            //تنظیمات تغییر مراحل انجام کار
            chStepStatusSendSms.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsStepStatusSendSms"]);
            drpStepStatusSendMob.SelectedValue = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["StepStatusMobileFieldId"]);
            txtStepStatusSendSmsText.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["StepStatusSendSmsText"]);
            chStepStatusSendEmail.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsStepStatusSendEmail"]);
            drpStepStatusSendEmail.SelectedValue = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["StepStatusEmailFieldId"]);
            txtStepStatusSendEmailSubject.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["StepStatusSendEmailSubject"]);
            txtStepStatusSendEmailText.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["StepStatusSendEmailText"]);
            //تنظیمات ارسال فاکتور
            chFactorSendSms.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsFactorSendSms"]);
            drpFactorSendMob.SelectedValue = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["FactorMobileFieldId"]);
            txtFactorSendSmsText.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["FactorSendSmsText"]);
            chFactorSendEmail.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsFactorSendEmail"]);
            drpFactorSendEmail.SelectedValue = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["FactorEmailFieldId"]);
            txtFactorSendEmailSubject.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["FactorSendEmailSubject"]);
            txtFactorSendEmailText.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["FactorSendEmailText"]);
            //



            txtDescroption.Html = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["PaymentText"]);




            chSendEmailAdmin.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsSendEmailAdmin"]);
            txtEmailAdmin.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["EmailsAdmin"]);
            txtSendEmailSubjectAmin.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["EmailSubjectAmin"]);
            txtSendEmailTextAmin.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["EmailTextAmin"]);
            chSendSmsAdmin.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsSendSmsAdmin"]);
            txtMobilesAdmin.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["MobilesAdmin"]);
            txtSendSmsTextAmin.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["SmsTextAmin"]);
            chSendUrl.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsSendUrl"]);
            txtUrl.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["Url"]);
            ChTrackingCod.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsTrackingCod"]);
            txtPrefix.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["PrefixText"]);
            rbType.SelectedValue = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["CodType"]);
            txtCountChar.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["codCharCount"]);
            chErrMsgShow.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsErrMsgShow"]);
            txtErrMsgShow.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["ErrMsgShow"]);
            chErrEmail.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsErrEmail"]);
            txtErrEmail.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["ErrEmails"]);
            txtErrEmailTitle.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["ErrEmailTitle"]);
            txtErrEmailText.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["ErrEmailText"]);
            chErrSmsAdmin.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsErrSmsAdmin"]);
            txtErrSmsMob.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["ErrSmsMob"]);
            txtErrSmsText.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["ErrSmsText"]);
            chErrUrl.Checked = Function.GetNotNullBooleanValue(Dt_FormBuilderOutput.Rows[0]["IsErrUrl"]);
            txtErrUrl.Text = Function.GetNullString(Dt_FormBuilderOutput.Rows[0]["ErrUrl"]);
            rdPrice.SelectedValue = Dt_FormBuilderOutput.Rows[0]["ShowPrice"].ToString();

        }
    }
    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        string Filenam = "";
        if (flpBackground.HasFile)
        {
            string time = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.DayOfYear.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
            Filenam = time + flpBackground.PostedFile.FileName;

            string directory = Server.MapPath(@"~\Upload\FileUpload\FormBuilder\\");

            flpBackground.SaveAs(directory + Filenam);
        }

        DataRow Dr_Save = FormBuilderOutput.InsertRow(chStepStatusSendSms.Checked, Function.GetIntegerValue(drpStepStatusSendMob.SelectedValue), txtStepStatusSendSmsText.Text, chStepStatusSendEmail.Checked, Function.GetIntegerValue(drpStepStatusSendEmail.SelectedValue), txtStepStatusSendEmailSubject.Text, txtStepStatusSendEmailText.Text, chFactorSendSms.Checked, Function.GetIntegerValue(drpFactorSendMob.SelectedValue), txtFactorSendSmsText.Text, chFactorSendEmail.Checked, Function.GetIntegerValue(drpFactorSendEmail.SelectedValue), txtFactorSendEmailSubject.Text, txtFactorSendEmailText.Text, Function.GetIntegerValue(Request.QueryString["Form"]), txtText.Text, Function.GetNullString(Filenam), ChMsgShow.Checked, txtMsgText.Text, chSendSms.Checked, Function.GetIntegerValue(drpSendMob.SelectedValue), txtSendSmsText.Text, chSendEmail.Checked, Function.GetIntegerValue(drpSendEmail.SelectedValue), txtSendEmailSubject.Text, txtSendEmailText.Text, chSendEmailAdmin.Checked, txtEmailAdmin.Text, txtSendEmailSubjectAmin.Text, txtSendEmailTextAmin.Text, chSendSmsAdmin.Checked, txtMobilesAdmin.Text, txtSendSmsTextAmin.Text, chSendUrl.Checked, txtUrl.Text, ChTrackingCod.Checked, txtPrefix.Text, Function.GetInteger16Value(rbType.SelectedValue), Function.GetInteger16Value(txtCountChar.Text), chErrMsgShow.Checked, txtErrMsgShow.Text, chErrEmail.Checked, txtErrEmail.Text, txtErrEmailTitle.Text, txtErrEmailText.Text, chErrSmsAdmin.Checked, txtErrSmsMob.Text, txtErrSmsText.Text, chErrUrl.Checked, txtErrUrl.Text,Function.GetInteger16Value( rdPrice.SelectedValue),txtDescroption.Html, new object[] { });

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')", "  اطلاعات با موفقیت ثبت شد"), true);
                BindData();
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
}
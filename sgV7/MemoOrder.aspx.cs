using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MemoOrder : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        //if (Session["UserId"] != null && Session["UserId"].ToString() != string.Empty)
        //{
        //    if (Request["PId"] != null && Request["PId"].ToString() != string.Empty)
        //    {
        //        if (Wizard1.ActiveStep == WizardStep1 || Wizard1.ActiveStep == WizardStep2)
        //            Wizard1.MoveTo(this.WizardStep3);
        //    }
        //    else if (Wizard1.ActiveStep == WizardStep1)
        //    {
        //        Wizard1.MoveTo(this.WizardStep2);
        //    }
        //}
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.Cookies["RefererBackCookie"] != null)
                Response.Cookies["RefererBackCookie"].Expires = DateTime.Now.AddDays(-1);
            ucRegistration.SuccessRedirect = false;
            DataTable dt = MemoPackageTemplate.SelectAll(null, null, new object[] { "IsActive", true });
            lblPackage.Text = dt.Rows[0]["PTemplate"].ToString();
        }
        Wizard1.PreRender += new EventHandler(Wizard1_PreRender);
    }
    protected string GetClassForWizardStep(object wizardStep)
    {
        WizardStep step = wizardStep as WizardStep;
        if (step == null)
        {
            return "";
        }
        int stepIndex = Wizard1.WizardSteps.IndexOf(step);

        if (stepIndex < Wizard1.ActiveStepIndex)
        {
            return "prevStep";
        }
        else if (stepIndex > Wizard1.ActiveStepIndex)
        {
            return "nextStep";
        }
        else
        {
            return "currentStep";
        }
    }
    public static string SplitMoney(string Money)
    {
        string Value = "";
        string[] splitedMoney = Money.Split('.');
        while (splitedMoney[0].Length > 3)
        {
            Value = splitedMoney[0].Substring(splitedMoney[0].Length - 3, 3) + Value;
            Value = ',' + Value;

            splitedMoney[0] = splitedMoney[0].Substring(0, splitedMoney[0].Length - 3);
        }
        if (splitedMoney[0].Length != 0)
        {
            Value = splitedMoney[0] + Value;
            if (splitedMoney.Length > 1 && splitedMoney[1] != null && splitedMoney[1] != string.Empty)
                Value = Value + "." + splitedMoney[1];
        }
        return Value;
    }
    protected void Wizard1_ActiveStepChanged(object sender, EventArgs e)
    {
        if (Session["UserId"] != null && Session["UserId"].ToString() != string.Empty)
        {
            //if (Request["PId"] != null && Request["PId"].ToString() != string.Empty)
            //{
            //    if (Wizard1.ActiveStep == WizardStep1 || Wizard1.ActiveStep == WizardStep2)
            //        Wizard1.MoveTo(this.WizardStep3);
            //}else 
            if (Wizard1.ActiveStep == WizardStep1)
            {
                Wizard1.MoveTo(this.WizardStep2);
            }
            else if (Wizard1.ActiveStep == WizardStep3)
            {
            }
        }
        else
            Wizard1.MoveTo(this.WizardStep1);
    }
    protected void Wizard1_NextButtonClick(object sender, WizardNavigationEventArgs e)
    {
        try
        {
            switch (e.NextStepIndex)
            {
                case 3:
                    lblDate.Text = Function.ConvertToShamsi(DateTime.Now);
                    lblTime.Text = DateTime.Now.ToString("HH:mm");
                    lblName.Text = txtName.Text;
                    break;
            }
        }
        catch (Exception ex)
        {
            e.Cancel = true;
        }
    }
    protected void Wizard1_FinishButtonClick(object sender, WizardNavigationEventArgs e)
    {

    }
    protected void Wizard1_PreviousButtonClick(object sender, WizardNavigationEventArgs e)
    {
        try
        {
            switch (e.CurrentStepIndex)
            {
                case 2:
                    if (Session["UserId"] != null && Session["UserId"].ToString() != string.Empty)
                        Wizard1.MoveTo(this.WizardStep2);
                    break;
            }
        }
        catch (Exception ex)
        {
            e.Cancel = true;
        }
    }
    protected void Wizard1_PreRender(object sender, EventArgs e)
    {
        Repeater SideBarList = Wizard1.FindControl("HeaderContainer").FindControl("SideBarList") as Repeater;
        SideBarList.DataSource = Wizard1.WizardSteps;
        SideBarList.DataBind();
        if (Session["UserId"] != null && Session["UserId"].ToString() != string.Empty)
        {
            if (Request["PId"] != null && Request["PId"].ToString() != string.Empty)
            {
                if (Wizard1.ActiveStep == WizardStep1 || Wizard1.ActiveStep == WizardStep2)
                    Wizard1.MoveTo(this.WizardStep3);
            }
            else if (Wizard1.ActiveStep == WizardStep1)
            {
                Wizard1.MoveTo(this.WizardStep2);
                Button nextButton = ((Button)Wizard1.FindControl("StepNavigationTemplateContainerID").FindControl("btnWizardNext1"));
                nextButton.Visible = false;
            }
            else if (Wizard1.ActiveStep == WizardStep2)
            {
                Button nextButton = ((Button)Wizard1.FindControl("StepNavigationTemplateContainerID").FindControl("btnWizardNext1"));
                nextButton.Visible = false;
            }
        }
    }
}
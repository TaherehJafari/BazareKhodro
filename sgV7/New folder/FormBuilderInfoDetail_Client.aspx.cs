using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class FormBuilderInfoDetail_Client : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        try
        {
            BindForm(true);
        }
        catch
        {
        }
    }
    protected void grdOrderPayment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DropDownList drpStatus = (DropDownList)row.FindControl("drpStatus");
            TextBox txtDesc = (TextBox)row.FindControl("txtDescription");

            DataRow Dr_Save = Form_Payment.Update(Convert.ToInt32(grdOrderPayment.DataKeys[row.RowIndex].Value), txtDesc.Text, Convert.ToInt16(drpStatus.SelectedValue));

            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                {

                    string myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" id=\"EventScriptBlock\">\n";
                    myScript += "alert('ثبت با موفقیت انجام شد');";
                    myScript += "\n\n </script>";
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "myKey", myScript, false);

                    if (drpStatus.SelectedValue == "1")//اگر یکی از پرداخت ها تائید شده بقیه هم غیر قعال
                    {
                        for (int i = 0; i < grdOrderPayment.Rows.Count; i++)
                        {
                            DropDownList drpStatuses = (DropDownList)grdOrderPayment.Rows[i].FindControl("drpStatus");
                            ImageButton btnEdit = (ImageButton)grdOrderPayment.Rows[i].FindControl("btnEdit");

                            drpStatuses.Enabled = false;
                            btnEdit.Enabled = false;
                        }
                    }
                }
            }
        }
    }

    protected void grdOrderPayment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList drpStatus = (DropDownList)e.Row.FindControl("drpStatus");
            drpStatus.DataSource = TbPublic.SelectAll(null, null, null, null, "TypePaymentorder", true);
            drpStatus.DataTextField = "Name";
            drpStatus.DataValueField = "Value";
            drpStatus.DataBind();

            drpStatus.SelectedValue = DataBinder.Eval(e.Row.DataItem, "PStatus").ToString();
            if (drpStatus.SelectedValue == "1")//اگر یکی از پرداخت ها تائید شده بقیه هم غیر قعال
            {
                ViewState["PayStatus"] = "1";
                //drpStatus.Enabled = false;
            }
        }
    }
    private void BindForm(bool IsShowIndex)
    {
        if (Request.QueryString["IdParent"] != null)
            hfFormId.Value = Request.QueryString["IdParent"].ToString();
       // if (Convert.ToInt32(Request.QueryString["Type"]) == 2 || Convert.ToInt32(Request.QueryString["Type"]) == 3)
      // {
            pnlPayment.Visible = true;
          //if (!IsPostBack)
            //{
                //بررسی شود
                //grdOrderPayment.DataSource = Form_Payment.SelectRow(Convert.ToInt32(Request.QueryString["Id"]), 1);
                grdOrderPayment.DataSource = Form_Payment.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
                grdOrderPayment.DataBind();
                drpTypeSend.DataSource = Form_TypeSend.SelectAll(Convert.ToInt32(Request.QueryString["IdParent"]));
                drpTypeSend.DataTextField = "Title";
                drpTypeSend.DataValueField = "Value";
                drpTypeSend.DataBind();
                drpTypeSend.Items.Insert(0, new ListItem("انتخاب کنید", ""));
            //}
        //}
        DataTable dtForm = FormBuilder.SelectData(Function.GetIntegerValue(hfFormId.Value), IsShowIndex);

        if (dtForm.Rows.Count > 0)
        {
            DateTime NowDate = DateTime.Now;
            PersianCalendar _PersianCalendar = new PersianCalendar();

            string Now = string.Format("{0}/{1}/{2}", _PersianCalendar.GetYear(NowDate).ToString("0000"), _PersianCalendar.GetMonth(NowDate).ToString("00"), _PersianCalendar.GetDayOfMonth(NowDate).ToString("00")) + "-" +
            string.Format("{0}:{1}:{2}", _PersianCalendar.GetHour(NowDate).ToString("00"), _PersianCalendar.GetMinute(NowDate).ToString("00"), _PersianCalendar.GetSecond(NowDate).ToString("00"));

            string StartTime = dtForm.Rows[0]["StartTime"].ToString();
            string StartDate = dtForm.Rows[0]["SDate"].ToString().Trim();
            string EndTime = dtForm.Rows[0]["EndTime"].ToString();
            string EndDate = dtForm.Rows[0]["EDate"].ToString().Trim();


            if (!string.IsNullOrEmpty(StartDate) && Now.CompareTo(StartDate + "-" + StartTime) < 0)
            {

                dvFormTimeInfo.InnerHtml = string.Format(Resources.Resource.ActiveForm, dtForm.Rows[0]["Title"].ToString(), StartDate, (StartTime != "" ? Resources.Resource.Hours + StartTime : ""));
                dvFormInfo.Visible = false;
                dvFormTimeInfo.Visible = true;
                return;
            }
            else if (!string.IsNullOrEmpty(EndDate) && Now.CompareTo(EndDate + "-" + EndTime) > 0)
            {
                dvFormTimeInfo.InnerHtml = string.Format(Resources.Resource.DeActiveForm, dtForm.Rows[0]["Title"].ToString(), EndDate, (EndTime != "" ? Resources.Resource.Hours + EndTime : ""));
                dvFormInfo.Visible = false;
                dvFormTimeInfo.Visible = true;
                return;
            }
            else
            {
                hfFormId.Value = dtForm.Rows[0]["Id"].ToString();
                // DataTable dtForm = FormBuilder.SelectRow(Convert.ToInt32(hfFormId.Value));
                dvForm.Visible = false;
                //if (Convert.ToBoolean(dtForm.Rows[0]["IsShow"]))
                //{                 
                //dvForm.Attributes.Add("class", "FB-Form " + dtForm.Rows[0]["Class"].ToString());
                dvForm.Attributes.Add("Style", dtForm.Rows[0]["Style"].ToString());
                //dvForm.Style.Add("width", dtForm.Rows[0]["Width"].ToString() + "px !important;");
                hfLabelPlace.Value = dtForm.Rows[0]["LabelPlace"].ToString();
                hfDescPlace.Value = dtForm.Rows[0]["DescPlace"].ToString();

                LblFormTitle.Text = dtForm.Rows[0]["Title"].ToString();
                this.Page.MetaDescription = dtForm.Rows[0]["Description"].ToString();
                this.Page.MetaKeywords = dtForm.Rows[0]["Title"].ToString();

                this.Page.Title = dtForm.Rows[0]["Title"].ToString();
                lblFormDesc.InnerHtml = dtForm.Rows[0]["Description"].ToString();
                dvForm.Visible = true;

                DataSet dtFields = FormBuilder.SelectFields(Convert.ToInt32(hfFormId.Value), null);
                if (dtFields.Tables.Count > 1)
                {
                    if (dtFields.Tables[0].Rows.Count > 0)
                        dvFields = BindFields(Convert.ToInt32(hfFormId.Value), dtFields.Tables[0], dvFields, "0", dtFields.Tables[1]);
                }
                //}
                //else
                //{
                //    lblmsg.Text = Resources.Resource.RegisterForm;
                //}

                //برای همه پنلهای موجود در صفحه مقدار اولیه برای نماییشان باید پیدا بشه
            }
            DataTable dt = FormBuilderInfo.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
            if (dt.Rows.Count > 0)
            {
                drpTypeSend.SelectedValue = dt.Rows[0]["Form_TypeSendId"].ToString();
            }
            if (dt.Rows[0]["Form_TypeSendId"].ToString() == "9")//فرم تایید شده بود
            {
                drpTypeSend.Enabled = false;
            }
        }
    }

    private HtmlGenericControl BindFields(int FormId, DataTable Maindt, HtmlGenericControl dvForm, string ParentId, DataTable Parent)
    {
        DataTable dt = Maindt.Select("ParentId = " + ParentId).CopyToDataTable();
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                string Type = dr["Type"].ToString();
                string[] textBoxArray = { "10", "11", "19", "21", "22", "23", "24", "26", "28" };
                string[] MultiSelect = { "12", "14", "13", "15" };
                // string[] OneSelect = { "13", "15" };
                HtmlGenericControl Div = new HtmlGenericControl();
                if (Type == "17")//group
                {
                    DataTable dtGroup = Maindt.Select("ParentId = " + dr["Id"].ToString()).CopyToDataTable();

                    if (dtGroup.Rows.Count > 0)
                    {
                        Panel pnl = new Panel();
                        pnl.Attributes.Add("style", dr["style"].ToString());
                        pnl.Attributes.Add("class", "FB-pnl " + dr["class"].ToString());
                        pnl.GroupingText = dr["Label"].ToString();
                        pnl.ID = "pnl-" + dr["ComponentId"].ToString();

                        if (!Convert.ToBoolean(dr["IsHidden"]))
                            pnl.Visible = false;
                        //pnl.Style.Add("display", "none");

                        HtmlGenericControl DvPanel = new HtmlGenericControl();
                        DvPanel = BindFields(FormId, Maindt, DvPanel, dr["Id"].ToString(), Parent);
                        pnl.Controls.Add(DvPanel);
                        dvForm.Controls.Add(pnl);
                    }
                }
                else
                {
                    DataTable drDATA = null;
                    if (Request["id"] != "")
                        drDATA = FormBuilderInfo.SelectData(Convert.ToInt32(Request["id"]));
                    if (Array.IndexOf(textBoxArray, Type) > -1)
                        Div = BindTextBox(dr, Parent, drDATA);
                    else if (Array.IndexOf(MultiSelect, Type) > -1)
                        Div = BindMultiSelect(dr, null, null, Parent, drDATA);
                    else
                        Div = BindOtherType(dr, Parent, drDATA);

                    dvForm.Controls.Add(Div);
                    //if (Request["id"] != "" && drDATA != null)
                    //{
                    //    BindMultiSelectChanges(null, dvFields);
                    //}
                }
            }
        }
        return dvForm;
    }

    private void BindMultiSelectChanges(WebControl DivSearch, HtmlGenericControl dv)
    {
        if (DivSearch != null)
        {
            foreach (Control c in DivSearch.Controls)
            {
                if (c.GetType() == typeof(Panel))
                {
                    BindMultiSelectChanges((Panel)c, null);
                }
                else if (c.GetType() == typeof(HtmlGenericControl))
                    BindMultiSelectChanges(null, (HtmlGenericControl)c);
            }
        }
        else
        {
            foreach (Control c in dv.Controls)
            {
                if (c.GetType() == typeof(Panel))
                {
                    BindMultiSelectChanges((Panel)c, null);
                }
                else if (c.GetType() == typeof(HtmlGenericControl))
                    BindMultiSelectChanges(null, (HtmlGenericControl)c);

                else if (c.GetType() == typeof(DropDownList))
                {
                    DropDownList component = (DropDownList)c;
                    Value_SelectedIndexChanged(component, null);
                }
                else if (c.GetType() == typeof(RadioButtonList))
                {
                    RadioButtonList component = (RadioButtonList)c;
                    Value_SelectedIndexChanged(component, null);
                }
                else if (c.GetType() == typeof(ListBox))
                {
                    ListBox component = (ListBox)c;
                    string value = "";
                    foreach (ListItem li in component.Items)
                    {
                        if (li.Selected)
                            Value_SelectedIndexChanged(component, null);
                    }
                }
                else if (c.GetType() == typeof(CheckBoxList))
                {
                    CheckBoxList component = (CheckBoxList)c;
                    string value = "";
                    foreach (ListItem li in component.Items)
                    {
                        if (li.Selected)
                            Value_SelectedIndexChanged(component, null);
                    }
                }

            }
        }

    }


    public void BindDependency(HiddenField hfDataDependence, HiddenField hfShowDependence, string SelectedValue)
    {
        DataTable drDATA = null;
        if (Request["id"] != "")
            drDATA = FormBuilderInfo.SelectData(Convert.ToInt32(Request["id"]));
        if (hfDataDependence != null)
        {
            string[] arrayDependence = hfDataDependence.Value.Split(',');//وابستگی داده ای کامپوننت ب مقادیر مولتی

            for (int i = 0; i < arrayDependence.Length; i++)
            {
                if (arrayDependence[i] != "")
                {
                    DropDownList DropDownList = new DropDownList();
                    HtmlGenericControl dvContainer = (HtmlGenericControl)dvFields.FindControl("Dv-" + arrayDependence[i]);
                    if (dvContainer != null)
                    {
                        dvContainer.Visible = true;
                        DropDownList = (DropDownList)dvContainer.FindControl(arrayDependence[i]);
                    }
                    DataTable dt = FormBuilderFields.DetailValuesForm_SelectAll(147, Function.GetIntegerValue(hfFormId.Value), SelectedValue);
                    if (dt.Rows.Count > 0)
                    {
                        DropDownList.SelectedValue = null;
                        DropDownList.DataSource = dt;
                        DropDownList.DataTextField = "ValueName";
                        DropDownList.DataValueField = "Id";
                        DropDownList.DataBind();
                        string PlaceHolder = Resources.Resource.Select;
                        DropDownList.Items.Insert(0, new ListItem(PlaceHolder, ""));
                    }
                }
            }
        }
        //if (hfShowDependence != null)
        //{
        //    string[] arrayShowDependence = hfShowDependence.Value.Split(',');//وابستگی نمایشی گروهها ب مقادیر مولتی
        //    Panel pnl1 = new Panel();
        //    for (int i = 0; i < arrayShowDependence.Length; i++)
        //    {
        //        if (arrayShowDependence[i] != "")
        //        {
        //            foreach (Control c in dvFields.Controls)
        //            {
        //                DataTable dt = FormBuilderFields.GroupStatus_select(arrayShowDependence[i], Function.GetIntegerValue(hfFormId.Value), Function.GetIntegerValue(SelectedValue));

        //                if (c.GetType() == typeof(Panel))
        //                {
        //                    Panel pnl = (Panel)c;
        //                    if (c.ID != "pnl-" + arrayShowDependence[i])
        //                    {
        //                        pnl = SearchPanel(arrayShowDependence[i], (Panel)c, null);
        //                    }

        //                    if (dt.Rows.Count > 0 && pnl.ID != null)
        //                        if (Convert.ToBoolean(dt.Rows[0]["ValueName"]))
        //                            pnl.Visible = true;
        //                        // pnl.Style.Add("display", "block");
        //                        else
        //                            pnl.Visible = false;
        //                    // pnl.Style.Add("display", "none");
        //                }
        //            }
        //        }
        //    }
        //}
    }


    public void bindDependence(Control Con, DataTable dt)
    {
        DataRow[] dr = dt.Select("ParentComponetId='" + Con.ID + "'");
        string SelectValue = "";

        if (Con.GetType() == typeof(DropDownList))
            SelectValue = ((DropDownList)Con).SelectedValue;

        if (Con.GetType() == typeof(ListBox))
            SelectValue = ((ListBox)Con).SelectedValue;


        if (Con.GetType() == typeof(CheckBoxList))
            SelectValue = ((CheckBoxList)Con).SelectedValue;


        if (Con.GetType() == typeof(RadioButtonList))
            SelectValue = ((RadioButtonList)Con).SelectedValue;
        if (dr.Count() > 0)
        {

            for (int i = 0; i < dr.Count(); i++)
            {
                Control cn = (Control)dvFormInfo.FindControl(dr[i]["ComponentId"].ToString());

                if (cn == null)
                    continue;

                if (cn.GetType() == typeof(DropDownList))
                {
                    DropDownList dp = (DropDownList)cn;

                    DataTable dtdep = FormBuilderFields.DetailValuesForm_SelectAll(Convert.ToInt32(dr[i]["Id"]), Function.GetIntegerValue(hfFormId.Value), SelectValue);

                    if (dtdep.Rows.Count > 0)
                    {
                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["ComponentId"].ToString());
                        div.Visible = true;
                        dp.SelectedValue = "";
                        dp.DataSource = null;
                        dp.DataBind();
                        dp.DataTextField = "ValueName";
                        dp.DataValueField = "Id";
                        dp.DataSource = dtdep;
                        dp.DataBind();
                        string PlaceHolder = Resources.Resource.Select;
                        dp.Items.Insert(0, new ListItem(PlaceHolder, ""));
                        dp.SelectedValue = "";
                    }
                    else
                    {
                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["ComponentId"].ToString());
                        div.Visible = false;
                    }
                }

                if (cn.GetType() == typeof(ListBox))
                {
                    ListBox List = (ListBox)cn;

                    DataTable dtdep = FormBuilderFields.DetailValuesForm_SelectAll(Convert.ToInt32(dr[i]["Id"]), Function.GetIntegerValue(hfFormId.Value), SelectValue);

                    if (dtdep.Rows.Count > 0)
                    {
                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["ComponentId"].ToString());
                        div.Visible = true;

                        List.DataTextField = "ValueName";
                        List.DataValueField = "Id";
                        List.DataSource = dtdep;
                        List.DataBind();
                        //string PlaceHolder = Resources.Resource.Select;
                        //List.Items.Insert(0, new ListItem(PlaceHolder, ""));
                        //List.SelectedValue = "";
                    }
                    else
                    {
                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["ComponentId"].ToString());
                        div.Visible = false;
                    }

                }

                if (cn.GetType() == typeof(CheckBoxList))
                {
                    CheckBoxList CheckBox = (CheckBoxList)cn;

                    DataTable dtdep = FormBuilderFields.DetailValuesForm_SelectAll(Convert.ToInt32(dr[i]["Id"]), Function.GetIntegerValue(hfFormId.Value), SelectValue);

                    if (dtdep.Rows.Count > 0)
                    {

                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["ComponentId"].ToString());
                        div.Visible = true;

                        CheckBox.DataTextField = "ValueName";
                        CheckBox.DataValueField = "Id";
                        CheckBox.DataSource = dtdep;
                        CheckBox.DataBind();
                        //string PlaceHolder = Resources.Resource.Select;
                        //List.Items.Insert(0, new ListItem(PlaceHolder, ""));
                        //List.SelectedValue = "";
                    }
                    else
                    {
                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["ComponentId"].ToString());
                        div.Visible = false;
                    }

                }

                if (cn.GetType() == typeof(RadioButtonList))
                {
                    RadioButtonList RdB = (RadioButtonList)cn;

                    DataTable dtdep = FormBuilderFields.DetailValuesForm_SelectAll(Convert.ToInt32(dr[i]["Id"]), Function.GetIntegerValue(hfFormId.Value), SelectValue);

                    if (dtdep.Rows.Count > 0)
                    {

                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["ComponentId"].ToString());
                        div.Visible = true;

                        DataTable dd = (DataTable)RdB.DataSource;
                        RdB.DataSource = dd;
                        RdB.DataBind();

                        RdB.DataTextField = "ValueName";
                        RdB.DataValueField = "Id";
                        RdB.DataSource = dtdep;

                        RdB.DataBind();
                        RdB.ClearSelection();

                    }
                    else
                    {
                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["ComponentId"].ToString());
                        div.Visible = false;
                    }

                }
                DataRow[] ConDe = dt.Select("value1=" + dr[i]["Id"].ToString());
                if (ConDe != null)
                {
                    if (ConDe.Count() > 0)
                        bindDependence(cn, dt);

                }
            }

        }

    }

    public void Value_SelectedIndexChanged(object sender, EventArgs e)
    {
        Control Con = (Control)sender;
        DataTable dt = FormBuilderFields.Selectdependence(Con.ID);
        bindDependence(Con, dt);
    }
    public Panel SearchPanel(string Id, WebControl DivSearch, HtmlGenericControl dv)
    {
        Panel pnl = new Panel();
        if (DivSearch != null)
        {
            foreach (Control c in DivSearch.Controls)
            {
                if (c.GetType() == typeof(Panel))
                {
                    if (c.ID == "pnl-" + Id)
                    {
                        //return (Panel)c;
                        pnl = (Panel)c;
                        break;
                    }
                    else
                        pnl = SearchPanel(Id, (WebControl)c, null);
                }
                else if (c.GetType() == typeof(HtmlGenericControl))
                    pnl = SearchPanel(Id, null, (HtmlGenericControl)c);
            }
        }
        else
        {
            foreach (Control c in dv.Controls)
            {
                if (c.GetType() == typeof(Panel))
                {
                    if (c.ID == "pnl-" + Id)
                    {
                        //return (Panel)c;
                        pnl = (Panel)c;
                        break;
                    }
                    else
                        pnl = SearchPanel(Id, (WebControl)c, null);
                }
                else if (c.GetType() == typeof(HtmlGenericControl))
                    pnl = SearchPanel(Id, null, (HtmlGenericControl)c);
            }
        }
        return pnl;
    }

    #region CreateComponet
    public RadioButtonList RadioButtonListCreate(DataRow dr, int? Ids, string DependenceId, DataTable DtRow)
    {
        RadioButtonList RadioButtonList = new RadioButtonList();
        if (Ids == null)
        {
            RadioButtonList.ID = dr["ComponentId"].ToString();
            RadioButtonList.Attributes.Add("IsUniq", dr["IsUniq"].ToString());
            RadioButtonList.RepeatColumns = 5;
            RadioButtonList.RepeatLayout = RepeatLayout.Flow;
            //وابستگی
            if (dr["Dependency"].ToString() != "" || dr["ShowDependency"].ToString() != "")
            {
                RadioButtonList.AutoPostBack = true;
                RadioButtonList.SelectedIndexChanged += new EventHandler(Value_SelectedIndexChanged);

            }
            AsyncPostBackTrigger trigger = new AsyncPostBackTrigger();
            trigger.ControlID = RadioButtonList.UniqueID;
            updatePanelList.Triggers.Add(trigger);

            if (!string.IsNullOrEmpty(dr["DefaultValueType"].ToString()))
            {
                if (dr["DefaultValueType"].ToString() == "1")//text
                    RadioButtonList.SelectedValue = dr["DefaultValue"].ToString();
                if (dr["DefaultValueType"].ToString() == "2")//Request
                    RadioButtonList.SelectedValue = Request[dr["DefaultValue"].ToString()];
            }
        }
        else
        {
            HtmlGenericControl dvContainer = (HtmlGenericControl)dvFields.FindControl("Dv-" + dr["ComponentId"].ToString());


            if (dvContainer != null)
            {
                dvContainer.Visible = true;
                RadioButtonList = (RadioButtonList)dvContainer.FindControl(dr["ComponentId"].ToString());
            }
        }

        if (Ids != null || !Convert.ToBoolean(dr["IsDependence"]))
        {
            int Id;

            Id = (Ids == null) ? Convert.ToInt32(dr["Id"]) : Convert.ToInt32(Ids);

            DataTable dt = FormBuilderFields.DetailValuesForm_SelectAll(Id, Function.GetIntegerValue(hfFormId.Value), DependenceId);

            if (dt.Rows.Count > 0)
            {
                RadioButtonList.DataSource = dt;
                RadioButtonList.DataTextField = "ValueName";
                RadioButtonList.DataValueField = "Id";
                RadioButtonList.DataBind();
            }
        }
        if (Convert.ToBoolean(dr["IsDependence"]))
        {
            DependenceId = DtRow.Select("FBDField_IdFk='" + dr["Value1"].ToString() + "'")[0]["TextValue"].ToString();

            DataTable dt = FormBuilderFields.DetailValuesForm_SelectAll(Convert.ToInt32(dr["Id"]), Function.GetIntegerValue(hfFormId.Value), DependenceId);

            if (dt.Rows.Count > 0)
            {
                RadioButtonList.SelectedValue = null;
                RadioButtonList.DataSource = dt;
                RadioButtonList.DataTextField = "ValueName";
                RadioButtonList.DataValueField = "Id";
                RadioButtonList.DataBind();

            }
        }
        return RadioButtonList;
    }


    public DropDownList DropDownListCreate(DataRow dr, int? Ids, string DependenceId, DataTable DtRow)
    {
        DropDownList DropDownList = new DropDownList();
        if (Ids == null)
        {

            DropDownList.ID = dr["ComponentId"].ToString();
            DropDownList.Attributes.Add("IsUniq", dr["IsUniq"].ToString());

            //وابستگی
            if (dr["Dependency"].ToString() != "" || dr["ShowDependency"].ToString() != "")
            {
                DropDownList.AutoPostBack = true;
                DropDownList.SelectedIndexChanged += new EventHandler(Value_SelectedIndexChanged);

            }
            AsyncPostBackTrigger trigger = new AsyncPostBackTrigger();
            trigger.ControlID = DropDownList.UniqueID;
            updatePanelList.Triggers.Add(trigger);

            if (!string.IsNullOrEmpty(dr["DefaultValueType"].ToString()))
            {
                if (dr["DefaultValueType"].ToString() == "1")//text
                    DropDownList.SelectedValue = dr["DefaultValue"].ToString();
                if (dr["DefaultValueType"].ToString() == "2")//Request
                    DropDownList.SelectedValue = Request[dr["DefaultValue"].ToString()];
            }
            DropDownList.Attributes.Add("class", "form-control");

        }
        else
        {
            HtmlGenericControl dvContainer = (HtmlGenericControl)dvFields.FindControl("Dv-" + dr["ComponentId"].ToString());


            if (dvContainer != null)
            {
                dvContainer.Visible = true;
                DropDownList = (DropDownList)dvContainer.FindControl(dr["ComponentId"].ToString());
            }
        }

        if (Ids != null || !Convert.ToBoolean(dr["IsDependence"]))
        {
            int Id;

            Id = (Ids == null) ? Convert.ToInt32(dr["Id"]) : Convert.ToInt32(Ids);

            DataTable dt = FormBuilderFields.DetailValuesForm_SelectAll(Id, Function.GetIntegerValue(hfFormId.Value), DependenceId);

            if (dt.Rows.Count > 0)
            {
                DropDownList.SelectedValue = null;
                DropDownList.DataSource = dt;
                DropDownList.DataTextField = "ValueName";
                DropDownList.DataValueField = "Id";
                DropDownList.DataBind();
                string PlaceHolder = !string.IsNullOrEmpty(dr["PlaceHolder"].ToString()) ? dr["PlaceHolder"].ToString() : Resources.Resource.Select;
                DropDownList.Items.Insert(0, new ListItem(PlaceHolder, ""));
            }
        }
        if (Convert.ToBoolean(dr["IsDependence"]))
        {
            DependenceId = DtRow.Select("FBDField_IdFk='" + dr["Value1"].ToString() + "'")[0]["TextValue"].ToString();

            DataTable dt = FormBuilderFields.DetailValuesForm_SelectAll(Convert.ToInt32(dr["Id"]), Function.GetIntegerValue(hfFormId.Value), DependenceId);

            if (dt.Rows.Count > 0)
            {
                DropDownList.SelectedValue = null;
                DropDownList.DataSource = dt;
                DropDownList.DataTextField = "ValueName";
                DropDownList.DataValueField = "Id";
                DropDownList.DataBind();
                string PlaceHolder = !string.IsNullOrEmpty(dr["PlaceHolder"].ToString()) ? dr["PlaceHolder"].ToString() : Resources.Resource.Select;
                DropDownList.Items.Insert(0, new ListItem(PlaceHolder, ""));
            }
        }
        return DropDownList;
    }

    public CheckBoxList CheckBoxListCreate(DataRow dr, int? Ids, string DependenceId, DataTable DtRow)
    {
        CheckBoxList CheckBoxList = new CheckBoxList();
        if (Ids == null)
        {
            CheckBoxList.ID = dr["ComponentId"].ToString();
            CheckBoxList.Attributes.Add("IsUniq", dr["IsUniq"].ToString());
            if (dr["Value1"].ToString() != "")
                CheckBoxList.RepeatColumns = Convert.ToInt32(dr["Value1"].ToString());
            else
                CheckBoxList.RepeatColumns = 5;
            CheckBoxList.RepeatLayout = RepeatLayout.Flow;
            //وابستگی
            if (dr["Dependency"].ToString() != "" || dr["ShowDependency"].ToString() != "")
            {
                CheckBoxList.AutoPostBack = true;
                CheckBoxList.SelectedIndexChanged += new EventHandler(Value_SelectedIndexChanged);

            }
            AsyncPostBackTrigger trigger = new AsyncPostBackTrigger();
            trigger.ControlID = CheckBoxList.UniqueID;
            updatePanelList.Triggers.Add(trigger);

            if (!string.IsNullOrEmpty(dr["DefaultValueType"].ToString()))
            {
                if (dr["DefaultValueType"].ToString() == "1")//text
                    CheckBoxList.SelectedValue = dr["DefaultValue"].ToString();
                if (dr["DefaultValueType"].ToString() == "2")//Request
                    CheckBoxList.SelectedValue = Request[dr["DefaultValue"].ToString()];
            }

        }
        else
        {
            HtmlGenericControl dvContainer = (HtmlGenericControl)dvFields.FindControl("Dv-" + dr["ComponentId"].ToString());
            if (dvContainer != null)
            {
                dvContainer.Visible = true;
                CheckBoxList = (CheckBoxList)dvContainer.FindControl(dr["ComponentId"].ToString());
            }
        }

        if (Ids != null || !Convert.ToBoolean(dr["IsDependence"]))
        {
            int Id;

            Id = (Ids == null) ? Convert.ToInt32(dr["Id"]) : Convert.ToInt32(Ids);

            DataTable dt = FormBuilderFields.DetailValuesForm_SelectAll(Id, Function.GetIntegerValue(hfFormId.Value), DependenceId);

            if (dt.Rows.Count > 0)
            {
                CheckBoxList.DataSource = dt;
                CheckBoxList.DataTextField = "ValueName";
                CheckBoxList.DataValueField = "Id";
                CheckBoxList.DataBind();
            }
        }
        if (Convert.ToBoolean(dr["IsDependence"]))
        {
            DependenceId = DtRow.Select("FBDField_IdFk='" + dr["Value1"].ToString() + "'")[0]["TextValue"].ToString();

            DataTable dt = FormBuilderFields.DetailValuesForm_SelectAll(Convert.ToInt32(dr["Id"]), Function.GetIntegerValue(hfFormId.Value), DependenceId);

            if (dt.Rows.Count > 0)
            {
                CheckBoxList.SelectedValue = null;
                CheckBoxList.DataSource = dt;
                CheckBoxList.DataTextField = "ValueName";
                CheckBoxList.DataValueField = "Id";
                CheckBoxList.DataBind();

            }
        }
        return CheckBoxList;
    }

    public ListBox ListBoxCreate(DataRow dr, int? Ids, string DependenceId, DataTable DtRow)
    {
        ListBox ListBox = new ListBox();

        if (Ids == null)
        {
            ListBox.ID = dr["ComponentId"].ToString();
            ListBox.Attributes.Add("IsUniq", dr["IsUniq"].ToString());

            //وابستگی
            if (dr["Dependency"].ToString() != "" || dr["ShowDependency"].ToString() != "")
            {
                ListBox.AutoPostBack = true;
                ListBox.SelectedIndexChanged += new EventHandler(Value_SelectedIndexChanged);

            }
            AsyncPostBackTrigger trigger = new AsyncPostBackTrigger();
            trigger.ControlID = ListBox.UniqueID;
            updatePanelList.Triggers.Add(trigger);

            if (!string.IsNullOrEmpty(dr["DefaultValueType"].ToString()))
            {
                if (dr["DefaultValueType"].ToString() == "1")//text
                    ListBox.SelectedValue = dr["DefaultValue"].ToString();
                if (dr["DefaultValueType"].ToString() == "2")//Request
                    ListBox.SelectedValue = Request[dr["DefaultValue"].ToString()];
            }
            ListBox.Attributes.Add("class", "form-control");

        }
        else
        {
            HtmlGenericControl dvContainer = (HtmlGenericControl)dvFields.FindControl("Dv-" + dr["ComponentId"].ToString());
            if (dvContainer != null)
            {
                dvContainer.Visible = true;
                ListBox = (ListBox)dvContainer.FindControl(dr["ComponentId"].ToString());
            }
        }

        if (Ids != null || !Convert.ToBoolean(dr["IsDependence"]))
        {
            int Id;

            Id = (Ids == null) ? Convert.ToInt32(dr["Id"]) : Convert.ToInt32(Ids);

            DataTable dt = FormBuilderFields.DetailValuesForm_SelectAll(Id, Function.GetIntegerValue(hfFormId.Value), DependenceId);

            if (dt.Rows.Count > 0)
            {
                ListBox.SelectionMode = ListSelectionMode.Multiple;
                ListBox.DataSource = dt;
                ListBox.DataTextField = "ValueName";
                ListBox.DataValueField = "Id";
                ListBox.DataBind();
            }
        }
        if (Convert.ToBoolean(dr["IsDependence"]))
        {
            DependenceId = DtRow.Select("FBDField_IdFk='" + dr["Value1"].ToString() + "'")[0]["TextValue"].ToString();

            DataTable dt = FormBuilderFields.DetailValuesForm_SelectAll(Convert.ToInt32(dr["Id"]), Function.GetIntegerValue(hfFormId.Value), DependenceId);

            if (dt.Rows.Count > 0)
            {
                ListBox.SelectedValue = null;
                ListBox.DataSource = dt;
                ListBox.DataTextField = "ValueName";
                ListBox.DataValueField = "Id";
                ListBox.DataBind();

            }
        }

        return ListBox;
    }

    #endregion CreateComponet

    private HtmlGenericControl BindMultiSelect(DataRow dr, int? Ids, string DependenceId, DataTable Parent, DataTable drDATA = null)
    {
        string Value = null;
        if (drDATA != null)
            if (drDATA.Rows.Count > 0)
            {
                DataRow[] drv = drDATA.Select("ComponentId='" + dr["ComponentId"].ToString() + "'");
                if (drv.Length > 0)
                    Value = drv[0]["TextValue"].ToString();
            }
        string Type = dr["Type"].ToString();

        HtmlGenericControl dvContainer;
        dvContainer = new HtmlGenericControl("div");

        dvContainer.ID = "Dv-" + dr["ComponentId"].ToString();

        RequiredFieldValidator rq = new RequiredFieldValidator();

        dvContainer.Attributes.Add("style", dr["style"].ToString());
        dvContainer.Attributes.Add("class", NameClass(Convert.ToInt16(dr["RepeatColumn"]), Convert.ToInt16(Parent.Rows[0]["RepeatColumn"])));


        ////////////////////////Label
        Label lbl = new Label();
        if (!string.IsNullOrEmpty(dr["Label"].ToString()))
            lbl.Text = dr["Label"].ToString();
        ////////////////////////Label

        ////////////////////////Description
        Label lblDesc = new Label();
        if (!string.IsNullOrEmpty(dr["Description"].ToString()))
            lblDesc.Text = dr["Description"].ToString();
        ////////////////////////Description


        Int16 LablePlace = 0;
        Int16 DescPlace = 0;


        //////////////////////////////////////////////////////LablePlace
        if (Convert.ToInt16(dr["LabelPlace"]) != 0)//پیش فرض فرم
            LablePlace = Convert.ToInt16(dr["LabelPlace"]);
        else
            LablePlace = Convert.ToInt16(Parent.Rows[0]["LabelPlace"]);
        /////////////////////////////////////////////////////////LablePlace

        //////////////////////////////////////////////////////DescPlace
        if (Convert.ToInt16(dr["DescPlace"]) != 0)//پیش فرض فرم
            DescPlace = Convert.ToInt16(dr["DescPlace"]);
        else
            DescPlace = Convert.ToInt16(Parent.Rows[0]["DescPlace"]);
        /////////////////////////////////////////////////////////DescPlace

        bool FormInline = false;


        //new
        HiddenField hfDataDependence = new HiddenField();
        hfDataDependence.ID = "hfDataDependence." + dr["ComponentId"].ToString();
        hfDataDependence.Value = dr["Dependency"].ToString();

        HiddenField hfShowDependence = new HiddenField();
        hfShowDependence.ID = "hfShowDependence." + dr["ComponentId"].ToString();
        hfShowDependence.Value = dr["ShowDependency"].ToString();


        dvContainer.Controls.Add(hfDataDependence);
        dvContainer.Controls.Add(hfShowDependence);

        //new

        if (LablePlace == 1)//برچسب بالا
            dvContainer.Controls.Add(lbl);

        if (DescPlace == 1)//توضیحات بالا
            dvContainer.Controls.Add(lblDesc);

        if (LablePlace == 2)//برچسب کنار
            dvContainer.Controls.Add(lbl);
        if (LablePlace == 1)//برچسب بالا
        {
            if (Convert.ToBoolean(dr["IsRequired"].ToString()))
            {

                rq.Display = ValidatorDisplay.Dynamic;

                rq.ForeColor = Color.Red;
                rq.Text = "*";
                rq.ValidationGroup = "confirmFB";
                //rq.Attributes.Add("class", "FB-Rq");
                rq.InitialValue = "";
                dvContainer.Controls.Add(rq);
            }
        }

        rq.ControlToValidate = dr["ComponentId"].ToString();
        switch (Type)
        {
            case ("14")://CheckBoxList

                if (LablePlace == 1 && DescPlace == 2)

                    dvContainer.Attributes.Add("class", dvContainer.Attributes["class"] + " checkbox-wrapper");
                else
                {
                    FormInline = true;
                    dvContainer.Attributes.Add("class", dvContainer.Attributes["class"] + " checkbox-inline-wrapper ");
                }

                CheckBoxList CheckBoxList = new CheckBoxList();
                CheckBoxList = CheckBoxListCreate(dr, Ids, DependenceId, drDATA);
                if (Ids == null)
                    dvContainer.Controls.Add(CheckBoxList);



                try
                {
                    if (Value != null)
                    {


                        foreach (ListItem li in CheckBoxList.Items)
                            if (Array.IndexOf(Value.Split(','), li.Value) > -1)
                            {
                                li.Selected = true;
                            }
                    }
                }
                catch { }

                break;

            case ("12")://ListBox

                if (LablePlace == 1 && DescPlace == 2)
                    dvContainer.Attributes.Add("class", dvContainer.Attributes["class"] + " form form-group");
                else
                {
                    FormInline = true;
                    dvContainer.Attributes.Add("class", dvContainer.Attributes["class"] + " form-inline form-group ");
                }
                ListBox ListBox = new ListBox();
                ListBox = ListBoxCreate(dr, Ids, DependenceId, drDATA);
                if (Ids == null)
                    dvContainer.Controls.Add(ListBox);
                try
                {
                    if (Value != null)
                    {

                        foreach (ListItem li in ListBox.Items)
                            if (Array.IndexOf(Value.Split(','), li.Value) > -1)
                            {
                                li.Selected = true;
                            }
                    }

                }
                catch { }
                break;

            case ("13")://DropDownList
                if (LablePlace == 1 && DescPlace == 2)
                    dvContainer.Attributes.Add("class", dvContainer.Attributes["class"] + " form form-group");
                else
                {
                    FormInline = true;
                    dvContainer.Attributes.Add("class", dvContainer.Attributes["class"] + " form-inline form-group ");
                }
                DropDownList drp = new DropDownList();
                drp = DropDownListCreate(dr, Ids, DependenceId, drDATA);
                if (Ids == null)
                    dvContainer.Controls.Add(drp);
                try
                {
                    if (Value != null)
                    {
                        drp.SelectedValue = Value;
                    }
                }
                catch { }
                break;

            case ("15")://RadioButtonList
                if (LablePlace == 1 && DescPlace == 2)
                    dvContainer.Attributes.Add("class", dvContainer.Attributes["class"] + " radio-wrapper");
                else
                {
                    FormInline = true;
                    dvContainer.Attributes.Add("class", dvContainer.Attributes["class"] + " radio-inline-wrapper");
                }


                RadioButtonList RadioButtonList = new RadioButtonList();
                RadioButtonList = RadioButtonListCreate(dr, Ids, DependenceId, drDATA);
                if (Ids == null)
                    dvContainer.Controls.Add(RadioButtonList);
                try
                {
                    if (Value != null)
                    {
                        RadioButtonList.SelectedValue = Value;
                    }
                }
                catch { }
                break;
        }
        if (LablePlace == 2)
        {
            if (Convert.ToBoolean(dr["IsRequired"].ToString()))
            {

                rq.Display = ValidatorDisplay.Dynamic;

                rq.ForeColor = Color.Red;
                rq.Text = "*";
                rq.ValidationGroup = "confirmFB";
                //rq.Attributes.Add("class", "FB-Rq");
                rq.InitialValue = "";
                dvContainer.Controls.Add(rq);
            }
        }
        if (DescPlace == 2 || DescPlace == 3)//توضیحات  کنار یا پایین
            dvContainer.Controls.Add(lblDesc);

        if (LablePlace == 1 && DescPlace != 1 && FormInline == true)
            lbl.Attributes.Add("class", "block");

        if (LablePlace != 1 && DescPlace == 1 && FormInline == true)
            lblDesc.Attributes.Add("class", "block");

        if (DescPlace == 2 && FormInline == true)
            lblDesc.Attributes.Add("class", "block");

        lbl.Attributes.Add("class", lbl.Attributes["class"] + " w-label");




        if (Convert.ToBoolean(dr["IsHidden"]))
            dvContainer.Style.Add("display", "none");

        return dvContainer;
    }

    protected void btnDownload_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btn = (ImageButton)sender;
            string strURL = btn.CommandArgument;
            string _exeption = Path.GetExtension(strURL);
            string fileName = btn.CommandName;

            Response.ContentType = "application/octet-stream";

            byte[] Content = File.ReadAllBytes(Server.MapPath(@"~\Upload\FileUpload\FormBuilder\\" + strURL));
            Response.AddHeader("content-disposition", "attachment; filename=" + HttpUtility.UrlEncode(strURL, System.Text.Encoding.UTF8));
            //Response.AddHeader("content-disposition", "attachment; filename=" + fileName + _exeption );
            Response.BufferOutput = true;
            Response.OutputStream.Write(Content, 0, Content.Length);
            Response.End();
        }
        catch (Exception ex)
        {
        }
    }
    private HtmlGenericControl BindOtherType(DataRow dr, DataTable Parent, DataTable drDATA)
    {

        string Value = null;
        if (drDATA != null)
            if (drDATA.Rows.Count > 0)
            {
                DataRow[] drv = drDATA.Select("ComponentId='" + dr["ComponentId"].ToString() + "'");
                if (drv.Length > 0)
                    Value = drv[0]["TextValue"].ToString();
            }

        HtmlGenericControl dvContainer = new HtmlGenericControl("div");
        string Type = dr["Type"].ToString();
        if (Type != "27" && Type != "25" && Type != "18")
        {
            dvContainer.Attributes.Add("style", dr["style"].ToString());
            //dvContainer.Attributes.Add("class", "FB-txt " + dr["class"].ToString());
            dvContainer.Attributes.Add("class", NameClass(Convert.ToInt16(dr["RepeatColumn"]), Convert.ToInt16(Parent.Rows[0]["RepeatColumn"])));



            string PlaceHolder = Function.GetNullString(dr["PlaceHolder"].ToString());
            string Label = dr["Label"].ToString();




            Label lbl = new Label();

            lbl.ID = "lbl_" + dr["ComponentId"].ToString();

            if (Label != "")
            {
                lbl.Text = Label;

            }





            Label lblDesc = new Label();
            if (!string.IsNullOrEmpty(dr["Description"].ToString()))
            {
                lblDesc.Text = dr["Description"].ToString();
            }

            Int16 LablePlace = 0;
            Int16 DescPlace = 0;


            //////////////////////////////////////////////////////LablePlace
            if (Convert.ToInt16(dr["LabelPlace"]) != 0)//پیش فرض فرم
                LablePlace = Convert.ToInt16(dr["LabelPlace"]);
            else
                LablePlace = Convert.ToInt16(Parent.Rows[0]["LabelPlace"]);
            /////////////////////////////////////////////////////////LablePlace

            //////////////////////////////////////////////////////DescPlace
            if (Convert.ToInt16(dr["DescPlace"]) != 0)//پیش فرض فرم
                DescPlace = Convert.ToInt16(dr["DescPlace"]);
            else
                DescPlace = Convert.ToInt16(Parent.Rows[0]["DescPlace"]);
            /////////////////////////////////////////////////////////DescPlace


            bool FormInline = false;

            if (LablePlace == 1 && DescPlace == 2)
                dvContainer.Attributes.Add("class", dvContainer.Attributes["class"] + " form form-group");
            else
            {
                FormInline = true;
                dvContainer.Attributes.Add("class", dvContainer.Attributes["class"] + " form-inline form-group ");
            }

            if (LablePlace == 1)//برچسب بالا
                dvContainer.Controls.Add(lbl);

            if (DescPlace == 1)//توضیحات بالا
                dvContainer.Controls.Add(lblDesc);

            if (LablePlace == 2)//برچسب کنار
                dvContainer.Controls.Add(lbl);



            if (Type == "16")//fileupload
            {
                System.Web.UI.WebControls.FileUpload flp = new System.Web.UI.WebControls.FileUpload();

                flp.ID = dr["ComponentId"].ToString();

                HiddenField hfFileCheck = new HiddenField();
                hfFileCheck.ID = "CheckFile-" + dr["ComponentId"].ToString();
                if (Convert.ToBoolean(dr["IsRequired"].ToString()))
                {
                    hfFileCheck.Value = "1";
                }
                else
                    hfFileCheck.Value = "0";

                dvContainer.Controls.Add(hfFileCheck);
                dvContainer.Controls.Add(flp);

                HiddenField hfSize = new HiddenField();
                hfSize.ID = "hfSize-" + dr["ComponentId"].ToString();
                hfSize.Value = dr["Value2"].ToString();

                HiddenField hfEx = new HiddenField();
                hfEx.ID = "hfEx-" + dr["ComponentId"].ToString();
                hfEx.Value = dr["Value1"].ToString();

                Label lblflpmsg = new Label();
                lblflpmsg.ID = "lblflpmsg-" + dr["ComponentId"].ToString();
                lblflpmsg.Style.Add("color", "red");
                dvContainer.Controls.Add(lblflpmsg);
                dvContainer.Controls.Add(hfEx);
                dvContainer.Controls.Add(hfSize);
                try
                {
                    if (Value!=null)
                    {
                        ImageButton btnDownLoad = new ImageButton();
                        btnDownLoad.CommandArgument = Value;
                        btnDownLoad.ImageUrl = "~/Themes/Admin/Image/download3.jpg";
                        btnDownLoad.Click += new ImageClickEventHandler(btnDownload_Click);
                        btnDownLoad.Attributes.Add("class", "FB-flp-download");
                        btnDownLoad.ID = "BtnDownLoad-" + dr["ComponentId"].ToString();
                        dvContainer.Controls.Add(btnDownLoad);
                         System.Web.UI.WebControls.Image img = new System.Web.UI.WebControls.Image();
                        img.ImageUrl = "~/Upload/FileUpload/FormBuilder/" + Value;
                        dvContainer.Controls.Add(img);
                        updatePanelList.Update();
                        PostBackTrigger trigger = new PostBackTrigger();
                        trigger.ControlID = btnDownLoad.UniqueID;
                        updatePanelList.Triggers.Add(trigger);
                        updatePanelList.Update();
                    }
                }
                catch { }


            }


            if (Type == "20")//date
            {
                TextBox txtdate = new TextBox();
                txtdate.Attributes.Add("class", "form-control");
                txtdate.Attributes.Add("Lang", "fa");
                txtdate.ID = dr["ComponentId"].ToString();
                if (LablePlace == 1)
                {
                    if (Convert.ToBoolean(dr["IsRequired"].ToString()))
                    {
                        RequiredFieldValidator rq = new RequiredFieldValidator();
                        rq.Display = ValidatorDisplay.Dynamic;
                        rq.ControlToValidate = txtdate.ID;
                        rq.ForeColor = Color.Red;
                        rq.Text = "*";
                        rq.ValidationGroup = "confirmFB";
                        dvContainer.Controls.Add(rq);
                    }
                }




                if (!string.IsNullOrEmpty(dr["DefaultValueType"].ToString()))
                {
                    if (dr["DefaultValueType"].ToString() == "1")//text
                        txtdate.Text = dr["DefaultValue"].ToString();

                    if (dr["DefaultValueType"].ToString() == "2")//Request
                        txtdate.Text = Request[dr["DefaultValue"].ToString()];
                }

                dvContainer.Controls.Add(txtdate);
                if (LablePlace == 2)
                {
                    if (Convert.ToBoolean(dr["IsRequired"].ToString()))
                    {
                        RequiredFieldValidator rq = new RequiredFieldValidator();
                        rq.Display = ValidatorDisplay.Dynamic;
                        rq.ControlToValidate = txtdate.ID;
                        rq.ForeColor = Color.Red;
                        rq.Text = "*";
                        rq.ValidationGroup = "confirmFB";
                        dvContainer.Controls.Add(rq);
                    }
                }
                try
                {
                    if (Value != null)
                        txtdate.Text = Value;
                }
                catch { }

            }

            if (Convert.ToBoolean(dr["IsHidden"]))
                dvContainer.Style.Add("display", "none");

            //if (Type == "29")//captcha
            //{

            //    TextBox txtcap = new TextBox();

            //    System.Web.UI.WebControls.Image ImgCaptcha = new System.Web.UI.WebControls.Image();
            //    ImgCaptcha.ID = "Img-Captcha";
            //    // ImgCaptcha.Attributes.Add("class", "FB-ImgCaptcha");
            //    //ImgCaptcha.ImageUrl = "~/GenerateCaptcha.ashx";
            //    ImgCaptcha.Attributes.Add("class", "captcha");
            //    Button btRefresh = new Button();
            //    // btRefresh.Attributes.Add("class", "FB-BtnCaptcha");
            //    btRefresh.Click += new EventHandler(btnReGenerate_Click);

            //    // Module_GenerateCap captcha = (Module_GenerateCap)Page.LoadControl("~/Module/GenerateCap.ascx");
            //    btRefresh.Attributes.Add("class", "Refresh");

            //    txtcap.ID = "Txt-Captcha";
            //    btRefresh.ToolTip = "Refresh";

            //    // dvContainer.Controls.Add(captcha);
            //    txtcap.Attributes.Add("class", "input-cap form-control");
            //    if (!IsPostBack)
            //    {
            //        var GuID = Guid.NewGuid().ToString().Substring(0, 6);

            //        while (GuID == Guid.Empty.ToString())
            //            GuID = Guid.NewGuid().ToString().Substring(0, 6);

            //        Session["cap"] = GuID;
            //        ImgCaptcha.ImageUrl = "~/GenerateCaptcha.ashx?c=" + GuID;
            //    }

            //    dvContainer.Controls.Add(lbl);
            //    if (LablePlace == 1)
            //    {
            //        RequiredFieldValidator rq = new RequiredFieldValidator();
            //        rq.Display = ValidatorDisplay.Dynamic;
            //        rq.ControlToValidate = txtcap.ID;
            //        rq.ForeColor = Color.Red;
            //        rq.Text = "*";
            //        rq.ValidationGroup = "confirmFB";
            //        dvContainer.Controls.Add(rq);
            //    }
            //    dvContainer.Controls.Add(ImgCaptcha);
            //    dvContainer.Controls.Add(btRefresh);

            //    dvContainer.Controls.Add(txtcap);
            //    if (LablePlace == 2)
            //    {
            //        RequiredFieldValidator rq = new RequiredFieldValidator();
            //        rq.Display = ValidatorDisplay.Dynamic;
            //        rq.ControlToValidate = txtcap.ID;
            //        rq.ForeColor = Color.Red;
            //        rq.Text = "*";
            //        rq.ValidationGroup = "confirmFB";
            //        dvContainer.Controls.Add(rq);
            //    }



            //    hfHavCaptcha.Value = "1";
            //}
            if (DescPlace == 2 || DescPlace == 3)//توضیحات  کنار یا پایین
                dvContainer.Controls.Add(lblDesc);

            if (LablePlace == 1 && DescPlace != 1 && FormInline == true)
                lbl.Attributes.Add("class", "block");

            if (LablePlace != 1 && DescPlace == 1 && FormInline == true)
                lblDesc.Attributes.Add("class", "block");

            if (DescPlace == 2 && FormInline == true)
                lblDesc.Attributes.Add("class", "block");

            lbl.Attributes.Add("class", lbl.Attributes["class"] + " w-label");

        }
        else
        {

            if (Type == "18")//html
            {

                dvContainer.InnerHtml = dr["Description"].ToString();
            }

            if (Type == "25")//hidden
            {
                HiddenField hf = new HiddenField();
                if (!string.IsNullOrEmpty(dr["DefaultValueType"].ToString()))
                {
                    if (dr["DefaultValueType"].ToString() == "1")//text
                        hf.Value = dr["DefaultValue"].ToString();

                    if (dr["DefaultValueType"].ToString() == "2")//Request
                        hf.Value = Request[dr["DefaultValue"].ToString()];
                }
                hf.ID = "hf." + dr["ComponentId"].ToString();
                dvContainer.Controls.Add(hf);

                if (Value!=null)
                {
                    try
                    {
                        hf.Value = Value;
                    }
                    catch { }
                }
                else
                    if (!string.IsNullOrEmpty(dr["DefaultValueType"].ToString()))
                    {
                        if (dr["DefaultValueType"].ToString() == "1")//text
                            hf.Value = dr["DefaultValue"].ToString();

                        if (dr["DefaultValueType"].ToString() == "2")//Request
                            hf.Value = Request[dr["DefaultValue"].ToString()];
                    }
            }

            if (Type == "27")//seprator
            {
                HtmlGenericControl sep = new HtmlGenericControl("h4");
                HtmlGenericControl span = new HtmlGenericControl("hr");
                sep.InnerText = dr["label"].ToString();
                span.InnerText = dr["Description"].ToString();
                dvContainer.Attributes.Add("class", "col-md-12 col-sm-12 col-xs-12");
                dvContainer.Controls.Add(sep);
                dvContainer.Controls.Add(span);

            }
        }

        return dvContainer;
    }

    public string NameClass(Int16 Type, Int16 TypeParent)
    {
        if (Type != 4)
        {
            if (Type == 1)
                return "col-md-12 col-sm-6 col-xs-12";
            if (Type == 2)
                return "col-md-6 col-sm-6 col-xs-12";
            if (Type == 3)
                return "col-md-4 col-sm-6 col-xs-12";


        }
        return NameClass(TypeParent, 0);

    }

    private HtmlGenericControl BindTextBox(DataRow dr, DataTable Parent, DataTable drDATA)
    {
        HtmlGenericControl dvContainer = new HtmlGenericControl("div");
        dvContainer.Attributes.Add("style", dr["style"].ToString());
        //dvContainer.Attributes.Add("class", "FB-txt " + dr["class"].ToString());
        dvContainer.Attributes.Add("class", NameClass(Convert.ToInt16(dr["RepeatColumn"]), Convert.ToInt16(Parent.Rows[0]["RepeatColumn"])));


        string PlaceHolder = Function.GetNullString(dr["PlaceHolder"].ToString());
        string Label = dr["Label"].ToString();




        Label lbl = new Label();

        lbl.ID = "lbl_" + dr["ComponentId"].ToString();

        if (Label != "")
        {
            lbl.Text = Label;

        }


        TextBox txt = new TextBox();
        txt.Attributes.Add("PlaceHolder", PlaceHolder);
        txt.Attributes.Add("class", "form-control");
        txt.Attributes.Add("IsUniq", dr["IsUniq"].ToString());
        txt.ID = dr["ComponentId"].ToString();

        if (drDATA != null)
            if (drDATA.Rows.Count > 0)
            {
                DataRow[] drv = drDATA.Select("ComponentId='" + dr["ComponentId"].ToString() + "'");
                if (drv.Length > 0)
                    txt.Text = drv[0]["TextValue"].ToString();
            }


        Label lblDesc = new Label();
        if (!string.IsNullOrEmpty(dr["Description"].ToString()))
        {
            lblDesc.Text = dr["Description"].ToString();
        }

        Int16 LablePlace = 0;
        Int16 DescPlace = 0;


        //////////////////////////////////////////////////////LablePlace
        if (Convert.ToInt16(dr["LabelPlace"]) != 0)//پیش فرض فرم
            LablePlace = Convert.ToInt16(dr["LabelPlace"]);
        else
            LablePlace = Convert.ToInt16(Parent.Rows[0]["LabelPlace"]);
        /////////////////////////////////////////////////////////LablePlace

        //////////////////////////////////////////////////////DescPlace
        if (Convert.ToInt16(dr["DescPlace"]) != 0)//پیش فرض فرم
            DescPlace = Convert.ToInt16(dr["DescPlace"]);
        else
            DescPlace = Convert.ToInt16(Parent.Rows[0]["DescPlace"]);
        /////////////////////////////////////////////////////////DescPlace


        bool FormInline = false;

        if (LablePlace == 1 && DescPlace == 2)
            dvContainer.Attributes.Add("class", dvContainer.Attributes["class"] + " form form-group");
        else
        {
            FormInline = true;
            dvContainer.Attributes.Add("class", dvContainer.Attributes["class"] + " form-inline form-group ");
        }

        if (LablePlace == 1)//برچسب بالا
            dvContainer.Controls.Add(lbl);

        if (DescPlace == 1)//توضیحات بالا
            dvContainer.Controls.Add(lblDesc);

        if (LablePlace == 2)//برچسب کنار
            dvContainer.Controls.Add(lbl);
        if (LablePlace == 1)
        {
            if (Convert.ToBoolean(dr["IsRequired"].ToString()))
            {
                RequiredFieldValidator rq = new RequiredFieldValidator();
                rq.Display = ValidatorDisplay.Dynamic;
                rq.ControlToValidate = dr["ComponentId"].ToString();
                rq.ForeColor = Color.Red;
                rq.Text = "*";
                rq.ValidationGroup = "confirmFB";
                rq.Attributes.Add("class", "FB-Rq");
                dvContainer.Controls.Add(rq);
            }
        }
        dvContainer.Controls.Add(txt);
        if (LablePlace == 2)
        {
            if (Convert.ToBoolean(dr["IsRequired"].ToString()))
            {
                RequiredFieldValidator rq = new RequiredFieldValidator();
                rq.Display = ValidatorDisplay.Dynamic;
                rq.ControlToValidate = dr["ComponentId"].ToString();
                rq.ForeColor = Color.Red;
                rq.Text = "*";
                rq.ValidationGroup = "confirmFB";
                rq.Attributes.Add("class", "FB-Rq");
                dvContainer.Controls.Add(rq);
            }
        }
        if (DescPlace == 2 || DescPlace == 3)//توضیحات  کنار یا پایین
            dvContainer.Controls.Add(lblDesc);

        if (LablePlace == 1 && DescPlace != 1 && FormInline == true)
            lbl.Attributes.Add("class", "block");

        if (LablePlace != 1 && DescPlace == 1 && FormInline == true)
            lblDesc.Attributes.Add("class", "block");

        if (DescPlace == 2 && FormInline == true)
            lblDesc.Attributes.Add("class", "block");

        lbl.Attributes.Add("class", lbl.Attributes["class"] + " w-label");


        RegularExpressionValidator rg = new RegularExpressionValidator();
        rg.Display = ValidatorDisplay.Dynamic;
        rg.ControlToValidate = txt.ID;
        rg.ForeColor = Color.Red;
        rg.ValidationGroup = "confirmFB";


        string Type = dr["Type"].ToString();
        string Value1 = Function.GetNullString(dr["Value1"]);
        string Value2 = Function.GetNullString(dr["Value2"]);

        switch (Type)
        {
            case ("10")://تک خطی
                if (Value1 != null)
                {
                    //rg.ValidationExpression = @"^(\b\S+\b\s*){," + Value1 + "}$";
                    //rg.ValidationExpression = @"^[\s\S]{," + Value1 + "}$";
                    // rg.ErrorMessage = " : حداکثر تعداد مجاز کاراکتر" + Value1;
                    txt.MaxLength = Convert.ToInt32(Value1);
                }
                rg.Enabled = false;
                break;

            case ("11")://چند خطی
                txt.TextMode = TextBoxMode.MultiLine;
                if (Value1 != null)
                {
                    //rg.ValidationExpression = @"^[\s\S]{," + Value1 + "}$";
                    //rg.ErrorMessage = " : حداکثر تعداد مجاز کاراکتر" + Value1;
                    txt.MaxLength = Convert.ToInt32(Value1);

                }
                rg.Enabled = false;
                break;

            case ("28")://پسورد
                //   txt.TextMode = TextBoxMode.Password;
                rg.Enabled = false;
                break;

            case ("19")://عدد
                RangeValidator rang = new RangeValidator();
                rang.Display = ValidatorDisplay.Dynamic;
                rang.ControlToValidate = txt.ID;
                rang.ForeColor = Color.Red;
                rang.ValidationGroup = "confirmFB";

                rg.ValidationExpression = @"^\d{1,30}$";
                rg.ErrorMessage = Resources.Resource.NumberValid;
                txt.Attributes.Add("txtType", "1");
                rg.Style.Add("padding", "0 5px");
                if (Value1 != null && Value2 != null)
                {
                    //rg.ValidationExpression = @"^[\s\S]{" + Value1 + "," + Value2 + "}$";                    
                    rang.MinimumValue = Value1;
                    rang.MaximumValue = Value2;


                    rang.ErrorMessage = string.Format(Resources.Resource.EnterNumberForm, Value1, Value2);
                }
                else if (Value1 != null && Value2 == null)
                {
                    //rg.ValidationExpression = @"^[\s\S]{" + Value1 + ",}$";
                    // rg.ValidationExpression = @"d{" + Value1 + ",}$";
                    rang.MinimumValue = Value1;
                    rang.ErrorMessage = string.Format(Resources.Resource.MinimumValueForm, Value1);
                }
                else if (Value1 == null && Value2 != null)
                {
                    //rg.ValidationExpression = @"^[\s\S]{," + Value2 + "}$";
                    // rg.ValidationExpression = @"d{," + Value2 + "}$";
                    rang.MaximumValue = Value2;
                    rang.ErrorMessage = string.Format(Resources.Resource.MaximumValueForm, Value2);
                }
                else
                    rang.Enabled = false;
                dvContainer.Controls.Add(rang);
                //rg.Enabled = false;
                break;

            case ("21")://زمان
                //if (Value1 != null)
                //{
                rg.ValidationExpression = @"[0-9]{2}:[0-9]{2}";
                rg.ErrorMessage = Resources.Resource.FormatTime;
                txt.Attributes.Add("txtType", "2");

                //}
                break;

            case ("22")://وب سایت
                //if (Value1 != null)
                //{
                rg.ValidationExpression = @"(http(s)?://)*([\w-]+\.)+[\w-]+(/[\w- ./?%&amp;=]*)?";
                rg.ErrorMessage = Resources.Resource.FormatMessage;
                txt.Attributes.Add("txtType", "3");

                //}
                break;

            case ("23")://ایمیل
                //if (Value1 != null)
                //{
                rg.ValidationExpression = @"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*";
                rg.ErrorMessage = Resources.Resource.FormatMessage;
                txt.Attributes.Add("txtType", "4");

                //}
                break;

            case ("24")://موبایل
                //if (Value1 != null)
                //{
                rg.ValidationExpression = @"09+[\d]{9}";
                rg.ErrorMessage = Resources.Resource.FormatMessage;
                txt.Attributes.Add("txtType", "5");

                //}
                break;

            case ("26")://کد ملی
                //if (Value1 != null)
                //{
                rg.ValidationExpression = @"[\d]{10}";
                //rg.ValidationExpression = @"[\d]{3}+'-'+[\d]{6}+'-'+[\d]{1}";
                rg.ErrorMessage = Resources.Resource.FormatMessage;
                txt.Attributes.Add("txtType", "6");

                // }
                break;
        }

        dvContainer.Controls.Add(rg);

        //---------------------------------------------


        if (!string.IsNullOrEmpty(dr["DefaultValueType"].ToString()))
        {
            if (dr["DefaultValueType"].ToString() == "1")//text
                txt.Text = dr["DefaultValue"].ToString();

            if (dr["DefaultValueType"].ToString() == "2")//Request
                txt.Text = Request[dr["DefaultValue"].ToString()];
        }

        if (Convert.ToBoolean(dr["IsHidden"]))
            dvContainer.Style.Add("display", "none");

        return dvContainer;

    }

    public string XmlInfo(WebControl DivSearch, HtmlGenericControl dv, string xml)
    {
        //if (DivSearch != null)
        //{
        //    foreach (Control c in DivSearch.Controls)
        //    {
        //        if (c.GetType() == typeof(Panel))
        //        {
        //            xml = XmlInfo((Panel)c, null, xml);
        //        }
        //        else if (c.GetType() == typeof(HtmlGenericControl))
        //            xml = XmlInfo(null, (HtmlGenericControl)c, xml);
        //    }
        //}
        //else
        //{
        //    foreach (Control c in dv.Controls)
        //    {
        //        if (c.GetType() == typeof(Panel))
        //        {
        //            xml = XmlInfo((Panel)c, null, xml);
        //        }
        //        else if (c.GetType() == typeof(HtmlGenericControl))
        //            xml = XmlInfo(null, (HtmlGenericControl)c, xml);

        //else


        DataSet dtFields = FormBuilder.SelectFields(Convert.ToInt32(hfFormId.Value), null);
        if (dtFields.Tables.Count > 0)
        {

            DataTable dt = dtFields.Tables[0];
            for (int i = 0; i < dt.Rows.Count; i++)
            {

                Control c = (Control)dvFields.FindControl(dt.Rows[i]["ComponentId"].ToString());



                if (c != null)
                {

                    if (c.GetType() == typeof(TextBox))
                    {
                        TextBox component = (TextBox)c;
                        if (component.ID != "Txt_Captcha")
                        {
                            if (component.Attributes["txtType"] != null && !string.IsNullOrEmpty(component.Text))
                            {
                                Label lbl = (Label)component.Parent.FindControl("lbltxt_" + component.ID.ToString());
                                if (lbl != null)
                                {
                                    bool IsValid = CheckIsCorrect(component.Attributes["txtType"].ToString(), component.Text, lbl.Text);
                                    if (!IsValid)
                                    {
                                        lblmsg.Visible = true;
                                        ViewState["Err"] = 1;
                                        break;
                                    }
                                }
                            }

                            //   BindPrice(dt.Rows[i]["Id"].ToString(), component.Text, true);
                            xml += "<It><comId>" + dt.Rows[i]["Id"].ToString() + "</comId><val>" + component.Text + "</val></It>";
                        }
                    }
                    else if (c.GetType() == typeof(DropDownList))
                    {
                        DropDownList component = (DropDownList)c;

                        //  BindPrice(dt.Rows[i]["Id"].ToString(), component.SelectedValue, true);
                        xml += "<It><comId>" + dt.Rows[i]["Id"].ToString() + "</comId><val>" + component.SelectedValue + "</val></It>";
                    }
                    else if (c.GetType() == typeof(RadioButtonList))
                    {
                        RadioButtonList component = (RadioButtonList)c;
                        // BindPrice(dt.Rows[i]["Id"].ToString(), component.SelectedValue, true);

                        xml += "<It><comId>" + dt.Rows[i]["Id"].ToString() + "</comId><val>" + component.SelectedValue + "</val></It>";
                    }
                    else if (c.GetType() == typeof(ListBox))
                    {
                        ListBox component = (ListBox)c;
                        string value = "";
                        foreach (ListItem li in component.Items)
                        {
                            if (li.Selected)
                                value += "," + li.Value;
                        }
                        xml += "<It><comId>" + dt.Rows[i]["Id"].ToString() + "</comId><val>" + value + "</val></It>";
                    }
                    else if (c.GetType() == typeof(CheckBoxList))
                    {
                        CheckBoxList component = (CheckBoxList)c;
                        string value = "";
                        foreach (ListItem li in component.Items)
                        {
                            if (li.Selected)
                                value += "," + li.Value;
                        }
                        xml += "<It><comId>" + dt.Rows[i]["Id"].ToString() + "</comId><val>" + value + "</val></It>";
                    }
                    else if (c.GetType() == typeof(System.Web.UI.WebControls.FileUpload))
                    {

                        System.Web.UI.WebControls.FileUpload component = (System.Web.UI.WebControls.FileUpload)c;
                        HiddenField hfCheckFile = (HiddenField)component.Parent.FindControl("CheckFile_" + component.ID);

                        if (component.HasFile)
                        {
                            string filenam = "";
                            string extension = null;
                            extension = System.IO.Path.GetExtension(component.FileName).ToLower();

                            HiddenField hfex = (HiddenField)component.Parent.FindControl("hfEx_" + component.ID);
                            Label lblmsgg = (Label)component.Parent.FindControl("lblflpmsg_" + component.ID);
                            HiddenField hfsize = (HiddenField)component.Parent.FindControl("hfSize_" + component.ID.ToString());

                            if (hfex!=null && hfex.Value != "")
                            {
                                if (Array.IndexOf(hfex.Value.Replace(".", "").Split(','), extension.Replace(".", "")) < 0)
                                {
                                    lblmsgg.Visible = true;
                                    lblmsgg.Text = Resources.Resource.Validextension;
                                    ViewState["Err"] = 1;
                                    break;
                                }
                                else
                                    lblmsg.Visible = false;
                            }
                            if (hfex != null &&  hfsize.Value != "")
                            {
                                if (component.PostedFile.ContentLength / 1024 > Convert.ToInt32(hfsize.Value))
                                {
                                    lblmsgg.Visible = true;
                                    lblmsgg.Text = Resources.Resource.FileSize;
                                    ViewState["Err"] = 1;
                                    break;
                                }
                                else
                                    lblmsgg.Visible = false;
                            }

                            string time = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.DayOfYear.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                            filenam = time + component.PostedFile.FileName;

                            string directory = Server.MapPath(@"~\Upload\FileUpload\FormBuilder\\");

                            component.SaveAs(directory + filenam);

                            xml += "<It><comId>" + dt.Rows[i]["Id"].ToString() + "</comId><val>" + filenam + "</val></It>";
                        }
                        else
                            if (hfCheckFile!=null && hfCheckFile.Value == "1")
                            {

                                lblmsg.Visible = true;
                                lblmsg.Text = Resources.Resource.SelectFile;
                                ViewState["Err"] = 1;
                                break;
                            }

                    }
                    else if (c.GetType() == typeof(HiddenField))
                    {
                        HiddenField component = (HiddenField)c;
                        if (component.ID != null)
                            if (component.ID.ToString().Split('.')[0] == "hf")
                                xml += "<It><comId>" + dt.Rows[i]["Id"].ToString().Split('.')[1].ToString() + "</comId><val>" + component.Value + "</val></It>";
                    }

                    //    }
                }
            }
        }
        //}
        return xml;
    }

    private bool CheckIsCorrect(string Type, string text, string Label)
    {
        switch (Type)
        {
            case ("1")://عددی
                {
                    var isValidNumber = Regex.IsMatch(text, @"^\d+$");
                    if (!isValidNumber)
                    {
                        lblmsg.Text = string.Format(Resources.Resource.NumberValidForm, Label);
                    }
                    return isValidNumber;
                }
            case ("2")://زمان
                {
                    var isValidNumber = Regex.IsMatch(text, @"[0-9]{2}:[0-9]{2}");
                    if (!isValidNumber)
                    {
                        lblmsg.Text = string.Format(Resources.Resource.FormatMessageForm, Label);
                    }
                    return isValidNumber;
                }
            case ("3")://وب سایت
                {
                    var isValidNumber = Regex.IsMatch(text, @"(http(s)?://)*([\w-]+\.)+[\w-]+(/[\w- ./?%&amp;=]*)?");
                    if (!isValidNumber)
                    {
                        lblmsg.Text = string.Format(Resources.Resource.FormatMessageForm, Label);
                    }
                    return isValidNumber;
                }
            case ("4")://ایمیل
                {
                    var isValidNumber = Regex.IsMatch(text, @"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*");
                    if (!isValidNumber)
                    {
                        lblmsg.Text = string.Format(Resources.Resource.FormatMessageForm, Label);
                    }
                    return isValidNumber;
                }
            case ("5")://موبایل
                {
                    var isValidNumber = Regex.IsMatch(text, @"09+[\d]{9}");
                    if (!isValidNumber)
                    {
                        lblmsg.Text = string.Format(Resources.Resource.FormatMessageForm, Label);
                    }
                    return isValidNumber;
                }
            case ("6")://کد ملی
                {
                    var isValidNumber = Regex.IsMatch(text, @"[\d]{10}");
                    if (!isValidNumber)
                    {
                        lblmsg.Text = string.Format(Resources.Resource.FormatMessageForm, Label);
                    }
                    return isValidNumber;
                }
            default: return true;
        }
    }


    protected void Confirm_Click(object sender, EventArgs e)
    {
        if (hfHavCaptcha.Value == "1")
        {
            foreach (Control c in dvFields.Controls)
            {
                if (c.GetType() == typeof(HtmlGenericControl))
                {
                    foreach (Control Fields in c.Controls)
                    {
                        if (Fields.GetType() == typeof(System.Web.UI.WebControls.TextBox))
                        {
                            if (Fields.ID == "Txt-Captcha")
                            {
                                TextBox txtcap = (TextBox)Fields;

                                if (txtcap.Text != Session["cap"].ToString())
                                {
                                    lblmsg.Text = Resources.Resource.CaptchaError;
                                    UpdateCaptchaText();
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }

        string XML = XmlInfo(null, dvFields, "<Root>");

        XML += "</Root>";
        if (ViewState["Err"] != null)
        {
            if (ViewState["Err"].ToString() == "1")
            {
                ViewState["Err"] = 0;
                return;
            }
        }
        DataRow Dr_Save = null;
        string password = "";
        if (XML != "<Root></Root>")
        {
            Dr_Save = FormBuilderInfo.InsertRow(Function.GetIntegerValue(Session["Admin"]), DateTime.Now, Convert.ToInt32(hfFormId.Value), XML, null, Function.GetIntegerValue(Request["Id"]), null, new object[] { "ModifieDate", DateTime.Now, "ModifieType", 1, "Form_TypeSendId", drpTypeSend.SelectedValue });
            if (Dr_Save != null)
            {
                if (Dr_Save[3].ToString() != "")
                    //ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')", "مقدار وارد شده برای فیلد " ), true);

                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')", "مقدار تکراری برای فیلد " + Dr_Save[3].ToString()), true);

                else if (Convert.ToBoolean(Dr_Save[0]))
                {
                    password = Dr_Save["UserPassword"].ToString();
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }

        FireOutPut(password);
    }

    private void FireOutPut(string pass)
    {
        if (drpTypeSend.SelectedValue != "")
        {
            DataTable dt = FormBuilderOutput.SelectAllInfo(Convert.ToInt32(hfFormId.Value), Convert.ToInt32(Request.QueryString["Id"]));

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows.Count > 0)
                {
                 
                    DataTable dtTypeSend = Form_TypeSend.SelectRow(Convert.ToInt32(drpTypeSend.SelectedValue));
                    if (dtTypeSend.Rows[0]["SmsText"].ToString().Length>0)
                    {
                        string userMob = dt.Rows[0]["userMob"].ToString();
                        if (userMob != string.Empty)
                        {
                            string Text = dtTypeSend.Rows[0]["SmsText"].ToString();
                            if (Text != string.Empty)
                                SendSMS(Text, userMob,pass);
                        }
                    }
                    else if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsStepStatusSendSms"]))
                    {

                        string userMob = dt.Rows[0]["userMob"].ToString();
                        if (userMob != string.Empty)
                        {
                            string Text = dt.Rows[0]["StepStatusSendSmsText"].ToString();
                            if (Text != string.Empty)
                                SendSMS(Text, userMob);
                        }





                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsStepStatusSendEmail"]))
                    {
                        string userEmail = dt.Rows[0]["userEmail"].ToString();
                        if (userEmail != string.Empty)
                        {
                            string Subject = dtTypeSend.Rows[0]["SubjectEmail"].ToString();
                            string Text = dtTypeSend.Rows[0]["BodyEmail"].ToString();
                            if (Text != string.Empty)
                                SendEmail(Subject, Text, userEmail);
                        }
                    }
                }
            }
        }
    }
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }

    private void SendSMS(string Text, string userMob, string pass = "")
    {
        try
        {
            DataTable dt = SettingsPost.SelectRow(1);
            DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });

            if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
            {
                string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                NameValueCollection _NameValueCollection = new NameValueCollection();
                for (int i = 0; i < userMob.Split(',').Length; i++)
                {
                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], userMob.Split(',')[i]);
                    if (Text.Contains("{"))
                        Text = Text.Replace("{1}", userMob.Split(',')[i]).Replace("{2}", pass);

                   _NameValueCollection.Add(Array[4], getText(Text));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                }
            }

        }
        catch (Exception ex)
        {
        }
    }

    private void SendEmail(string Subject, string Text, string userEmail)
    {
        try
        {

            DataTable dt = SettingsPost.SelectRow(2);
            for (int i = 0; i < userEmail.Split(',').Length; i++)
                SendMail(Subject, userEmail.Split(',')[i], Text, dt.Rows[0]["UserName"].ToString(), dt.Rows[0]["Password"].ToString(), dt.Rows[0]["Adress"].ToString());

        }

        catch (Exception ex)
        {

        }
    }

    private bool SendMail(string MailSubject, string ToMailAddress, string Body, string MailAddressName, string MailPassword, string SMTP)
    {
        string Subj = MailSubject;
        SmtpClient smtp = new SmtpClient();
        MailMessage mal = new MailMessage();

        mal.To.Add(ToMailAddress);
        mal.Subject = MailSubject;
        mal.SubjectEncoding = Encoding.UTF8;
        mal.IsBodyHtml = true;
        mal.From = new MailAddress(MailAddressName, MailSubject);
        mal.BodyEncoding = Encoding.UTF8;
        mal.IsBodyHtml = true;

        mal.Body = Body;
        mal.Headers.Add("X-Subscribe-Email", MailAddressName);
        mal.Headers.Add("X-Abuse-Reports-To", MailAddressName);
        mal.Headers.Add("Errors-To", MailAddressName);
        mal.Headers.Add("List-Owner", MailAddressName);
        // mailMessage.Headers.Add("signed-by", "abbaskash@gmail.com");
        //mal.Headers.Add("List-Unsubscribe", "<mailto:" + MailAddressName + "?subject=unsubscribe>");
        mal.Headers.Add("List-Help", "<mailto:" + MailAddressName + "(only enquiries only)");

        mal.DeliveryNotificationOptions = DeliveryNotificationOptions.None;
        mal.Priority = MailPriority.High;

        smtp.UseDefaultCredentials = false;
        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

        NetworkCredential net = new NetworkCredential(MailAddressName, MailPassword);
        smtp.Credentials = net;
        smtp.Host = SMTP.ToString();//"Smtp.gmail.com";

        if (SMTP.ToLower().Contains("gmail.com") || SMTP.ToLower().Contains("yahoo.com"))
        {
            smtp.Port = 587;
            smtp.EnableSsl = true;
        }
        else
        {
            if (MailAddressName.ToString().ToLower().Contains("gmail.com"))
            {
                try
                {
                    smtp.EnableSsl = true;
                    smtp.Port = 587;
                }
                catch { }
            }
            else
            {
                try
                {
                    smtp.EnableSsl = false;
                    smtp.Port = 25;

                }
                catch { }
            }
        }

        try
        {
            smtp.Send(mal);
            return true;
        }
        catch (SmtpException ex)
        {
            return false;
        }
    }

    private string ParsText(string Text, string Tracking = "")
    {
        Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
        string ThisSiteUrl = "http://" + url.Authority;
        string SiteName = "";
        DataTable dtsetting = SiteSetting.SelectRow();
        Text = Text.Replace("{2}", Tracking);
        if (dtsetting.Rows.Count > 0)
        {
            SiteName = dtsetting.Rows[0]["SiteName"].ToString();
            Text = Text.Replace("{0}", ThisSiteUrl).Replace("{1}", SiteName);
        }

        return Text;
    }

    protected void btnReGenerate_Click(object sender, EventArgs e)
    {

        UpdateCaptchaText();
    }
    private void UpdateCaptchaText()
    {
        //txtCaptchaText.Text = string.Empty;
        // lblStatus.Visible = false;
        //Store the captcha text in session to validate
        var GuID = Guid.NewGuid().ToString().Substring(0, 6);

        while (GuID == Guid.Empty.ToString())
            GuID = Guid.NewGuid().ToString().Substring(0, 6);

        Session["cap"] = GuID;

        foreach (Control c in dvFields.Controls)
        {
            if (c.GetType() == typeof(HtmlGenericControl))
            {
                foreach (Control Fields in c.Controls)
                {
                    if (Fields.GetType() == typeof(System.Web.UI.WebControls.Image))
                    {
                        if (Fields.ID == "Img-Captcha")
                        {
                            System.Web.UI.WebControls.Image img = (System.Web.UI.WebControls.Image)Fields;
                            img.ImageUrl = "~/GenerateCaptcha.ashx?c=" + GuID;
                        }
                    }
                }
            }
            //else if (c.GetType() == typeof(HtmlGenericControl))
            //    xml = XmlInfo(null, (HtmlGenericControl)c, xml);
        }
    }
}
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Admin_FormBuilderInfo : System.Web.UI.Page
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
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        
        if (!ChecKUser())
            return;



        if (!IsPostBack)
        {
            Bindgrid(false);

            if (Convert.ToInt16(Request.QueryString["Type"])!=1)
            {
                drpStatus.DataSource = TbPublic.SelectAll(null, null, null, null, "TypePaymentorder", true);
            drpStatus.DataTextField = "Name";
            drpStatus.DataValueField = "Value";
            drpStatus.DataBind();
            drpStatus.Items.Insert(0, new ListItem("انتخاب کنید", ""));


      
            PlcPrice.Visible=true;
            }

            drpuser.DataSource = ShopUser.SelectAll(null,null,null);
            drpuser.DataTextField = "username";
            drpuser.DataValueField = "Id";
            drpuser.DataBind();
            drpuser.Items.Insert(0, new ListItem("انتخاب کنید", ""));



            drpTypeSend.DataSource = Form_TypeSend.SelectAll(Convert.ToInt32(Request.QueryString["Form"]));
            drpTypeSend.DataTextField = "Title";
            drpTypeSend.DataValueField = "Id";
 

            drpTypeSend.DataBind();
            drpTypeSend.Items.Insert(0, new ListItem("انتخاب کنید", ""));
        }

        if (Request.QueryString["Form"] != null)
        {
            btnback.PostBackUrl = "~/Admin/FormBuilder.aspx";
        }
        if (!IsPostBack)
        {
            if (Request.QueryString["T"] != null)
            {
                Panel3.GroupingText +=" "+  Request.QueryString["T"].ToString();
            }
        }
    }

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
    
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdListInfo.PageSize = e.CurrentPageSize;
        grdListInfo.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }


    private void BindForm(bool IsShowIndex)
    {

        if (Request.QueryString["Form"] != null)
            hfFormId.Value = Request.QueryString["Form"].ToString();


                        DataSet dtFields = FormBuilder.SelectFields(Convert.ToInt32(hfFormId.Value), null,true);
                        if (dtFields.Tables.Count > 1)
                        {
                            if (dtFields.Tables[0].Rows.Count > 0)
                                dvFields = BindFields(Convert.ToInt32(hfFormId.Value), dtFields.Tables[0], dvFields, "0", dtFields.Tables[1]);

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
                        pnl.ID = "pnl-" + dr["Id"].ToString();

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
                Control cn = (Control)dvFormInfo.FindControl(dr[i]["Id"].ToString());

                if (cn == null)
                    continue;

                if (cn.GetType() == typeof(DropDownList))
                {
                    DropDownList dp = (DropDownList)cn;

                    DataTable dtdep = FormBuilderFields.DetailValuesForm_SelectAll(Convert.ToInt32(dr[i]["Id"]), Function.GetIntegerValue(hfFormId.Value), SelectValue);

                    if (dtdep.Rows.Count > 0)
                    {
                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["Id"].ToString());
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
                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["Id"].ToString());
                        div.Visible = false;
                    }
                }

                if (cn.GetType() == typeof(ListBox))
                {
                    ListBox List = (ListBox)cn;

                    DataTable dtdep = FormBuilderFields.DetailValuesForm_SelectAll(Convert.ToInt32(dr[i]["Id"]), Function.GetIntegerValue(hfFormId.Value), SelectValue);

                    if (dtdep.Rows.Count > 0)
                    {
                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["Id"].ToString());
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
                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["Id"].ToString());
                        div.Visible = false;
                    }

                }

                if (cn.GetType() == typeof(CheckBoxList))
                {
                    CheckBoxList CheckBox = (CheckBoxList)cn;

                    DataTable dtdep = FormBuilderFields.DetailValuesForm_SelectAll(Convert.ToInt32(dr[i]["Id"]), Function.GetIntegerValue(hfFormId.Value), SelectValue);

                    if (dtdep.Rows.Count > 0)
                    {

                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["Id"].ToString());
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
                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["Id"].ToString());
                        div.Visible = false;
                    }

                }

                if (cn.GetType() == typeof(RadioButtonList))
                {
                    RadioButtonList RdB = (RadioButtonList)cn;

                    DataTable dtdep = FormBuilderFields.DetailValuesForm_SelectAll(Convert.ToInt32(dr[i]["Id"]), Function.GetIntegerValue(hfFormId.Value), SelectValue);

                    if (dtdep.Rows.Count > 0)
                    {

                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["Id"].ToString());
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
                        HtmlControl div = (HtmlControl)dvFormInfo.FindControl("Dv-" + dr[i]["Id"].ToString());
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
    private HtmlGenericControl BindTextBox(DataRow dr, DataTable Parent, DataTable drDATA)
    {
        HtmlGenericControl dvContainer = new HtmlGenericControl("div");
        dvContainer.Attributes.Add("style", dr["style"].ToString());
        //dvContainer.Attributes.Add("class", "FB-txt " + dr["class"].ToString());
        dvContainer.Attributes.Add("class", NameClass(Convert.ToInt16(dr["RepeatColumn"]), Convert.ToInt16(Parent.Rows[0]["RepeatColumn"])));



        string PlaceHolder = Function.GetNullString(dr["PlaceHolder"].ToString());
        string Label = dr["Label"].ToString();




        Label lbl = new Label();

        lbl.ID = "lbltxt_" + dr["ComponentId"].ToString().Replace("-", "_");

        if (Label != "")
        {
            lbl.Text = Label;

        }


        TextBox txt = new TextBox();
        txt.Attributes.Add("PlaceHolder", PlaceHolder);
        txt.Attributes.Add("class", "form-control");
        txt.Attributes.Add("IsUniq", dr["IsUniq"].ToString());
        txt.ID = dr["ComponentId"].ToString().Replace("-", "_").ToString();
        //  txt.Text = drDATA.Select("ComponentId='" + dr["ComponentId"].ToString() + "'")[0]["TextValue"].ToString();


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
        //if (LablePlace == 1)
        //{
        //    if (Convert.ToBoolean(dr["IsRequired"].ToString()))
        //    {
        //        RequiredFieldValidator rq = new RequiredFieldValidator();
        //        rq.Display = ValidatorDisplay.Dynamic;
        //        rq.ControlToValidate = dr["ComponentId"].ToString().Replace("-", "_").ToString();
        //        rq.ForeColor = Color.Red;
        //        rq.Text = "*";
        //        rq.ValidationGroup = "confirmFB";
        //        rq.Attributes.Add("class", "FB-Rq");
        //        dvContainer.Controls.Add(rq);
        //    }
        //}
        dvContainer.Controls.Add(txt);
        //if (LablePlace == 2)
        //{
        //    if (Convert.ToBoolean(dr["IsRequired"].ToString()))
        //    {
        //        RequiredFieldValidator rq = new RequiredFieldValidator();
        //        rq.Display = ValidatorDisplay.Dynamic;
        //        rq.ControlToValidate = dr["ComponentId"].ToString().Replace("-", "_").ToString();
        //        rq.ForeColor = Color.Red;
        //        rq.Text = "*";
        //        rq.ValidationGroup = "confirmFB";
        //        rq.Attributes.Add("class", "FB-Rq");
        //        dvContainer.Controls.Add(rq);
        //    }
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

    public RadioButtonList RadioButtonListCreate(DataRow dr, int? Ids, string DependenceId, DataTable DtRow)
    {
        RadioButtonList RadioButtonList = new RadioButtonList();
        if (Ids == null)
        {
            RadioButtonList.ID = dr["ComponentId"].ToString().Replace("-", "_").ToString();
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
            HtmlGenericControl dvContainer = (HtmlGenericControl)dvFields.FindControl("Dv-" + dr["ComponentId"].ToString().Replace("-", "_").ToString());


            if (dvContainer != null)
            {
                dvContainer.Visible = true;
                RadioButtonList = (RadioButtonList)dvContainer.FindControl(dr["ComponentId"].ToString().Replace("-", "_").ToString());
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

    public ListBox ListBoxCreate(DataRow dr, int? Ids, string DependenceId, DataTable DtRow)
    {
        ListBox ListBox = new ListBox();

        if (Ids == null)
        {
            ListBox.ID = dr["ComponentId"].ToString().Replace("-", "_").ToString();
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
            HtmlGenericControl dvContainer = (HtmlGenericControl)dvFields.FindControl("Dv-" + dr["ComponentId"].ToString().Replace("-", "_").ToString());
            if (dvContainer != null)
            {
                dvContainer.Visible = true;
                ListBox = (ListBox)dvContainer.FindControl(dr["ComponentId"].ToString().Replace("-", "_").ToString());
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
    public DropDownList DropDownListCreate(DataRow dr, int? Ids, string DependenceId, DataTable DtRow)
    {
        DropDownList DropDownList = new DropDownList();
        if (Ids == null)
        {

            DropDownList.ID = dr["ComponentId"].ToString().Replace("-", "_").ToString();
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
            HtmlGenericControl dvContainer = (HtmlGenericControl)dvFields.FindControl("Dv-" + dr["ComponentId"].ToString().Replace("-", "_").ToString());


            if (dvContainer != null)
            {
                dvContainer.Visible = true;
                DropDownList = (DropDownList)dvContainer.FindControl(dr["ComponentId"].ToString().Replace("-", "_").ToString());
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
            CheckBoxList.ID = dr["ComponentId"].ToString().Replace("-", "_").ToString();
            CheckBoxList.Attributes.Add("IsUniq", dr["IsUniq"].ToString());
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
            HtmlGenericControl dvContainer = (HtmlGenericControl)dvFields.FindControl("Dv-" + dr["ComponentId"].ToString().Replace("-", "_").ToString());
            if (dvContainer != null)
            {
                dvContainer.Visible = true;
                CheckBoxList = (CheckBoxList)dvContainer.FindControl(dr["ComponentId"].ToString().Replace("-", "_").ToString());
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



    #endregion CreateComponet

    private HtmlGenericControl BindMultiSelect(DataRow dr, int? Ids, string DependenceId, DataTable Parent, DataTable drDATA = null)
    {
        Boolean EditMod = false;
        if (drDATA != null)
            EditMod = true;
        string Type = dr["Type"].ToString();

        HtmlGenericControl dvContainer;
        dvContainer = new HtmlGenericControl("div");

        dvContainer.ID = "Dv-" + dr["ComponentId"].ToString().Replace("-", "_").ToString();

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
        hfDataDependence.ID = "hfDataDependence." + dr["ComponentId"].ToString().Replace("-", "_").ToString();
        hfDataDependence.Value = dr["Dependency"].ToString();

        HiddenField hfShowDependence = new HiddenField();
        hfShowDependence.ID = "hfShowDependence." + dr["ComponentId"].ToString().Replace("-", "_").ToString();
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
            //if (Convert.ToBoolean(dr["IsRequired"].ToString()))
            //{

            //    rq.Display = ValidatorDisplay.Dynamic;

            //    rq.ForeColor = Color.Red;
            //    rq.Text = "*";
            //    rq.ValidationGroup = "confirmFB";
            //    //rq.Attributes.Add("class", "FB-Rq");
            //    rq.InitialValue = "";
            //    dvContainer.Controls.Add(rq);
            //}
        }

      //  rq.ControlToValidate = dr["ComponentId"].ToString().Replace("-", "_").ToString();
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



                //try
                //{
                //    if (EditMod)
                //    {
                //        string Value = drDATA.Select("ComponentId='" + dr["ComponentId"].ToString() + "'")[0]["TextValue"].ToString();

                //        foreach (ListItem li in CheckBoxList.Items)
                //            if (Array.IndexOf(Value.Split(','), li.Value) > -1)
                //            {
                //                li.Selected = true;
                //            }
                //    }
                //}
                //catch { }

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
                //try
                //{
                //    if (EditMod)
                //    {
                //        string Value = drDATA.Select("ComponentId='" + dr["ComponentId"].ToString() + "'")[0]["TextValue"].ToString();

                //        foreach (ListItem li in ListBox.Items)
                //            if (Array.IndexOf(Value.Split(','), li.Value) > -1)
                //            {
                //                li.Selected = true;
                //            }
                //    }

                //}
                //catch { }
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
                //try
                //{
                //    if (EditMod)
                //    {
                //        drp.SelectedValue = drDATA.Select("ComponentId='" + dr["ComponentId"].ToString() + "'")[0]["TextValue"].ToString();
                //    }
                //}
                //catch { }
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
                //try
                //{
                //    if (EditMod)
                //    {
                //        RadioButtonList.SelectedValue = drDATA.Select("ComponentId='" + dr["ComponentId"].ToString() + "'")[0]["TextValue"].ToString();
                //    }
                //}
                //catch { }
                break;
        }
        //if (LablePlace == 2)
        //{
        //    if (Convert.ToBoolean(dr["IsRequired"].ToString()))
        //    {

        //        rq.Display = ValidatorDisplay.Dynamic;

        //        rq.ForeColor = Color.Red;
        //        rq.Text = "*";
        //        rq.ValidationGroup = "confirmFB";
        //        //rq.Attributes.Add("class", "FB-Rq");
        //        rq.InitialValue = "";
        //        dvContainer.Controls.Add(rq);
        //    }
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
        Boolean EditMod = false;
        if (drDATA != null)
            EditMod = true;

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

            lbl.ID = "lbl_" + dr["ComponentId"].ToString().Replace("-", "_").ToString();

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





            if (Type == "20")//date
            {
                TextBox txtdate = new TextBox();
                txtdate.Attributes.Add("class", "form-control");
                txtdate.Attributes.Add("Lang", "fa");
                txtdate.ID = dr["ComponentId"].ToString().Replace("-", "_").ToString();
   


                if (!string.IsNullOrEmpty(dr["DefaultValueType"].ToString()))
                {
                    if (dr["DefaultValueType"].ToString() == "1")//text
                        txtdate.Text = dr["DefaultValue"].ToString();

                    if (dr["DefaultValueType"].ToString() == "2")//Request
                        txtdate.Text = Request[dr["DefaultValue"].ToString()];
                }

                dvContainer.Controls.Add(txtdate);


            }

            if (Convert.ToBoolean(dr["IsHidden"]))
                dvContainer.Style.Add("display", "none");

           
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


        return dvContainer;
    }

    public string NameClass(Int16 Type, Int16 TypeParent)
    {
        if (Type != 4)
        {
            if (Type == 1)
                return "col-md-12 col-sm-12 col-xs-12";
            if (Type == 2)
                return "col-md-6 col-sm-12 col-xs-12";
            if (Type == 3)
                return "col-md-4 col-sm-12 col-xs-12";


        }
        return NameClass(TypeParent, 0);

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

        if(hfFormId.Value.Length>0)
        { 
        DataSet dtFields = FormBuilder.SelectFields(Convert.ToInt32(hfFormId.Value), null,true);
        if (dtFields.Tables.Count > 0)
        {

            DataTable dt = dtFields.Tables[0];
            for (int i = 0; i < dt.Rows.Count; i++)
            {

                Control c = (Control)dvFields.FindControl(dt.Rows[i]["ComponentId"].ToString().Replace("-", "_"));



                if (c != null)
                {


                    if (c.GetType() == typeof(TextBox))
                    {
                        TextBox component = (TextBox)c;
                        if (component.ID != "Txt_Captcha")
                        {
                            if (component.Attributes["txtType"] != null && !string.IsNullOrEmpty(component.Text))
                            {
                                Label lbl = (Label)dvFields.FindControl("lbltxt_" + component.ID.ToString());
                                bool IsValid = CheckIsCorrect(component.Attributes["txtType"].ToString(), component.Text, lbl.Text);
                                if (!IsValid)
                                {
                                    lblmsg.Visible = true;
                                    ViewState["Err"] = 1;
                                    break;
                                }
                            }
                            if (component.Text != "")
                            {
      
                                xml += "<It><comId>" + dt.Rows[i]["Id"].ToString() + "</comId><val>" + component.Text + "</val></It>";
                            }
                        }
                    }
                if (c.GetType() == typeof(DropDownList))
                    {
                        DropDownList component = (DropDownList)c;

                        //  BindPrice(dt.Rows[i]["Id"].ToString(), component.SelectedValue, true);
                        if (component.SelectedValue!="")
                        xml += "<It><comId>" + dt.Rows[i]["Id"].ToString() + "</comId><val>" + component.SelectedValue + "</val></It>";
                    }
                    else if (c.GetType() == typeof(RadioButtonList))
                    {
                        RadioButtonList component = (RadioButtonList)c;
                        // BindPrice(dt.Rows[i]["Id"].ToString(), component.SelectedValue, true);
                        if (component.SelectedValue != "")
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
                        if (value != "")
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
                        if (value != "")
                        xml += "<It><comId>" + dt.Rows[i]["Id"].ToString() + "</comId><val>" + value + "</val></It>";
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
        }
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

    public void Bindgrid( bool Paging = true)
    {
        string XML = XmlInfo(null, dvFields, "<r>");

        XML += "</r>";
        if (XML == "<r></r>")
            XML = null;
        int totalPages = FormBuilderInfo.GetCount(Convert.ToInt32(Request.QueryString["Form"].ToString()), XML, Function.GetIntegerValue(drpStatus.SelectedValue), Function.GetIntegerValue(drpuser.SelectedValue), Function.GetNullString(txtTrackingCod.Text), Function.GetIntegerValue(drpTypeSend.SelectedValue));

        int Start = ((grdListInfo.PageIndex == 0 ? 1 : grdListInfo.PageIndex) * grdListInfo.PageSize) - grdListInfo.PageSize;
        int End = ((grdListInfo.PageIndex == 0 ? 1 : grdListInfo.PageIndex) * grdListInfo.PageSize);
        int Pages = totalPages % grdListInfo.PageSize == 0 ? totalPages / grdListInfo.PageSize : totalPages / grdListInfo.PageSize + 1;
        custPager.TotalPages = Pages;


        DataTable dtform = FormBuilderInfo.SelectAll(Convert.ToInt32(Request.QueryString["Form"].ToString()), Start, grdListInfo.PageSize, XML, Function.GetIntegerValue(drpuser.SelectedValue), Function.GetIntegerValue(drpuser.SelectedValue), Function.GetNullString(txtTrackingCod.Text), Function.GetIntegerValue(drpuser.SelectedValue));
       // grdListInfo.RowDataBound += gdv_RowDataBound;
        grdListInfo.DataSource = dtform;
        grdListInfo.DataBind();

        //for (int i = 0; i < grdListInfo.Columns.Count; i++)
        //{
        //    if (grdListInfo.Columns[i].HeaderText == "Id")
        //    {
        //        grdListInfo.Columns[i].Visible = false;
        //    }
        //}
       
 // grdListInfo.Columns[2].Visible = false;


        //DataTable dt = FormBuilderInfo.SelectAll(Start + 1, End, new object[] { "TrackingCod", Function.GetNullString(txtTrackingCod.Text), "FormId", Request.QueryString["Form"] });
        //grdFormBuilderInfo.DataSource = dt;
        //grdFormBuilderInfo.DataBind();
        
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }
        UpdatePanel.Update();
    }

    protected void gdv_RowDataBound(object sender, GridViewRowEventArgs e)
    {
     

        //if (e.Row.RowType == DataControlRowType.Header)
        //{

        //    if (ViewState["Id"]==null)
        //    { 
        //    for (int i = 0; i < ((System.Web.UI.WebControls.TableRow)(e.Row)).Cells.Count; i++)
        //    {
        //        if (((System.Web.UI.WebControls.TableRow)(e.Row)).Cells[i].Text == "Id")
        //            ViewState["Id"] = i.ToString();
        //    }
        //    }


        //    ((System.Web.UI.WebControls.TableRow)(e.Row)).Cells[Convert.ToInt32(ViewState["Id"])].Visible = false;
        //}


        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    ((System.Web.UI.WebControls.TableRow)(e.Row)).Cells[Convert.ToInt32(ViewState["Id"])].Visible = false;
        //    //   e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(((GridView)sender), "Select$" + e.Row.RowIndex);
        //}
    }


    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTrackingCod.Text = "";
        Bindgrid();
    }
    protected void grdFormBuilderInfo_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdListInfo.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    #region Opretion
    protected void grdFormBuilderInfo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdListInfo.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdListInfo.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    FormBuilderInfo.DeleteRow(Convert.ToInt32(grdListInfo.DataKeys[i].Values[0]));
                }
            }
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        else if (e.CommandName == "FormPrice")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenPrice('{0}','{1}','{2}')", Request.QueryString["Form"], grdListInfo.DataKeys[row.RowIndex].Values[0], Request.QueryString["Type"]), true);
        }
        else if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenOrder('{0}','{1}')", e.CommandArgument, Request.QueryString["Type"]), true);
        }
        else if (e.CommandName == "QuestionInfo")
        {
           
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenQuestion('{0}','{1}')", e.CommandArgument.ToString(), Request.QueryString["Form"]), true);
           
        }
        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = FormBuilderInfo.DeleteRow(Convert.ToInt32(grdListInfo.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                    Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void rdPostPosition_SelectedIndexChanged(object sender, EventArgs e)
    {
        Bindgrid();
    }
}
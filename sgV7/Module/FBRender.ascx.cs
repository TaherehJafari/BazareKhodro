using Portal;
using System;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Collections.Specialized;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Web.UI.WebControls;
using System.Xml;
using Heidarpour.WebControlUI;
using System.Threading;

public partial class Module_FBRender : System.Web.UI.UserControl
{
    private int idform;
    public int IdForm
    {
        get
        {
            return idform;
        }
        set
        {
            idform = value;
        }
    }
    private bool? checkshowInBrief=false;
    public bool? CheckShowInBrief
    {
        get
        {
            return checkshowInBrief;
        }
        set
        {
            checkshowInBrief = value;
        }
    }

    private int? idInfo;
    public int? IdInfo
    {
        get
        {
            return idInfo;
        }
        set
        {
            idInfo = value;
        }
    }
    private bool? foredit=false;
    public bool? ForEdit
    {
        get
        {
            return foredit;
        }
        set
        {
            foredit = value;
        }
    }


    private bool editableTextbox=true;
    public bool EditableTextbox
    {
        get
        {
            return editableTextbox;
        }
        set
        {
            editableTextbox = value;
        }
    }



    private bool _IsShowIndex = false;
    public bool IsShowIndex
    {
        get
        {
            return _IsShowIndex;
        }
        set { _IsShowIndex = value; }
    }

    private bool ShowTitle = true;

    public bool showTitle
    {
        get
        {
            return ShowTitle;
        }
        set { ShowTitle = value; }
    }
    private bool isAdmin = false;
    public bool IsAdmin
    {
        get
        {
            return isAdmin;
        }
        set
        {
            isAdmin = value;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
       


        try
        {
            //Session["UserId"] = "3103";
            //Session["UserId"] =1;
            if (idInfo != null && ForEdit==false)
                Confirm.Visible = false;

            Confirm.ValidationGroup = "confirmFB" + ClientID;
            // Confirm.ID = "Confirm" + ClientID;
            Int16 FormType = 1;
            BindForm(IsShowIndex, ref FormType);

            DataTable dt = FormBuilderOutput.SelectRow(Convert.ToInt32(IdForm));
            if (dt.Rows.Count > 0)
            {
                ltDescriptPayment.Text = dt.Rows[0]["PaymentText"].ToString();
                Confirm.Text = string.IsNullOrEmpty(dt.Rows[0]["Title"].ToString()) & string.IsNullOrEmpty(dt.Rows[0]["FileName"].ToString()) ? Resources.Resource.Save : dt.Rows[0]["Title"].ToString();
                //Confirm.Text =  dt.Rows[0]["Title"].ToString() ;
                if (dt.Rows[0]["FileName"].ToString() != "")
                    Confirm.Style.Add("background", "url(Upload/FileUpload/FormBuilder/" + dt.Rows[0]["FileName"].ToString() + ") center no-repeat;");
                // ViewState["OutPut"] = dt;
            }
            if (idInfo == null)
            {
                if (FormType == 2)
                {

                    if (dt.Rows.Count > 0)
                    {
                        //  ViewState["ShowOnlinePrice"] =
                        hfShowOnlinePrice.Value = dt.Rows[0]["ShowPrice"].ToString();
                        if (!IsPostBack)
                        {
                            BindradioPrice();
                              if (dt.Rows[0]["ShowPrice"].ToString() != "3" && dt.Rows[0]["ShowPrice"].ToString() != "4")
                                BindPayment();
                        }
                        if (dt.Rows[0]["ShowPrice"].ToString() == "1" || dt.Rows[0]["ShowPrice"].ToString() == "")
                        {
                            pnlPrice.Visible = true;
                        }
                        else
                        {
                            pnlPrice.Visible = false;
                        }
                    }
                    else
                    {
                        if (!IsPostBack)
                        {
                            pnlPrice.Visible = true;
                            BindradioPrice();
                            BindPayment();
                        }

                    }


                }
            }


        }
        catch
        {
        }
    }
    public void BindradioPrice()
    {
        DataTable dt= FormPrice.SelectAll(Convert.ToInt32(IdForm), Function.GetNullString(ViewState["IdValuePrice"]));

        rdPrice.DataSource = dt;
        rdPrice.DataValueField = "Id";
        rdPrice.DataTextField = "Description";
        rdPrice.DataBind();
        rdPrice.SelectedIndex = 0;
    }
    public void BindPayment()
    {

        #region Bindbank

        DataTable dtbank = Payment.SelectBank(1);
        if (dtbank.Rows.Count > 0)
        {
            for (int i = 0; i < dtbank.Rows.Count; i++)
            {
                rdPayment.Items.Add(new ListItem("<img " + "alt='" + dtbank.Rows[i]["Text"].ToString() + "' src='" + "Themes/Public/bankIcon/" + dtbank.Rows[i]["value1"] + "'/>", dtbank.Rows[i]["Id"].ToString()));

            }

            rdPayment.Items[0].Selected = true;

        }
        #endregion

    }
    private void BindForm(bool IsShowIndex, ref Int16 FormType)
    {

        DataTable dtForm = FormBuilder.SelectData(Function.GetIntegerValue(IdForm), IsShowIndex);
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
                IdForm = Convert.ToInt32(dtForm.Rows[0]["Id"].ToString());
             
                dvForm.Visible = false;
                if (Convert.ToBoolean(dtForm.Rows[0]["IsShow"]))
                {
                    if ((Session["UserId"] != null )||(IsAdmin) || !Convert.ToBoolean(dtForm.Rows[0]["IsAccess"]))
                    {
                        //dvForm.Attributes.Add("class", "FB-Form " + dtForm.Rows[0]["Class"].ToString());

                        dvForm.Attributes.Add("Style", dtForm.Rows[0]["Style"].ToString());



                        //dvForm.Style.Add("width", dtForm.Rows[0]["Width"].ToString() + "px !important;");

                        hfLabelPlace.Value = dtForm.Rows[0]["LabelPlace"].ToString();
                        hfDescPlace.Value = dtForm.Rows[0]["DescPlace"].ToString();

                        LblFormTitle.Text = dtForm.Rows[0]["Title"].ToString();

                        if (ShowTitle == true)
                        {
                            this.Page.MetaDescription = dtForm.Rows[0]["Description"].ToString();
                            this.Page.MetaKeywords = dtForm.Rows[0]["Title"].ToString();
                            this.Page.Title = dtForm.Rows[0]["Title"].ToString();
                        }

                        lblFormDesc.InnerHtml = dtForm.Rows[0]["Description"].ToString();
                        dvForm.Visible = true;

                        DataSet dtFields = FormBuilder.SelectFields(Convert.ToInt32(IdForm), null);
                        if (dtFields.Tables.Count > 1)
                        {
                            FormType = Convert.ToInt16(dtFields.Tables[1].Rows[0]["FormType"]);
                            if (FormType == 2)
                            {
                                DataTable dtprice = new DataTable();
                                dtprice = FormPrice.SelectAll(Convert.ToInt32(IdForm));
                                ViewState["Price"] = dtprice;
                            }
                            ViewState["FormType"] = FormType;
                            if (dtFields.Tables[0].Rows.Count > 0)
                                dvFields = BindFields(Convert.ToInt32(IdForm), dtFields.Tables[0], dvFields, "0", dtFields.Tables[1]);

                        }
                    }
                    else
                    {
                        if (Request.Cookies["RefererBackCookie"] == null)
                        {
                            HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
                            MyCookie.Expires = DateTime.Now.AddHours(1);
                            Response.Cookies.Add(MyCookie);
                        }
                      
                        plcLoginUser.Visible = true;
                       //lblmsg.Text = Resources.Resource.RegisterForm;
                    }
                }
                //برای همه پنلهای موجود در صفحه مقدار اولیه برای نماییشان باید پیدا بشه
            }
        }
    }
    private HtmlGenericControl BindFields(int FormId, DataTable Maindt, HtmlGenericControl dvForm, string ParentId, DataTable Parent)
    {
        DataTable dt = null;
        if (CheckShowInBrief!=null)
         dt = Maindt.Select("ParentId = " + ParentId+ " and ShowInBrief="+ CheckShowInBrief).CopyToDataTable();
        else
        dt= Maindt.Select("ParentId = " + ParentId ).CopyToDataTable();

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
                    DataRow[] Child = Maindt.Select("ParentId = " + dr["Id"].ToString());
                    if (Child != null && Child.Length > 0)
                    {
                        DataTable dtGroup = Child.CopyToDataTable();
                        Panel pnl = new Panel();
                        pnl.Attributes.Add("style", dr["style"].ToString());
                        pnl.Attributes.Add("class", NameClass(17, 0) + dr["class"].ToString());
                        pnl.GroupingText = dr["Label"].ToString();
                        // pnl.ID = "pnl-" + dr["ComponentId"].ToString();

                        if (Convert.ToBoolean(dr["IsHidden"]))
                            pnl.Visible = false;
                        foreach (DataRow drr in dtGroup.Rows)
                        {
                            string type = drr["Type"].ToString();
                            if (Array.IndexOf(textBoxArray, type) > -1)
                                Div = BindTextBox(drr, Parent);
                            else
                                if (Array.IndexOf(MultiSelect, type) > -1)
                                    Div = BindMultiSelect(drr, null, null, Parent);
                                else
                                    Div = BindOtherType(drr, Parent);
                            pnl.Controls.Add(Div);
                        }

                        dvForm.Controls.Add(pnl);
                    }
                }
                else
                {
                    DataTable drDATA = null;
                    if (idInfo != null)
                        drDATA = FormBuilderInfo.SelectData(idInfo);

                    if (Array.IndexOf(textBoxArray, Type) > -1)
                        Div = BindTextBox(dr, Parent, drDATA);
                    else
                        if (Array.IndexOf(MultiSelect, Type) > -1)
                            Div = BindMultiSelect(dr, null, null, Parent, drDATA);
                        else
                            Div = BindOtherType(dr, Parent, drDATA);

                    dvForm.Controls.Add(Div);
                }
            }
        }
        return dvForm;
    }
    public void Value_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateCaptchaText();
        //HiddenField hfDataDependence = new HiddenField();
        //HiddenField hfShowDependence = new HiddenField();

        string ComponetId = "";

        string SelectedValue = "";
        if (sender.GetType() == typeof(TextBox))
        {
            TextBox txt = (TextBox)sender;
            SelectedValue = txt.Text;
            ComponetId = txt.ID.Replace("_", "-");
        }
        if (sender.GetType() == typeof(DropDownList))
        {
            DropDownList drp = (DropDownList)sender;
            SelectedValue = drp.SelectedValue;
            ComponetId = drp.ID.Replace("_", "-");
            //hfDataDependence = (HiddenField)drp.Parent.FindControl("hfDataDependence-" + drp.ID);
            //hfShowDependence = (HiddenField)drp.Parent.FindControl("hfShowDependence-" + drp.ID);
        }
        else if (sender.GetType() == typeof(RadioButtonList))
        {
            RadioButtonList drp = (RadioButtonList)sender;
            SelectedValue = drp.SelectedValue;
            ComponetId = drp.ID.Replace("_", "-");
            //hfDataDependence = (HiddenField)drp.Parent.FindControl("hfDataDependence-" + drp.ID);
            //hfShowDependence = (HiddenField)drp.Parent.FindControl("hfShowDependence-" + drp.ID);

        }
        else if (sender.GetType() == typeof(ListBox))
        {
            ListBox drp = (ListBox)sender;
            foreach (ListItem li in drp.Items)
            {
                if (li.Selected)
                    SelectedValue += li.Value + ",";
            }
            ComponetId = drp.ID.Replace("_", "-");
            //hfDataDependence = (HiddenField)drp.Parent.FindControl("hfDataDependence-" + drp.ID);
            //hfShowDependence = (HiddenField)drp.Parent.FindControl("hfShowDependence-" + drp.ID);
        }
        else if (sender.GetType() == typeof(CheckBoxList))
        {
            CheckBoxList drp = (CheckBoxList)sender;
            //SelectedValue = drp.SelectedValue;
            foreach (ListItem li in drp.Items)
            {
                if (li.Selected)
                    SelectedValue += li.Value + ",";
            }
            ComponetId = drp.ID.Replace("_", "-");
            //hfDataDependence = (HiddenField)drp.Parent.FindControl("hfDataDependence-" + drp.ID);
            //hfShowDependence = (HiddenField)drp.Parent.FindControl("hfShowDependence-" + drp.ID);
        }
        // HtmlGenericControl dvValue = (HtmlGenericControl)drp.Parent.FindControl("Value");

        DataTable dtFileld = FormBuilderFields.SelectDependency(ComponetId, IdForm);

        BindPrice(dtFileld.Rows[0]["Id"].ToString(), SelectedValue, true);

        if (dtFileld.Rows[0]["Dependency"].ToString() != null)
        {
            string[] arrayDependence = dtFileld.Rows[0]["Dependency"].ToString().Split(',');//وابستگی داده ای کامپوننت ب مقادیر مولتی

            for (int i = 0; i < arrayDependence.Length; i++)
            {
                if (arrayDependence[i] != "")
                {
                    // HtmlGenericControl dvValue2 = (HtmlGenericControl)this.FindControl("Value");
                    DataSet dt = FormBuilder.SelectFields(Function.GetIntegerValue(IdForm), arrayDependence[i]);

                    if (dt.Tables[0].Rows.Count > 0)
                    {
                        DataRow dr = dt.Tables[0].Rows[0];
                        // BindMultiSelect(dr, Convert.ToInt32(arrayDependence[i]), Convert.ToInt32(SelectedValue));
                        BindMultiSelect(dr, Convert.ToInt32(dr["id"]), SelectedValue, dt.Tables[1]);
                    }
                }
            }
        }
        if (dtFileld.Rows[0]["ShowDependency"].ToString() != null)
        {
            string[] arrayShowDependence = dtFileld.Rows[0]["ShowDependency"].ToString().Split(',');//وابستگی نمایشی گروهها ب مقادیر مولتی
            Panel pnl1 = new Panel();
            for (int i = 0; i < arrayShowDependence.Length; i++)
            {
                if (arrayShowDependence[i] != "")
                {
                    foreach (Control c in dvFields.Controls)
                    {
                        DataTable dt = FormBuilderFields.GroupStatus_select(arrayShowDependence[i], Function.GetIntegerValue(IdForm), Function.GetIntegerValue(SelectedValue));

                        if (c.GetType() == typeof(Panel))
                        {
                            Panel pnl = (Panel)c;
                            if (c.ID != "pnl-" + arrayShowDependence[i])
                            {
                                pnl = SearchPanel(arrayShowDependence[i], (Panel)c, null);
                            }

                            if (dt.Rows.Count > 0 && pnl.ID != null)
                                if (Convert.ToBoolean(dt.Rows[0]["ValueName"]))
                                    pnl.Visible = true;
                                // pnl.Style.Add("display", "block");
                                else
                                    pnl.Visible = false;
                            // pnl.Style.Add("display", "none");
                        }
                    }
                }
            }
        }
        //updatePanelList.Update();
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
    public RadioButtonList RadioButtonListCreate(DataRow dr, int? Ids, string DependenceId, Int16 Type)
    {
        RadioButtonList RadioButtonList = new RadioButtonList();
        if (editableTextbox)
            RadioButtonList.Enabled = true;
        else
            RadioButtonList.Enabled = false;
        bool EfectInPrice = false;
        if (Type == 2)
        {
            if (ViewState["Price"] != null)
            {

                DataTable dt = (DataTable)ViewState["Price"];
                DataRow[] drprice = dt.Select(" type=3 and  Id='" + dr["Id"].ToString() + "'");
                if (drprice.Length > 0)
                {
                    EfectInPrice = true;
                }
            }
        }

        if (Ids == null)
        {
            RadioButtonList.ID = dr["ComponentId"].ToString().Replace("-", "_");

            RadioButtonList.Attributes.Add("IsUniq", dr["IsUniq"].ToString());
            if (dr["Value1"].ToString() != "")
                RadioButtonList.RepeatColumns = Convert.ToInt32(dr["Value1"].ToString());
            else
                RadioButtonList.RepeatColumns = 1;//5

            RadioButtonList.RepeatLayout = RepeatLayout.Flow;
            //وابستگی
            if ((dr["Dependency"].ToString() != "" || dr["ShowDependency"].ToString() != "") || EfectInPrice == true)
            {
                RadioButtonList.AutoPostBack = true;
                RadioButtonList.SelectedIndexChanged += new EventHandler(Value_SelectedIndexChanged);
            }
            //AsyncPostBackTrigger trigger = new AsyncPostBackTrigger();
            //trigger.ControlID = RadioButtonList.UniqueID;
            //updatePanelList.Triggers.Add(trigger);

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
            HtmlGenericControl dvContainer = (HtmlGenericControl)dvFields.FindControl("Dv_" + dr["ComponentId"].ToString().Replace("-", "_"));


            if (dvContainer != null)
            {
                dvContainer.Visible = true;
                RadioButtonList = (RadioButtonList)dvContainer.FindControl(dr["ComponentId"].ToString().Replace("-", "_"));
            }
        }

        if (Ids != null || !Convert.ToBoolean(dr["IsDependence"]))
        {
            int Id;

            Id = (Ids == null) ? Convert.ToInt32(dr["Id"]) : Convert.ToInt32(Ids);

            DataTable dt = FormBuilderFields.DetailValuesForm_SelectAll(Id, Function.GetIntegerValue(IdForm), DependenceId);

            if (dt.Rows.Count > 0)
            {
                RadioButtonList.DataSource = dt;
                RadioButtonList.DataTextField = "ValueName";
                RadioButtonList.DataValueField = "Id";
                RadioButtonList.DataBind();
                if (EfectInPrice != false)
                {
                    RadioButtonList.SelectedIndex = 0;
                    BindPrice(dr["Id"].ToString(), RadioButtonList.SelectedValue);
                }

            }
        }
        return RadioButtonList;
    }

    public DropDownList DropDownListCreate(DataRow dr, int? Ids, string DependenceId, Int16 Type)
    {
        DropDownList DropDownList = new DropDownList();
        if (editableTextbox)
            DropDownList.Enabled = true;
        else
            DropDownList.Enabled = false;

        bool EfectInPrice = false;
        if (Type == 2)
        {
            if (ViewState["Price"] != null)
            {

                DataTable dt = (DataTable)ViewState["Price"];
                DataRow[] drprice = dt.Select(" type=3 and  Id='" + dr["Id"].ToString() + "'");
                if (drprice.Length > 0)
                {
                    EfectInPrice = true;
                }
            }
        }

        if (Ids == null)
        {

            DropDownList.ID = dr["ComponentId"].ToString().Replace("-", "_");
            DropDownList.Attributes.Add("IsUniq", dr["IsUniq"].ToString());
            if ((dr["Dependency"].ToString() != "" || dr["ShowDependency"].ToString() != "") || EfectInPrice == true)
            {
                DropDownList.AutoPostBack = true;
                DropDownList.SelectedIndexChanged += new EventHandler(Value_SelectedIndexChanged);
            }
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
            HtmlGenericControl dvContainer = (HtmlGenericControl)dvFields.FindControl("Dv_" + dr["ComponentId"].ToString().Replace("-", "_"));


            if (dvContainer != null)
            {
                dvContainer.Visible = true;
                DropDownList = (DropDownList)dvContainer.FindControl(dr["ComponentId"].ToString().Replace("-", "_"));
            }
        }

        if (Ids != null || !Convert.ToBoolean(dr["IsDependence"]))
        {
            int Id;

            Id = (Ids == null) ? Convert.ToInt32(dr["Id"]) : Convert.ToInt32(Ids);

            DataTable dt = FormBuilderFields.DetailValuesForm_SelectAll(Id, Function.GetIntegerValue(IdForm), DependenceId);

            if (dt.Rows.Count > 0)
            {
                DropDownList.SelectedValue = null;
                DropDownList.DataSource = dt;
                DropDownList.DataTextField = "ValueName";
                DropDownList.DataValueField = "Id";
                DropDownList.DataBind();

                if (EfectInPrice == false)
                {
                    string PlaceHolder = !string.IsNullOrEmpty(dr["PlaceHolder"].ToString()) ? dr["PlaceHolder"].ToString() : Resources.Resource.Select;
                    DropDownList.Items.Insert(0, new ListItem(PlaceHolder, ""));
                }
                else
                {
                    DropDownList.SelectedIndex = 0;
                    BindPrice(dr["Id"].ToString(), DropDownList.SelectedValue);
                }
            }
        }
        return DropDownList;
    }

    public void BindPrice(string Id, string SelectValue, bool Selected = false)
    {

        if (ViewState["FormType"].ToString() == "2")
        {
            XmlDocument doc = new XmlDocument();

            if (ViewState["IdValuePrice"] != null)
            {
                // doc = XDocument.Load(ViewState["IdValuePrice"].ToString());


                doc.LoadXml(ViewState["IdValuePrice"].ToString());


                XmlNodeList itemNodes = doc.SelectNodes("//root/item");
                foreach (XmlNode itemNode in itemNodes)
                {
                    XmlNode IdeNode = itemNode.SelectSingleNode("Id");
                    if (IdeNode.InnerText == Id)
                        doc.DocumentElement.RemoveChild(itemNode);
                }

                //var exists = doc.Descendants("item").Where(arg => arg.Element("Id").Value == Id).FirstOrDefault();


                //if (exists != null)
                //{
                //    if (exists.Element("val").Value != SelectValue)
                //    {

                //        doc.Descendants("item")
                //                .Where(arg => arg.Element("Id").Value == Id).Remove();
                //    }


                //}

                //XElement ex = new XElement("item", new XElement("Id", Id), new XElement("val", SelectValue));
                //doc.Element("root").Add(ex);

                XmlNode root = doc.DocumentElement;

                //Create a new node.
                XmlElement elemitem = doc.CreateElement("item");


                //Create a new node.
                XmlElement elemval = doc.CreateElement("val");
                elemval.InnerText = SelectValue;

                XmlElement elemetid = doc.CreateElement("Id");
                elemetid.InnerText = Id;

                elemitem.AppendChild(elemval);
                elemitem.AppendChild(elemetid);


                //Add the node to the document.
                root.AppendChild(elemitem);


                ViewState["IdValuePrice"] = doc.InnerXml;
            }
            else
            {
                doc = new XmlDocument();
                XmlElement elemroot = doc.CreateElement("root");
                XmlElement elemitem = doc.CreateElement("item");
                //Create a new node.
                XmlElement elemval = doc.CreateElement("val");
                elemval.InnerText = SelectValue;

                XmlElement elemetid = doc.CreateElement("Id");
                elemetid.InnerText = Id;

                elemitem.AppendChild(elemval);
                elemitem.AppendChild(elemetid);


                //Add the node to the document.
                elemroot.AppendChild(elemitem);

                doc.AppendChild(elemroot);
                ViewState["IdValuePrice"] = doc.InnerXml;
            }
            if (Selected == true || hfShowOnlinePrice.Value == null || hfShowOnlinePrice.Value.ToString() == true.ToString())
            {
                if(!IsPostBack)
                BindradioPrice();
            }
        }
    }

    public CheckBoxList CheckBoxListCreate(DataRow dr, int? Ids, string DependenceId)
    {
        CheckBoxList CheckBoxList = new CheckBoxList();
        if (editableTextbox)
            CheckBoxList.Enabled = true;
        else
            CheckBoxList.Enabled = false;

        bool EfectInPrice = false;
        if (Ids == null)
        {
            CheckBoxList.ID = dr["ComponentId"].ToString().Replace("-", "_");
            CheckBoxList.Attributes.Add("IsUniq", dr["IsUniq"].ToString());
            if (dr["Value1"].ToString() != "")
                CheckBoxList.RepeatColumns = Convert.ToInt32(dr["Value1"].ToString());
            else
                CheckBoxList.RepeatColumns = 5;
            CheckBoxList.RepeatLayout = RepeatLayout.Flow;
            //وابستگی
            bool CheckBoxSelect = false;

            if (dr["Dependency"].ToString() != "" || dr["ShowDependency"].ToString() != "")
            {
                CheckBoxList.AutoPostBack = true;
                CheckBoxList.SelectedIndexChanged += new EventHandler(Value_SelectedIndexChanged);

            }
            //AsyncPostBackTrigger trigger = new AsyncPostBackTrigger();
            //trigger.ControlID = CheckBoxList.UniqueID;
            //updatePanelList.Triggers.Add(trigger);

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
            HtmlGenericControl dvContainer = (HtmlGenericControl)dvFields.FindControl("Dv_" + dr["ComponentId"].ToString().Replace("-", "_"));
            if (dvContainer != null)
            {
                dvContainer.Visible = true;
                CheckBoxList = (CheckBoxList)dvContainer.FindControl(dr["ComponentId"].ToString().Replace("-", "_"));
            }
        }

        if (Ids != null || !Convert.ToBoolean(dr["IsDependence"]))
        {
            int Id;

            Id = (Ids == null) ? Convert.ToInt32(dr["Id"]) : Convert.ToInt32(Ids);

            DataTable dt = FormBuilderFields.DetailValuesForm_SelectAll(Id, Function.GetIntegerValue(IdForm), DependenceId);

            if (dt.Rows.Count > 0)
            {
                CheckBoxList.DataSource = dt;
                CheckBoxList.DataTextField = "ValueName";
                CheckBoxList.DataValueField = "Id";
                CheckBoxList.DataBind();
            }
        }
        return CheckBoxList;
    }

    public ListBox ListBoxCreate(DataRow dr, int? Ids, string DependenceId, Int16 Type)
    {
        ListBox ListBox = new ListBox();
        if (editableTextbox)
            ListBox.Enabled = true;
        else
            ListBox.Enabled = false;
        bool EfectInPrice = false;
        if (Type == 2)
        {
            if (ViewState["Price"] != null)
            {

                DataTable dt = (DataTable)ViewState["Price"];
                DataRow[] drprice = dt.Select(" type=3 and  Id='" + dr["Id"].ToString() + "'");
                if (drprice.Length > 0)
                {
                    EfectInPrice = true;
                }
            }
        }

        if (Ids == null)
        {
            ListBox.ID = dr["ComponentId"].ToString().Replace("-", "_");
            ListBox.Attributes.Add("IsUniq", dr["IsUniq"].ToString());
            //وابستگی

            if ((dr["Dependency"].ToString() != "" || dr["ShowDependency"].ToString() != "") || EfectInPrice == true)
            {
                ListBox.AutoPostBack = true;
                ListBox.SelectedIndexChanged += new EventHandler(Value_SelectedIndexChanged);
            }
            //AsyncPostBackTrigger trigger = new AsyncPostBackTrigger();
            //trigger.ControlID = ListBox.UniqueID;
            //updatePanelList.Triggers.Add(trigger);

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
            HtmlGenericControl dvContainer = (HtmlGenericControl)dvFields.FindControl("Dv_" + dr["ComponentId"].ToString().Replace("-", "_"));
            if (dvContainer != null)
            {
                dvContainer.Visible = true;
                ListBox = (ListBox)dvContainer.FindControl(dr["ComponentId"].ToString().Replace("-", "_"));
            }
        }

        if (Ids != null || !Convert.ToBoolean(dr["IsDependence"]))
        {
            int Id;
            Id = (Ids == null) ? Convert.ToInt32(dr["Id"]) : Convert.ToInt32(Ids);
            DataTable dt = FormBuilderFields.DetailValuesForm_SelectAll(Id, Function.GetIntegerValue(IdForm), DependenceId);

            if (dt.Rows.Count > 0)
            {
                ListBox.SelectionMode = ListSelectionMode.Multiple;
                ListBox.DataSource = dt;
                ListBox.DataTextField = "ValueName";
                ListBox.DataValueField = "Id";
                ListBox.DataBind();

                if (EfectInPrice != false)
                {
                    ListBox.SelectedIndex = 0;
                    BindPrice(dr["Id"].ToString(), ListBox.SelectedValue);
                }
            }
        }
        return ListBox;
    }

    #endregion CreateComponet
    private HtmlGenericControl BindMultiSelect(DataRow dr, int? Ids, string DependenceId, DataTable Parent, DataTable drDATA = null)
    {
        string Type = dr["Type"].ToString();
        HtmlGenericControl dvContainer;
        dvContainer = new HtmlGenericControl("div");

        dvContainer.ID = "Dv_" + dr["ComponentId"].ToString().Replace("-", "_");
      
        string Value=null;
        if (drDATA != null)
            if (drDATA.Rows.Count > 0)
            {
                DataRow[] drv = drDATA.Select("ComponentId='" + dr["ComponentId"].ToString() + "'");
                if (drv.Length > 0)
                    Value = drv[0]["TextValue"].ToString();
            }

        RequiredFieldValidator rq = new RequiredFieldValidator();

        if (Convert.ToBoolean(dr["IsDependence"]))
        {
            dvContainer.Visible = false;
        }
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
                rq.ID = "rv_" + dr["ComponentId"].ToString().Replace("-", "");
                rq.ForeColor = Color.Red;
                rq.Text = "*";
                rq.ValidationGroup = "confirmFB" + ClientID;
                //rq.Attributes.Add("class", "FB-Rq");
                rq.InitialValue = "";
                dvContainer.Controls.Add(rq);
            }
        }
        rq.ControlToValidate = dr["ComponentId"].ToString().Replace("-", "_");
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
             
                CheckBoxList = CheckBoxListCreate(dr, Ids, DependenceId);

                if (Ids == null)
                    dvContainer.Controls.Add(CheckBoxList);
                try
                {
                    if (Value!=null)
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
                ListBox = ListBoxCreate(dr, Ids, DependenceId, Convert.ToInt16(Parent.Rows[0]["FormType"]));
                if (Ids == null)
                    dvContainer.Controls.Add(ListBox);

                try
                {
                    if (Value!=null)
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
                drp = DropDownListCreate(dr, Ids, DependenceId, Convert.ToInt16(Parent.Rows[0]["FormType"]));
                if (Ids == null)
                {
                    //updatePanelList.ContentTemplateContainer.Controls.Add(drp);
                    dvContainer.Controls.Add(drp);


                    //AsyncPostBackTrigger trigger = new AsyncPostBackTrigger();
                    //trigger.ControlID = drp.UniqueID;
                    //updatePanelList.Triggers.Add(trigger);

                }

                try
                {
                    if (Value!=null)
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
                RadioButtonList = RadioButtonListCreate(dr, Ids, DependenceId, Convert.ToInt16(Parent.Rows[0]["FormType"]));
                if (Ids == null)
                {


                    dvContainer.Controls.Add(RadioButtonList);
                }

                try
                {
                    if (Value!=null)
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
                rq.ID = "rv_" + dr["ComponentId"].ToString().Replace("-", ""); ;
                rq.ForeColor = Color.Red;
                rq.Text = "*";
                rq.ValidationGroup = "confirmFB" + ClientID;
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


        //new
        HiddenField hfDataDependence = new HiddenField();
        hfDataDependence.ID = "hfDataDependence_" + dr["ComponentId"].ToString().Replace("-", "_");
        hfDataDependence.Value = dr["Dependency"].ToString();

        HiddenField hfShowDependence = new HiddenField();
        hfShowDependence.ID = "hfShowDependence_" + dr["ComponentId"].ToString().Replace("-", "_");
        hfShowDependence.Value = dr["ShowDependency"].ToString();


        dvContainer.Controls.Add(hfDataDependence);
        dvContainer.Controls.Add(hfShowDependence);

        //new


        if (Convert.ToBoolean(dr["IsHidden"]))
            dvContainer.Style.Add("display", "none");

        return dvContainer;
    }


    private HtmlGenericControl BindOtherType(DataRow dr, DataTable Parent, DataTable drDATA = null)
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

            lbl.ID = "lbltxt_" + dr["ComponentId"].ToString().Replace("-", "_");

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
                if (editableTextbox)
                    flp.Enabled = true;
                else
                    flp.Enabled = false;
                flp.ID = dr["ComponentId"].ToString().Replace("-", "_");
                if (LablePlace == 1)
                {
                    if (Convert.ToBoolean(dr["IsRequired"].ToString()) && (Value==null || Value==""))
                    {
                        RequiredFieldValidator rq = new RequiredFieldValidator();
                        rq.Display = ValidatorDisplay.Dynamic;
                        rq.ControlToValidate = flp.ID;
                        rq.ForeColor = Color.Red;
                        rq.Text = "*";
                        rq.ValidationGroup = "confirmFB" + ClientID;
                        rq.ID = "rv_" + flp.ID.Replace("-", "_");
                        dvContainer.Controls.Add(rq);
                    }
                }
                HiddenField hfFileCheck = new HiddenField();
                hfFileCheck.ID = "CheckFile_" + dr["ComponentId"].ToString().Replace("-", "_");
                if (Convert.ToBoolean(dr["IsRequired"].ToString()))
                {
                    hfFileCheck.Value = "1";
                }
                else
                    hfFileCheck.Value = "0";

                dvContainer.Controls.Add(hfFileCheck);
                dvContainer.Controls.Add(flp);

                HiddenField hfSize = new HiddenField();
                hfSize.ID = "hfSize_" + dr["ComponentId"].ToString().Replace("-", "_");
                hfSize.Value = dr["Value2"].ToString();

                HiddenField hfEx = new HiddenField();
                hfEx.ID = "hfEx_" + dr["ComponentId"].ToString().Replace("-", "_");
                hfEx.Value = dr["Value1"].ToString();

                Label lblflpmsg = new Label();
                lblflpmsg.ID = "lblflpmsg_" + dr["ComponentId"].ToString().Replace("-", "_");
                lblflpmsg.Style.Add("color", "red");
                dvContainer.Controls.Add(lblflpmsg);
                dvContainer.Controls.Add(hfEx);
                dvContainer.Controls.Add(hfSize);
                try
                {
                    if (Value != null)
                    {
                        
                        System.Web.UI.WebControls.Image img = new System.Web.UI.WebControls.Image();
                        img.ImageUrl = "~/Upload/FileUpload/FormBuilder/" + Value;
                        img.Width = Unit.Percentage(50); 
                        dvContainer.Controls.Add(img);
                        
                    }
                }
                catch { }
                if (LablePlace == 2)
                {
                    if (Convert.ToBoolean(dr["IsRequired"].ToString()))
                    {
                        RequiredFieldValidator rq = new RequiredFieldValidator();
                        rq.Display = ValidatorDisplay.Dynamic;
                        rq.ControlToValidate = flp.ID;
                        rq.ForeColor = Color.Red;
                        rq.Text = "*";
                        rq.ID = "rv_" + flp.ID.Replace("-", "_");
                        rq.ValidationGroup = "confirmFB" + ClientID;
                        dvContainer.Controls.Add(rq);
                    }
                }

            }


            if (Type == "20")//date
            {
                DatePicker txtdate = new DatePicker();
                CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
                if (CultureInfo.CurrentCulture.Name == "en-US")
                {
                    txtdate.CalendarType = CalendarType.Gregorian;//persian
                    txtdate.Attributes.Add("lang", "en");
                    txtdate.Attributes.Add("placeholder", "Click the icon"); // آیکون را کلیک نمایید
                    txtdate.ToolTip = "Click on the icon to select"; //  برای انتخاب روی آیکون کلیک نمایید
                }
                else
                {
                    txtdate.CalendarType = CalendarType.Persian;//persian
                    txtdate.Attributes.Add("lang", "fa");
                    txtdate.Attributes.Add("placeholder", "آیکون را کلیک نمایید"); // آیکون را کلیک نمایید
                    txtdate.ToolTip = " برای انتخاب روی آیکون کلیک نمایید"; //  برای انتخاب روی آیکون کلیک نمایید

                }

                txtdate.MaxLength = 10;
                txtdate.ShowWeekNumbers = false;
                txtdate.ShowOthers = false;
          

                txtdate.ID = dr["ComponentId"].ToString().Replace("-", "_");
                if (editableTextbox)
                    txtdate.Enabled = true;
                else
                    txtdate.Enabled = false;
                try
                {
                    if (Value != null)
                        txtdate.Text = Value;
                }
                catch { }

                if (LablePlace == 1)
                {
                    if (Convert.ToBoolean(dr["IsRequired"].ToString()))
                    {
                        RequiredFieldValidator rq = new RequiredFieldValidator();
                        rq.Display = ValidatorDisplay.Dynamic;
                        rq.ControlToValidate = txtdate.ID;
                        rq.ForeColor = Color.Red;
                        rq.Text = "*";
                        rq.ID = "rv_" + txtdate.ID.Replace("-", ""); ;
                        rq.ValidationGroup = "confirmFB" + ClientID;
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
                        rq.ID = "rv_" + txtdate.ID.Replace("-", ""); ;
                        rq.ValidationGroup = "confirmFB" + ClientID;
                        dvContainer.Controls.Add(rq);
                    }
                }
            }

            if (Convert.ToBoolean(dr["IsHidden"]))
                dvContainer.Style.Add("display", "none");

            if (Type == "29")//captcha
            {

                TextBox txtcap = new TextBox();

                System.Web.UI.WebControls.Image ImgCaptcha = new System.Web.UI.WebControls.Image();
                ImgCaptcha.ID = "Img_Captcha";
                // ImgCaptcha.Attributes.Add("class", "FB-ImgCaptcha");
                //ImgCaptcha.ImageUrl = "~/GenerateCaptcha.ashx";
                ImgCaptcha.Attributes.Add("class", "captcha");
                Button btRefresh = new Button();
                // btRefresh.Attributes.Add("class", "FB-BtnCaptcha");
                btRefresh.Click += new EventHandler(btnReGenerate_Click);

                // Module_GenerateCap captcha = (Module_GenerateCap)Page.LoadControl("~/Module/GenerateCap.ascx");
                btRefresh.Attributes.Add("class", "Refresh");

                txtcap.ID = "Txt_Captcha";
                btRefresh.ToolTip = "Refresh";

                // dvContainer.Controls.Add(captcha);
                txtcap.Attributes.Add("class", "input-cap form-control");
                if (!IsPostBack)
                {
                    var GuID = Guid.NewGuid().ToString().Substring(0, 6);

                    while (GuID == Guid.Empty.ToString())
                        GuID = Guid.NewGuid().ToString().Substring(0, 6);

                    Session["captcha"] = GuID;
                    ImgCaptcha.ImageUrl = "~/GenerateCaptcha.ashx?c=" + GuID;
                }

                dvContainer.Controls.Add(lbl);
                if (LablePlace == 1)
                {
                    RequiredFieldValidator rq = new RequiredFieldValidator();
                    rq.Display = ValidatorDisplay.Dynamic;
                    rq.ControlToValidate = txtcap.ID;
                    rq.ID = "rv_" + txtcap.ID.Replace("-", ""); ;
                    rq.ForeColor = Color.Red;
                    rq.Text = "*";
                    rq.ValidationGroup = "confirmFB" + ClientID;
                    dvContainer.Controls.Add(rq);
                }
                dvContainer.Controls.Add(ImgCaptcha);
                dvContainer.Controls.Add(btRefresh);

                dvContainer.Controls.Add(txtcap);
                if (LablePlace == 2)
                {
                    RequiredFieldValidator rq = new RequiredFieldValidator();
                    rq.Display = ValidatorDisplay.Dynamic;
                    rq.ControlToValidate = txtcap.ID;
                    rq.ID = "rv_" + txtcap.ID.Replace("-", ""); ;
                    rq.ForeColor = Color.Red;
                    rq.Text = "*";
                    rq.ValidationGroup = "confirmFB" + ClientID;
                    dvContainer.Controls.Add(rq);
                }



                hfHavCaptcha.Value = "1";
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
                hf.ID = "hf." + dr["ComponentId"].ToString().Replace("-", "_");
                dvContainer.Controls.Add(hf);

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
            if (Type == 1 || Type == 17)
                return "col-md-12 col-sm-12 col-xs-12"; /*col-lg-3 p-0 pe-lg-2 mb-lg-0 mb-2*/
            if (Type == 2)
                return "col-md-6 col-sm-6 col-xs-12";  //col-lg-6 p-0 pe-lg-2 mb-lg-0 mb-2"";
            if (Type == 3)
                return "col-md-4 col-sm-12 col-xs-12"; //col-lg-4 p-0 pe-lg-2 mb-lg-0 mb-2"";
        }
        return NameClass(TypeParent, 0);
    }

    private HtmlGenericControl BindTextBox(DataRow dr, DataTable Parent, DataTable drDATA = null)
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
        txt.ID = dr["ComponentId"].ToString().Replace("-", "_");
        if (editableTextbox)
            txt.Enabled = true;
        else
            txt.Enabled = false;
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


        //   //////////////////////////////////////////////////////LablePlace
        if (Convert.ToInt16(dr["LabelPlace"]) != 0)//پیش فرض فرم
            LablePlace = Convert.ToInt16(dr["LabelPlace"]);
        else
            LablePlace = Convert.ToInt16(Parent.Rows[0]["LabelPlace"]);
        //   /////////////////////////////////////////////////////////LablePlace

        //   //////////////////////////////////////////////////////DescPlace
        if (Convert.ToInt16(dr["DescPlace"]) != 0)//پیش فرض فرم
            DescPlace = Convert.ToInt16(dr["DescPlace"]);
        else
            DescPlace = Convert.ToInt16(Parent.Rows[0]["DescPlace"]);
        //   /////////////////////////////////////////////////////////DescPlace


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
                RequiredFieldValidator rfv = new RequiredFieldValidator();
                rfv.ControlToValidate = dr["ComponentId"].ToString().Replace("-", "_");
                rfv.ErrorMessage = "*";
                rfv.ID = "rv_" + dr["ComponentId"].ToString().Replace("-", "");
                rfv.ValidationGroup = "confirmFB" + ClientID;
                rfv.Text = "*";
                rfv.Attributes.Add("class", "FB-Rq");
                rfv.ForeColor = Color.Red;
                rfv.Display = ValidatorDisplay.Dynamic;
                string sss = "rv_" + dr["ComponentId"].ToString().Replace("-", "_");
                dvContainer.Controls.Add(rfv);
            }
        }
        dvContainer.Controls.Add(txt);
        if (LablePlace == 2)
        {
            if (Convert.ToBoolean(dr["IsRequired"].ToString()))
            {
                RequiredFieldValidator rq = new RequiredFieldValidator();
                rq.Display = ValidatorDisplay.Dynamic;
                rq.ID = "rv_" + dr["ComponentId"].ToString().Replace("-", "");
                rq.ControlToValidate = dr["ComponentId"].ToString().Replace("-", "_");
                rq.ForeColor = Color.Red;
                rq.Text = "*";
                rq.ValidationGroup = "confirmFB" + ClientID;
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
        rg.ID = "REV_" + txt.ID;
        rg.ForeColor = Color.Red;
        rg.ValidationGroup = "confirmFB" + ClientID;
        // rg.Attributes.Add("class", "block");
        rg.EnableClientScript = true;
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

                break;

            case ("11")://چند خطی
                txt.TextMode = TextBoxMode.MultiLine;
                if (Value1 != null)
                {
                    CustomValidator rangmax = new CustomValidator();
                    rangmax.ClientValidationFunction = "validateLength" + txt.ID.Replace("_", "");
                    rangmax.ControlToValidate = txt.ID;
                    rangmax.ForeColor = Color.Red;
                    rangmax.ValidationGroup = "confirmFB" + ClientID;
                    //rg.ValidationExpression = @"^[\s\S]{," + Value1 + "}$";
                    //rg.ErrorMessage = " : حداکثر تعداد مجاز کاراکتر" + Value1;
                    //  txt.MaxLength = Convert.ToInt32(Value1);
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "validateLength" + txt.ID.Replace("_", ""), "<script> function " + "validateLength" + txt.ID.Replace("_", "") + "(oSrc, args){ alert(args.Value.length)  args.IsValid = ( args.Value.length <= " + Value1 + ") } </script> ", false);

                }

                break;

            case ("28")://پسورد
                txt.TextMode = TextBoxMode.Password;

                break;

            case ("19")://عدد
                CustomValidator rang = new CustomValidator();
                rang.ClientValidationFunction = "validateLength" + txt.ID.Replace("_", "");
                rang.ControlToValidate = txt.ID;
                rang.ForeColor = Color.Red;
                rang.ValidationGroup = "confirmFB" + ClientID;

                rg.ValidationExpression = @"^[0-9]*$";
                rg.Text = Resources.Resource.NumberValid;
                txt.Attributes.Add("txtType", "1");
                //  rg.Style.Add("padding", "0 5px");

                if (Convert.ToInt16(Parent.Rows[0]["FormType"]) == 2)
                {
                    if (ViewState["Price"] != null)
                    {
                        DataTable dt = (DataTable)ViewState["Price"];
                        DataRow[] drprice = dt.Select(" type=3 and  Id='" + dr["Id"].ToString() + "'");
                        if (drprice.Length > 0)
                        {
                            BindPrice(dr["Id"].ToString(), txt.Text == string.Empty ? "0" : txt.Text);
                        }
                    }
                }
                if (Value1 != null && Value2 != null)
                {

                    //                 function validateLength(oSrc, args){
                    //    args.IsValid = (args.Value.length >= 10 && args.Value.length <= 25);
                    //}
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "validateLength" + txt.ID.Replace("_", ""), "<script> function " + "validateLength" + txt.ID.Replace("_", "") + "(oSrc, args){ args.IsValid = (args.Value.length >= " + Value1 + " && args.Value.length <= " + Value2 + ") } </script> ", false);

                    //rang.MinimumValue = Value1;
                    //rang.MaximumValue = Value2;
                    if (Value1 == Value2)
                        rang.Text = string.Format(Resources.Resource.EnterNumber, Value1);
                    else
                        rang.Text = string.Format(Resources.Resource.EnterNumberForm, Value1, Value2);
                }
                else if (Value1 != null && Value2 == null)
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "validateLength" + txt.ID.Replace("_", ""), "<script> function " + "validateLength" + txt.ID.Replace("_", "") + "(oSrc, args){ args.IsValid = (args.Value.length >= " + Value1 + ") } </script> ", false);


                    //rg.ValidationExpression = @"^[\s\S]{" + Value1 + ",}$";
                    // rg.ValidationExpression = @"d{" + Value1 + ",}$";
                    //rang.MinimumValue = Value1;
                    rang.Text = string.Format(Resources.Resource.MinimumValueForm, Value1);
                }
                else if (Value1 == null && Value2 != null)
                {
                    //rg.ValidationExpression = @"^[\s\S]{," + Value2 + "}$";
                    // rg.ValidationExpression = @"d{," + Value2 + "}$";
                    //rang.MaximumValue = Value2;
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "validateLength" + txt.ID.Replace("_", ""), "<script> function " + "validateLength" + txt.ID.Replace("_", "") + "(oSrc, args){ args.IsValid = ( args.Value.length <= " + Value2 + ") } </script> ", false);

                    rang.Text = string.Format(Resources.Resource.MaximumValueForm, Value2);
                }
                else
                    rang.Enabled = false;
                dvContainer.Controls.Add(rg);
                if (Value1 != null || Value2 != null)
                    dvContainer.Controls.Add(rang);
                //rg.Enabled = false;
                break;

            case ("21")://زمان
                //if (Value1 != null)
                //{
                rg.ValidationExpression = @"[0-9]{2}:[0-9]{2}";
                rg.ErrorMessage = Resources.Resource.FormatTime;
                txt.Attributes.Add("txtType", "2");
                dvContainer.Controls.Add(rg);
                //}
                break;

            case ("22")://وب سایت
                //if (Value1 != null)
                //{
                rg.ValidationExpression = @"(http(s)?://)*([\w-]+\.)+[\w-]+(/[\w- ./?%&amp;=]*)?";
                rg.ErrorMessage = Resources.Resource.FormatMessage;
                txt.Attributes.Add("txtType", "3");
                txt.TextChanged += new EventHandler(Value_SelectedIndexChanged);
                dvContainer.Controls.Add(rg);
                //}
                break;

            case ("23")://ایمیل
                //if (Value1 != null)
                //{
                rg.ValidationExpression = @"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*";
                rg.ErrorMessage = Resources.Resource.FormatMessage;
                txt.Attributes.Add("txtType", "4");
                dvContainer.Controls.Add(rg);
                //}
                break;

            case ("24")://موبایل
                //if (Value1 != null)
                //{
                rg.ValidationExpression = @"09+[\d]{9}";
                rg.ErrorMessage = Resources.Resource.FormatMessage;
                txt.Attributes.Add("txtType", "5");
                dvContainer.Controls.Add(rg);
                //}
                break;

            case ("26")://کد ملی
                //if (Value1 != null)
                //{
                rg.ValidationExpression = @"[\d]{10}";
                //rg.ValidationExpression = @"[\d]{3}+'-'+[\d]{6}+'-'+[\d]{1}";
                rg.ErrorMessage = Resources.Resource.FormatMessage;
                txt.Attributes.Add("txtType", "6");
                dvContainer.Controls.Add(rg);
                // }
                break;
        }



        //   //---------------------------------------------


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


        DataSet dtFields = FormBuilder.SelectFields(Convert.ToInt32(IdForm), null);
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
                                BindPrice(dt.Rows[i]["Id"].ToString(), component.Text, true);
                                xml += "<It><comId>" + dt.Rows[i]["Id"].ToString() + "</comId><val>" + component.Text + "</val></It>";
                            }
                        }
                    }
                    else if (c.GetType() == typeof(DropDownList))
                    {
                        DropDownList component = (DropDownList)c;

                        if (component.SelectedValue != "")
                        {
                            BindPrice(dt.Rows[i]["Id"].ToString(), component.SelectedValue, true);
                            xml += "<It><comId>" + dt.Rows[i]["Id"].ToString() + "</comId><val>" + component.SelectedValue + "</val></It>";
                        }
                    }
                    else if (c.GetType() == typeof(RadioButtonList))
                    {
                        RadioButtonList component = (RadioButtonList)c;
                        if (component.SelectedValue != "")
                        {
                            BindPrice(dt.Rows[i]["Id"].ToString(), component.SelectedValue, true);

                            xml += "<It><comId>" + dt.Rows[i]["Id"].ToString() + "</comId><val>" + component.SelectedValue + "</val></It>";
                        }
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

                            if (hfex.Value != "")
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
                            if (hfsize.Value != "")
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
                            if (hfCheckFile.Value == "1")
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
        System.Diagnostics.Debug.WriteLine("Confirm clicked!");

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
                            if (Fields.ID == "Txt_Captcha")
                            {
                                TextBox txtcap = (TextBox)Fields;

                                if (txtcap.Text != Session["captcha"].ToString())
                                {
                                    lblmsg.Text = Resources.Resource.CaptchaError;
                                    UpdateCaptchaText();


                                    return;
                                }
                                else
                                {

                                    System.Web.UI.WebControls.Image img = (System.Web.UI.WebControls.Image)dvFields.FindControl("Img_Captcha");
                                    var GuID = Guid.NewGuid().ToString().Substring(0, 6);

                                    while (GuID == Guid.Empty.ToString())
                                        GuID = Guid.NewGuid().ToString().Substring(0, 6);

                                    Session["captcha"] = GuID;
                                    img.ImageUrl = "~/GenerateCaptcha.ashx?c=" + GuID;
                                }
                            }
                        }
                    }
                }
            }
        }


        string XML = XmlInfo(null, dvFields, "<Root>");
        string Price = null;
        if (Convert.ToInt16(ViewState["FormType"]) == 2)
        {
            if (hfShowOnlinePrice.Value == "1" || hfShowOnlinePrice.Value == "")
            {
                string Des = " پرداخت مبلغ بابت " + LblFormTitle.Text + ":" + rdPrice.SelectedItem.Text;
                Price = "<d><it><Data>" + ViewState["IdValuePrice"] + "</Data><PaymentId>" + rdPayment.SelectedValue + "</PaymentId><PaymentType>1</PaymentType><FormPriceId>" + rdPrice.SelectedValue + "</FormPriceId><Des>" + Des + "</Des></it></d>";
            }
            else
            {
                if (hfShowOnlinePrice.Value == "2")
                {
                    Confirm.Text = "پرداخت";
                    dvFields.Visible = false;
                    pnlPrice.Visible = true;
                    hfShowOnlinePrice.Value = 1.ToString();
                    return;
                }

                if (hfShowOnlinePrice.Value == "3")
                {
                    BtnBack.Visible = true;

                    Confirm.Visible = false;
                    dvFields.Visible = false;
                    pnlPrice.Visible = true;
                    //  hfShowOnlinePrice.Value = 1.ToString();
                    return;
                }

                if (hfShowOnlinePrice.Value == "4")
                {

                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "showPouppop", "$( \"#" + pnlPrice.ClientID + "\" ).find(\"input\" ).css( \"display\", \"none\" );  $( \"#" + pnlPrice.ClientID + "\" ).dialog({  width: 800, modal: true,});", true);
                    pnlPrice.Visible = true;

                    //  hfShowOnlinePrice.Value = 1.ToString();
                    return;
                }
            }
        }
        XML += "</Root>";
        if (ViewState["Err"] != null)
        {
            if (ViewState["Err"].ToString() == "1")
            {
                ViewState["Err"] = 0;
                return;
            }
        }




        if (XML != "<Root></Root>")
        {
            DataRow Dr_Save = FormBuilderInfo.InsertRow(null, DateTime.Now, Convert.ToInt32(IdForm), XML, Function.GetIntegerValue(Session["UserId"]), null, Price, null);
            if (Dr_Save != null)
            {
                if(Dr_Save[1].ToString()!="")
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')",  Dr_Save[1].ToString()), true);

                if (Dr_Save[3].ToString() != "")
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')", (string.Format(Resources.Resource.DuplicateRecordForm, Dr_Save[3].ToString()))), true);

                else if (Convert.ToBoolean(Dr_Save[0]))
                {

                    if (Convert.ToInt16(ViewState["FormType"]) == 2)
                    {

                        OnlinePayment(Convert.ToInt32(Dr_Save["FormPaymentId"]));

                    }
                    else
                    {
                        // FireOutPut(false);
                        FireOutPut(true, Dr_Save[2].ToString(), Function.GetIntegerValue(Dr_Save[4].ToString()));

                    }
                }
                else
                    FireOutPut(false);
            }
            else
                FireOutPut(false);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')", Resources.Resource.SaveRecordForm), true);
    }

    #region OnlinePayment
    public void OnlinePayment(int IdOrderPayment)
    {
        string domain = "BankForm.aspx";
        string callbackPage = "";
        DataTable dt = Form_Payment.SelectAll(IdOrderPayment);
        callbackPage = Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + (HttpUtility.UrlEncode(Encrypt.EncryptString(IdOrderPayment.ToString(), true)));

        if (dt.Rows.Count > 0)
        {
            Int64 Price = Convert.ToInt32(dt.Rows[0]["Price"].ToString());

            long PriceRial = 0;
            long PriceToman = 0;

            if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 1)//واحد پولی سایت به ریال
            {
                PriceRial = Price;
                PriceToman = Convert.ToInt64(Price.ToString().Substring(0, Price.ToString().Length - 1));
            }

            if (Convert.ToInt32(dt.Rows[0]["PriceType"]) == 2)//واحد پولی سایت به تومان
            {
                PriceToman = Price;
                PriceRial = Convert.ToInt64(Price.ToString() + "0");
            }

            switch (Convert.ToInt32(dt.Rows[0]["BankId"].ToString()))
            {

                #region bank Parsian
                case 2://بانک پارسیان
                    ///گرفتن اطلاعات بانک پارسیان
                    try
                    {
                        #region InsertFish
                        BankParisan.SaleService bParsian = new BankParisan.SaleService();
                        BankParisan.ClientSaleRequestData requestData = new BankParisan.ClientSaleRequestData();
                        requestData.Amount = Convert.ToInt32(PriceRial);
                        requestData.LoginAccount = dt.Rows[0]["PinCode"].ToString();
                        requestData.OrderId = IdOrderPayment;
                        requestData.CallBackUrl = callbackPage;
                        BankParisan.ClientSaleResponseData service = bParsian.SalePaymentRequest(requestData);
                        if (service.Status == 0 && service.Token > 0)
                        {
                            Response.Redirect("https://pec.shaparak.ir/NewIPG/?Token=" + service.Token.ToString());
                        }
                        else
                            throw (new Exception(" خطا در اتصال کد  خطا " + service.Status));
                    }
                    catch(Exception err) {

                        lblmsg.Text = err.Message;
                        lblmsg.Visible = true;
                    }
            
                ///ثبت فیش جهت شارژ پنل
                    #endregion InsertFish
                    break;

                #endregion bank Parsian


                #region Mellat
                case 1:

                    try
                    {
                        string date = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString().PadLeft(2, '0') + DateTime.Now.Day.ToString().PadLeft(2, '0');
                        string time = DateTime.Now.Hour.ToString().PadLeft(2, '0') + DateTime.Now.Minute.ToString().PadLeft(2, '0') + DateTime.Now.Second.ToString().PadLeft(2, '0');
                        BankMelat.PaymentGatewayImplService service1 = new BankMelat.PaymentGatewayImplService();
                        string result = "";
                        try
                        {
                            result = service1.bpPayRequest(Int64.Parse(dt.Rows[0]["Terminal"].ToString()),
                               dt.Rows[0]["PinCode"].ToString(),
                              dt.Rows[0]["Password"].ToString(),
                               IdOrderPayment,
                               PriceRial,
                               date,
                               time,
                               "Data",
                               callbackPage,
                               0);
                        }
                        catch (Exception ex)
                        {
                            lblmsg.Text = " خطا در اتصال کد   ";
                            lblmsg.Visible = true;
                        }


                        String[] resultArray = result.Split(',');

                        if (resultArray[0] == "0")
                        {

                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "dd", "<script language='javascript' type='text/javascript'> postRefId('" + resultArray[1].ToString() + "');</script> ", false);
                        }
                        else
                        {
                            lblmsg.Text = " خطا در اتصال کد  خطا " + resultArray[0];
                            lblmsg.Visible = true;
                        }

                    }
                    catch (Exception err)
                    {


                        lblmsg.Visible = true;
                        lblmsg.Text = "ملت خطا در برقراری ارتباط با بانک" + err.Message;

                    }

                    break;

                #endregion Mellat


                #region ZarinPal
                case 9:

                    try
                    {
                        System.Net.ServicePointManager.Expect100Continue = false;

                        Zarinpal.PaymentGatewayImplementationService zp = new Zarinpal.PaymentGatewayImplementationService();
                        string Authority;

                        int Status = zp.PaymentRequest(dt.Rows[0]["PinCode"].ToString(), Convert.ToInt32(PriceToman), " پرداخت مبلغ " + Convert.ToInt32(PriceToman) + " توسط کاربر با یوزر کد  " + Session["UserId"].ToString().Split('~')[0], "", "", callbackPage, out Authority);

                        if (Status == 100)
                        {
                            Response.Redirect("https://www.zarinpal.com/pg/StartPay/" + Authority);
                        }
                        else
                        {
                            lblmsg.Text = " خطا در اتصال کد خطا " + Status;
                            lblmsg.Visible = true;
                        }

                    }

                    catch (Exception err)
                    {

                        lblmsg.Text = " خطا در اتصال کد خطا " + err.Message;
                        lblmsg.Visible = true;
                    }

                    break;
                #endregion ZarinPal


                #region JahanPay
                case 10:
                    Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ servicejahan = new Jahanpay.JahanPay_cmV6YW9ubGluZS5uZXQ();

                    string statusjaha = servicejahan.requestpayment(dt.Rows[0]["PinCode"].ToString(), PriceToman.ToString(), callbackPage, IdOrderPayment.ToString(), "", "");

                    if (Convert.ToInt64(statusjaha) >= 0)
                        Response.Redirect("http://www.jahanpay.com/pay_invoice/" + statusjaha);
                    else
                    {

                        lblmsg.Text = " خطا در اتصال کد خطا " + statusjaha.ToString();
                        lblmsg.Visible = true;


                    }



                    break;
                #endregion JahanPay

                //تست نشده است

                #region IranZamin
                case 11:

                    string pgwPage = "https://sep.shaparak.ir/Payment.aspx";


                    try
                    {
                        // Session["ResNum"] = fish.ToString();
                        pgwPage += "?Amount=" + PriceRial.ToString() + "&ResNum=" + IdOrderPayment + "&MID=" + dt.Rows[0]["PinCode"].ToString()
                                    + "&RedirectURL=" + callbackPage;

                        Response.Redirect(pgwPage, true);
                    }
                    catch (Exception err)
                    {
                        lblmsg.Text = "خطا در برقراری ارتباط با بانک";
                        lblmsg.Visible = true;

                    }


                    break;
                #endregion IranZamin

            }
        }

    }
    #endregion OnlinePayment

    private void FireOutPut(bool IsSubmit, string Tracking = "", int? currentrow = null)
    {
        DataTable dt = FormBuilderOutput.SelectAllInfo(Convert.ToInt32(IdForm), Function.GetIntegerValue(currentrow));

        if (dt.Rows.Count > 0)
        {
            if (dt.Rows.Count > 0)
            {
                if (IsSubmit)
                {
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsSendSms"]))
                    {
                        string Text = ParsText(dt.Rows[0]["SendSmsText"].ToString(), Tracking);
                        string userMob = dt.Rows[0]["userMob"].ToString();
                        SendSMS(Text, userMob);
                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsSendEmail"]))
                    {
                        string Subject = dt.Rows[0]["SendEmailSubject"].ToString();
                        string userEmail = dt.Rows[0]["userEmail"].ToString();
                        string Text = ParsText(dt.Rows[0]["SendSmsText"].ToString(), Tracking);
                        SendEmail(Subject, Text, userEmail);
                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsSendEmailAdmin"]))
                    {
                        string Subject = dt.Rows[0]["EmailSubjectAmin"].ToString();
                        string userEmail = dt.Rows[0]["EmailsAdmin"].ToString();
                        string Text = ParsText(dt.Rows[0]["EmailTextAmin"].ToString(), Tracking);
                        SendEmail(Subject, Text, userEmail);
                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsSendSmsAdmin"]))
                    {
                        string Text = ParsText(dt.Rows[0]["SmsTextAmin"].ToString(), Tracking);
                        string userMob = dt.Rows[0]["MobilesAdmin"].ToString();
                        SendSMS(Text, userMob);
                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsMsgShow"]))
                    {
                        string Text = ParsText(dt.Rows[0]["MsgShowText"].ToString(), Tracking);
                        if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsSendUrl"]))
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("alert('{0}');location.href='{1}';", Text.Replace("\r", "\\r").Replace("\n", "\\n"), dt.Rows[0]["Url"].ToString()), true);
                        else
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("alert('{0}')", Text.Replace("\r", "\\r").Replace("\n", "\\n")), true);

                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsSendUrl"]) && !Function.GetNotNullBooleanValue(dt.Rows[0]["IsMsgShow"]))
                    {
                        string Url = dt.Rows[0]["Url"].ToString();
                        Response.Redirect(Url);
                    }
                }
                else
                {
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsErrEmail"]))
                    {
                        string Subject = dt.Rows[0]["ErrEmailTitle"].ToString();
                        string userEmail = dt.Rows[0]["ErrEmails"].ToString();
                        string Text = ParsText(dt.Rows[0]["ErrEmailText"].ToString(), Tracking);
                        SendEmail(Subject, Text, userEmail);
                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsErrSmsAdmin"]))
                    {
                        string Text = ParsText(dt.Rows[0]["ErrSmsMob"].ToString(), Tracking);
                        string userMob = dt.Rows[0]["ErrSmsMob"].ToString();
                        SendSMS(Text, userMob);
                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsErrMsgShow"]))
                    {
                        string Text = ParsText(dt.Rows[0]["ErrMsgShow"].ToString(), Tracking);
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')", Text.Replace("\r", "\\r").Replace("\n", "\\n")), true);

                    }
                    if (Function.GetNotNullBooleanValue(dt.Rows[0]["IsErrUrl"]))
                    {
                        string Url = dt.Rows[0]["ErrUrl"].ToString();
                        Response.Redirect(Url);
                    }
                }
            }
        }
    }

    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }

    private void SendSMS(string Text, string userMob)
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
        System.Web.UI.WebControls.Image img = (System.Web.UI.WebControls.Image)dvFields.FindControl("Img_Captcha");
        if (img != null)
        {
            var GuID = Guid.NewGuid().ToString().Substring(0, 6);

            while (GuID == Guid.Empty.ToString())
                GuID = Guid.NewGuid().ToString().Substring(0, 6);

            Session["captcha"] = GuID;



            img.ImageUrl = "~/GenerateCaptcha.ashx?c=" + GuID;

        }

    }
    protected void BtnBack_Click(object sender, EventArgs e)
    {
        Confirm.Visible = true;
        dvFields.Visible = true;
        pnlPrice.Visible = false;
        BtnBack.Visible = false;
    }


   
}
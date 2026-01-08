using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.Text;
using DevExpress.Web.ASPxHtmlEditor;
using System.Linq;
using System.Collections.Generic;
using System.Web;
using System.Collections.Specialized;
using System.Net;
using System.Text.RegularExpressions;

public partial class Admin_Product : System.Web.UI.Page
{
    static DataTable sdt = new DataTable();
    private bool? InsertByUser
    {
        get
        {
            if (ViewState["InsertByUser"] != null && ViewState["InsertByUser"].ToString() != string.Empty)
                return Convert.ToBoolean(ViewState["InsertByUser"].ToString());
            else
                return null;
        }
        set { ViewState["InsertByUser"] = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        Wizard1.PreRender += new EventHandler(Wizard1_PreRender);
        txtDescriptin.SettingsHtmlEditing.AllowFormElements = true;
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        if (rpParent.Items.Count > 0)
        {
            foreach (RepeaterItem item in rpParent.Items)
            {
                //DataTable dt = ProductDetail.SelectProductDetailParentResult(Convert.ToInt32(Request.QueryString["IdParent"]));
                //if (dt.Rows.Count > 0)
                //{
                //    ViewState["PrDetail"] = dt;
                //}
                Repeater rp = (Repeater)item.FindControl("rpPChield");
                foreach (RepeaterItem itch in rp.Items)
                {
                    CheckBox chbImactPrice2 = (CheckBox)itch.FindControl("chbImactPrice");
                    Repeater rpval = (Repeater)itch.FindControl("rpValue");
                    foreach (RepeaterItem itemval in rpval.Items)
                    {
                        DropDownList ddlPriceType = itemval.FindControl("ddlPriceChange") as DropDownList;
                        if (!chbImactPrice2.Checked)
                        {
                            TextBox txtcount = (TextBox)itemval.FindControl("txtcount");
                            if (txtcount != null)
                            {
                                txtcount.Style.Add("display", "none");
                                TextBox txtPrice = (TextBox)itemval.FindControl("txtPrice");
                                txtPrice.Style.Add("display", "none");
                                ddlPriceType.Style.Add("display", "none");
                            }
                        }
                        else
                        {
                            CheckBox chbSelect = (CheckBox)itemval.FindControl("chbSelect");
                            if (chbSelect.Checked)
                            {
                                TextBox txtcount = (TextBox)itemval.FindControl("txtcount");
                                if (txtcount != null)
                                {
                                    txtcount.Style.Remove("display");
                                    TextBox txtPrice = (TextBox)itemval.FindControl("txtPrice");
                                    txtPrice.Style.Remove("display");
                                    ddlPriceType.Style.Remove("display");
                                }
                            }
                        }
                    }
                }
            }
        }
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 52))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectProviderPermission(Int32.Parse(Session["Admin"].ToString()), 52);
                    divPrice.Visible = Check(dtpermisson, 79);
                    ChbIsActive.Checked = divShowPro.Visible = Check(dtpermisson, 80);
                }
            }
            else if (bool.Parse(Session["IsSysAdmin"].ToString()) && Request["Id"].ToString() == string.Empty)
                ChbIsActive.Checked = true;

            BindLevel();
            PageDrop();
            DataRow[] drp = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Price" }).Select("Value1=True");
            if (drp.Length > 0)
                lblPrice.Text = drp[0]["Name"].ToString();
            ViewState["Detail"] = "0";
            if (Request["Id"] != "")
            {
                btnConfirmDesc.Visible = true;
                btnConfirm.Visible = true;
                BindData();
            }
            else if (!divPrice.Visible)
                txtPrice.Text = "0";

            if (Request["Id"] == "")
                hfCat.Value = Request["IdParent"].ToString() + "-" + Request["CIndex"].ToString() + "-" + Request["dIndex"].ToString();

            if (ViewState["Detail"].ToString() == "0")
            {
                DataTable dt = ProductDetail.SelectProductDetailParentResult(Convert.ToInt32(Request.QueryString["IdParent"]));
                if (dt.Rows.Count > 0)
                {
                    ViewState["PrDetail"] = dt;
                }
                else
                {
                    ViewState["DeletStep"] = true;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "UpdateMsg", "CheckCheckBox();", true);
            }
            if (Request["opr"] != null && Request["opr"] != string.Empty && Request["opr"].ToString() == "Copy")
                txtTitle.Text = string.Empty;
        }
        if (Function.GetBooleanValue(ViewState["DeletStep"]) == true)
            Wizard1.WizardSteps.Remove(this.WizardStep3);
    }
    protected bool Check(DataTable dtpermisson, int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        string CategoryID = Request["IdParent"].ToString();
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString() && ((Int32)x["CategoryId"]).ToString() == CategoryID) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
    protected void Wizard1_PreRender(object sender, EventArgs e)
    {
        Repeater SideBarList = Wizard1.FindControl("HeaderContainer").FindControl("SideBarList") as Repeater;
        SideBarList.DataSource = Wizard1.WizardSteps;
        SideBarList.DataBind();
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
    public DataTable Split(string Value)
    {
        DataTable table = new DataTable();
        table.Columns.Add("Value", typeof(string));
        char[] charecter = new char[] { ',', '،' };

        string[] items = Value.Split(charecter);
        for (int i = 0; i < items.Length; i++)
        {
            table.Rows.Add(items[i]);
        }
        return table;
    }
    public void PageDrop()
    {
        try
        {
            DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Comment" });
            drpComment.DataSource = dt;
            drpComment.DataTextField = "Name";
            drpComment.DataValueField = "Value";
            drpComment.DataBind();

            DataTable dtUnit = Portal.UnitOfProduct.SelectAll(null, null, new object[] { });
            drpUnitOfProduct.DataSource = dtUnit;
            drpUnitOfProduct.DataTextField = "Title";
            drpUnitOfProduct.DataValueField = "Id";
            drpUnitOfProduct.DataBind();
          //  drpUnitOfProduct.Items.Insert(0, new ListItem(" انتخاب کنید", ""));


            DataTable Dt_Category = Category.SelectField(Convert.ToInt32(Request.QueryString["IdParent"]));
            lblGroup.Text = Dt_Category.Rows[0]["Title"].ToString();
        }
        catch { }

    }
    public void BindData()
    {
        DataTable Dt_Product = Product.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Product.Rows.Count > 0)
        {
            chkLogIn.Checked = Function.GetNotNullBooleanValue(Dt_Product.Rows[0]["OnlyLoginUser"]);
            txtTitle.Text = Function.GetNullString(Dt_Product.Rows[0]["Title"]);
            txtSummery.Text = Dt_Product.Rows[0]["Summery"].ToString().Replace("\r\n", Environment.NewLine);
            txtDescriptin.Html = Function.GetNullString(Dt_Product.Rows[0]["Descriptin"]);
            txtPrice.Text = Function.GetNullString(Dt_Product.Rows[0]["Price"]);
            ChbIsActive.Checked = Function.GetNotNullBooleanValue(Dt_Product.Rows[0]["IsActive"]);
            drpComment.SelectedValue = Function.GetNullString(Dt_Product.Rows[0]["ComentId"]);
            drpUnitOfProduct.SelectedValue = Function.GetNullString(Dt_Product.Rows[0]["UnitOfProductId"]);
            txtProductCount.Text = Function.GetNullString(Dt_Product.Rows[0]["ProductCount"]);
            InsertByUser = Function.GetBooleanValue(Dt_Product.Rows[0]["InsertByUser"]);
            if (InsertByUser != null && Convert.ToBoolean(InsertByUser))
            {
                divStatus.Visible = true;
                txtAdminDesc.Text = Dt_Product.Rows[0]["AdminDescription"].ToString();
                txtEditSugg.Text = Dt_Product.Rows[0]["EditFieldSuggestion"].ToString();
                rdbStatus.SelectedValue = Dt_Product.Rows[0]["Status"].ToString();
            }

            if (!string.IsNullOrEmpty(Dt_Product.Rows[0]["ProductCount"].ToString()))
            {
                if (Convert.ToInt32(Dt_Product.Rows[0]["ProductCount"]) < 0)
                {
                    txtProductCount.Text = "0";
                    lblOrderCountMsg.Text = Math.Abs(Convert.ToInt32(Dt_Product.Rows[0]["ProductCount"])).ToString() + "محصول سفارشی بدلیل ناموجود بودن کالا ";
                    HfOrderCountMsg.Value = Function.GetNullString(Dt_Product.Rows[0]["ProductCount"]);
                }
            }

            txtKeyword.Text = Function.GetNullString(Dt_Product.Rows[0]["Keyword"]);
            ChbActivebuy.Checked = Function.GetNotNullBooleanValue(Dt_Product.Rows[0]["IsActiveBuy"]);
            if (ChbActivebuy.Checked == false)
                RqvPrice.Enabled = false;

            ChbComingSoon.Checked = Function.GetNotNullBooleanValue(Dt_Product.Rows[0]["ComingSoon"]);
           // ChbFileMode.Checked = Function.GetNotNullBooleanValue(Dt_Product.Rows[0]["FileMode"]);////
            ChbIsgild.Checked = Function.GetNotNullBooleanValue(Dt_Product.Rows[0]["Isgild"]);
            ChbIsServices.Checked = Function.GetNotNullBooleanValue(Dt_Product.Rows[0]["IsServices"]);
            ChbSpecial.Checked = Function.GetNotNullBooleanValue(Dt_Product.Rows[0]["IsSpecial"]);
            chbOrderIsActive.Checked = Function.GetNotNullBooleanValue(Dt_Product.Rows[0]["OrderIsActive"]);
            txtprepareTime.Text = Function.GetNullString(Dt_Product.Rows[0]["prepareTime"]);
            txtMinOrder.Text = Function.GetNullString(Dt_Product.Rows[0]["MinOrder"]);

            string[] strLevel = Function.GetNullString(Dt_Product.Rows[0]["LevelIds"]).Split(',');
            for (int i = 0; i < lstLevels.Items.Count; i++)
            {
                foreach (string str in strLevel)
                    if (lstLevels.Items[i].Value == str)
                        lstLevels.Items[i].Selected = true;
            }
        }
    }
    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        //Detail.Controls.Clear();
        //// createComponetPgeLoad(Function.GetIntegerValue(Request.QueryString["Id"]));
        //   createComponetPgeLoad(Function.GetNotNullIntegerValue(Request.QueryString["Id"]), drpCategory.SelectedValue);
    }
    protected void Wizard1_NextButtonClick(object sender, WizardNavigationEventArgs e)
    {
        if (e.NextStepIndex == 2)
        {
            if (ViewState["Detail"].ToString() == "0")
            {
                rpParent.DataSource = (DataTable)ViewState["PrDetail"];
                rpParent.DataBind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "UpdateMsg", "CheckCheckBox();", true);
            }
        }
    }
    protected void rpParent_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataTable dt = ProductDetail.SelectProductDetailResult(Convert.ToInt32(Request.QueryString["IdParent"]), Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(Request.QueryString["Id"]));
            Repeater rp = (Repeater)e.Item.FindControl("rpPChield");
            rp.DataSource = dt;
            rp.DataBind();
        }
    }
    protected void rpPChield_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            //DropDownList drpValueList = (DropDownList)e.Item.FindControl("drpValueList");
            HtmlGenericControl dvMain = (HtmlGenericControl)e.Item.FindControl("dvMain");
            PlaceHolder plc = (PlaceHolder)e.Item.FindControl("plcType");
            if (Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsShow")))
            {
                switch (Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Type")))
                {
                    case 1:
                        TextBox txtValue = (TextBox)e.Item.FindControl("txtValue");
                        //txtValue.ID = "txtValue_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        if (DataBinder.Eval(e.Item.DataItem, "TextType").ToString() == "5")
                        {
                            txtValue.TextMode = TextBoxMode.MultiLine;
                            txtValue.Rows = 3;
                        }

                        RequiredFieldValidator rqtxtValue = (RequiredFieldValidator)e.Item.FindControl("rqtxtValue");
                        // rqtxtValue.ID = "rqtxtValue_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        rqtxtValue.ControlToValidate = txtValue.ID;
                        rqtxtValue.Visible = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "RequiredField"));

                        RegularExpressionValidator rqmob = (RegularExpressionValidator)e.Item.FindControl("rqmob");
                        //rqmob.ID = "rqmob_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        rqmob.ControlToValidate = txtValue.ID;
                        rqmob.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "3");

                        RegularExpressionValidator rqEmail = (RegularExpressionValidator)e.Item.FindControl("rqEmail");
                        //rqEmail.ID = "rqEmail_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        rqEmail.ControlToValidate = txtValue.ID;
                        rqEmail.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "4");

                        RegularExpressionValidator rqNumber = (RegularExpressionValidator)e.Item.FindControl("rqNumber");
                        //rqNumber.ID = "rqNumber_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        rqNumber.ControlToValidate = txtValue.ID;
                        rqNumber.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "1");
                        txtValue.Visible = true;
                        break;
                    case 2:
                        DropDownList drpValue = (DropDownList)e.Item.FindControl("drpValue");
                        drpValue.Visible = true;
                        HiddenField hfChbValue = (HiddenField)e.Item.FindControl("hfChbValue");
                        if (hfChbValue.Value != string.Empty)
                            drpValue.SelectedValue = Convert.ToInt32(Convert.ToBoolean(hfChbValue.Value)).ToString();
                        break;
                    case 3:
                    case 5:
                        Repeater rep = (Repeater)e.Item.FindControl("rpValue");
                        DataTable dt = ProductDetail.DetailValues_SelectAllDependence(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(Request.QueryString["Id"]), null);
                        dt.Columns.Add("Dependece", typeof(System.String));
                        foreach (DataRow dr in dt.Rows)
                        {
                            dr["Dependece"] = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Dependece"].ToString();
                        }
                        rep.DataSource = dt;
                        rep.DataBind();
                        break;
                        //case 5:
                        //DataTable dt2 = Portal.ProductDetail.DetailValues_SelectAll(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(Request.QueryString["Id"]));
                        //drpValueList.DataSource = dt2;
                        //drpValueList.DataTextField = "ValueName";
                        //drpValueList.DataValueField = "Id";
                        //drpValueList.DataBind();
                        //if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["Dependece"].ToString()) == true)
                        //{
                        //    drpValueList.AutoPostBack = true;
                        //}
                        //drpValueList.Visible = true;
                        //drpSelectValue.Value += drpSelectValue.Value != "" ? ";" : "";
                        //drpSelectValue.Value = drpSelectValue.Value + drpValueList.UniqueID.ToString() + "/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString();
                        //drpValueList.Items.Insert(0, new ListItem(Resources.Resource.Select, null));
                        //DataRow[] foundRows = dt2.Select("PDId > 0");
                        //if (foundRows.Count() != 0)
                        //    drpValueList.SelectedValue = foundRows[0]["Id"].ToString();

                        //bool chbEffect = ((System.Data.DataRowView)(e.Item.DataItem)).Row["ImpactBuy"].ToString() == "True" ? true : false;
                        //if (chbEffect)
                        //{
                        //    TextBox txtcount = (TextBox)e.Item.FindControl("txtcount");
                        //    TextBox txtPrice = (TextBox)e.Item.FindControl("txtPrice");
                        //    txtcount.Style.Add("display", "Inline");
                        //    txtPrice.Style.Add("display", "Inline");
                        //}
                        //break;
                }
                dvMain.Visible = true;
            }
        }
    }
    private void BindLevel()
    {
        try
        {
            DataTable dtLevels = Levels.SelectAll(null, null);
            lstLevels.DataSource = dtLevels;
            lstLevels.DataTextField = "Title";
            lstLevels.DataValueField = "Id";
            lstLevels.DataBind();
        }
        catch { }
    }
    protected void Wizard1_PreviousButtonClick(object sender, WizardNavigationEventArgs e)
    {
        ViewState["Detail"] = rpParent.Items.Count;
    }
    protected void Wizard1_FinishButtonClick(object sender, WizardNavigationEventArgs e)
    {
        SaveInfo();
    }
    public void SaveInfo()
    {
        StringBuilder DetailResualt = new StringBuilder("<root>");
        foreach (RepeaterItem item in rpParent.Items)
        {
            Repeater rp = (Repeater)item.FindControl("rpPChield");

            foreach (RepeaterItem itch in rp.Items)
            {
                HiddenField hfid = (HiddenField)itch.FindControl("hfId");
                HiddenField hfType = (HiddenField)itch.FindControl("hfType");
                CheckBox chbImactPrice = (CheckBox)itch.FindControl("chbImactPrice");
                CheckBox chbEffect = (CheckBox)itch.FindControl("chbEffect");

                switch (Convert.ToInt16(hfType.Value))
                {
                    case 1:
                        TextBox txtValue = (TextBox)itch.FindControl("txtValue");
                       // if (txtValue.Text != "")
                        //{
                            DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
                            DetailResualt.Append("<T>" + txtValue.Text + "</T></it>");
                       // }
                        break;
                    case 2:
                        DropDownList drpValue = (DropDownList)itch.FindControl("drpValue");
                        DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
                        DetailResualt.Append("<Chb>" + drpValue.SelectedItem.Value + "</Chb></it>");
                        break;
                    case 5:
                    case 3:
                        DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
                        DetailResualt.Append("<IP>" + chbImactPrice.Checked + "</IP></it>");
                        Repeater rep = (Repeater)itch.FindControl("rpValue");
                        foreach (RepeaterItem itemValue in rep.Items)
                        {
                            HiddenField hfIdDetail = (HiddenField)itemValue.FindControl("hfIdDetail");
                            CheckBox chbSelect = (CheckBox)itemValue.FindControl("chbSelect");
                            if (chbSelect.Checked)
                            {
                                DetailResualt.Append("<it><PId>" + hfid.Value + "</PId><DId>" + hfIdDetail.Value + "</DId>");
                                if (chbImactPrice.Checked)
                                {
                                    TextBox Price = (TextBox)itemValue.FindControl("txtPrice");
                                    DetailResualt.Append("<IP>" + chbImactPrice.Checked + "</IP>");

                                    DropDownList ddlPriceType = itemValue.FindControl("ddlPriceChange") as DropDownList;
                                    if (Price.Text != "" && Price.Text != "0")
                                    {
                                        string sign = string.Empty;
                                        if (Convert.ToInt32(ddlPriceType.SelectedItem.Value) == Convert.ToInt32(EnumHelper.EnumProductPriceChange.Increse))
                                        {
                                            sign = "-";
                                            if (Convert.ToInt32(Price.Text.Replace(",", "")) > Convert.ToInt32(txtPrice.Text.Replace(",", "")))
                                            {
                                                ScriptManager.RegisterStartupScript(Page, typeof(Page), "BoundryError", string.Format("fail('{0}')", "مبلغ کاهش قیمت کالا باید از مبلغ کالا کمتر باشد"), true);
                                                return;
                                            }
                                        }
                                        DetailResualt.Append("<P>" + sign + Price.Text.Replace(",", "") + "</P>");
                                    }
                                    TextBox txtcount = (TextBox)itemValue.FindControl("txtcount");
                                    if (txtcount.Text != "")
                                        DetailResualt.Append("<C>" + txtcount.Text + "</C>");
                                }
                                DetailResualt.Append("</it>");
                            }
                        }
                        break;
                }
            }
        }
        DetailResualt.Append("</root>");
        int? ProductCount;
        ProductCount = (txtProductCount.Text == "0" && lblOrderCountMsg.Text != "") ? Function.GetIntegerValue(HfOrderCountMsg.Value) : Function.GetIntegerValue(txtProductCount.Text);
        string LevelIds = string.Empty;
        if (!chkAll.Checked)
            for (int i = 0; i < lstLevels.Items.Count; i++)
            {
                if (lstLevels.Items[i].Selected)
                    LevelIds += lstLevels.Items[i].Value + ",";
            }
        string Id = Function.GetNullString(Request["Id"]);
        if (Request["opr"] != null && Request["opr"] != string.Empty && Request["opr"].ToString() == "Copy")
            Id = null;
        DataRow Dr_Save = Product.InsertRow(chkLogIn.Checked, ChbActivebuy.Checked, txtTitle.Text, Convert.ToInt32(Request.QueryString["IdParent"]), txtSummery.Text,
            txtKeyword.Text, txtPrice.Text != "" ? Convert.ToInt64(txtPrice.Text.Replace(",", "")) : 0, ChbIsActive.Checked, Convert.ToInt16(drpComment.SelectedValue),
            Convert.ToInt32(Session["Admin"]), DateTime.Now, ProductCount, ChbSpecial.Checked, ChbIsgild.Checked, ChbIsServices.Checked, txtDescriptin.Html,
            DetailResualt.ToString() == "<root></root>" ? null : DetailResualt.ToString(), chbOrderIsActive.Checked, Function.GetInteger16Value(txtprepareTime.Text),
            ChbComingSoon.Checked, LevelIds, Function.GetIntegerValue(drpUnitOfProduct.SelectedValue), new object[] { "Id", Id, "MinOrder", 
            Function.GetNotNullIntegerValue(txtMinOrder.Text), "InsertByUser", InsertByUser, "AdminDescription", txtAdminDesc.Text,
            "Status", rdbStatus.SelectedItem.Value, "EditFieldSuggestion", txtEditSugg.Text, "FileMode", ChbFileMode.Checked });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                SendSms(Id);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
    protected void ChbActivebuy_CheckedChanged(object sender, EventArgs e)
    {
        if (ChbActivebuy.Checked)
        {
            RqvPrice.Enabled = true;
        }
        else
        {
            RqvPrice.Enabled = false;
        }
    }
    protected void rpValue_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            CheckBox chbImactPrice = (CheckBox)e.Item.NamingContainer.NamingContainer.FindControl("chbImactPrice");
            HiddenField ProductDetailId = (HiddenField)e.Item.NamingContainer.NamingContainer.FindControl("hfId");
            HiddenField Dependence = (HiddenField)e.Item.FindControl("Dependence");
            CheckBox chbSelect = (CheckBox)e.Item.FindControl("chbSelect");
            HiddenField hfId = (HiddenField)e.Item.NamingContainer.NamingContainer.FindControl("hfId");
            bool Id = false;
            DropDownList ddlPrice = (DropDownList)e.Item.FindControl("ddlPriceChange");
            //if (ddlPrice != null)
            //{
            //   ddlPrice.DataSource = EnumHelper.EnumToDataTableByResource(typeof(EnumHelper.EnumProductPriceChange));
            //    ddlPrice.DataTextField = "Desc";
            //    ddlPrice.DataValueField = "Id";
            //    ddlPrice.DataBind();
            //}

            if (chbSelectValue.Value != string.Empty)
                Id = (from i in chbSelectValue.Value.ToString().Split(';') where (i.Split('/')[1].ToString() == ProductDetailId.Value) && (i.Split('/')[2].ToString() == ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()) select new { i }).Any();

            if (Id == false)
            {
                chbSelectValue.Value += chbSelectValue.Value != "" ? ";" : "";
                chbSelectValue.Value += chbSelect.UniqueID.ToString() + "/" + ProductDetailId.Value + "/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString() + "/" + chbSelect.Checked;
            }
            if (Dependence.Value == "True")
            {
                chbSelect.AutoPostBack = true;
            }
            
            TextBox txtcount = (TextBox)e.Item.FindControl("txtcount");
            TextBox txtPrice = (TextBox)e.Item.FindControl("txtPrice");

            if (!chbImactPrice.Checked)
            {
                if (txtcount != null)
                {
                    txtcount.Style.Add("display", "none");
                    txtPrice.Style.Add("display", "none");
                    ddlPrice.Style.Add("display", "none");
                }
            }
            else
            {
                Label lblPDId = (Label)e.Item.FindControl("lblPDId");
                if (lblPDId.Text.Length > 0)
                {
                    txtcount.Style.Add("display", "inline");
                    txtPrice.Style.Add("display", "inline");
                    ddlPrice.Style.Add("display", "inline");
                }
            }
            //TextBox txtcount = (TextBox)e.Item.FindControl("txtcount");
            //CheckBox chselect = (CheckBox)e.Item.FindControl("chbSelect");
            //Label lblPDId = (Label)e.Item.FindControl("lblPDId");

            //    if (lblPDId.Text.Length>0)
            //    {
            //        if (chselect.Checked)
            //        {
            //            txtcount.Style.Add("display", "inline");
            //            TextBox txtPrice = (TextBox)e.Item.FindControl("txtPrice");
            //            txtPrice.Style.Add("display", "inline");
            //        }
            //    }
            //}
        }
    }
    protected void rpPChield_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Add")
        {
            //   Repeater row = (Repeater)((ImageButton)e.CommandSource).NamingContainer;
            ImageButton bt = (ImageButton)e.Item.FindControl("btnAdd");
            HiddenField hf = (HiddenField)e.Item.FindControl("hfTextType");
            hfProductDetailAddId.Value = e.CommandArgument.ToString();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenValue('{0}','{1}','{2}')", e.CommandArgument.ToString(), bt.ClientID, hf.Value), true);
        }
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            foreach (RepeaterItem item in rpParent.Items)
            {
                Repeater rp = (Repeater)item.FindControl("rpPChield");
                foreach (RepeaterItem itch in rp.Items)
                {
                    HiddenField hfType = (HiddenField)itch.FindControl("hfType");
                    DropDownList drpValueList = (DropDownList)itch.FindControl("drpValueList");
                    HtmlGenericControl dvMain = (HtmlGenericControl)itch.FindControl("dvMain");
                    PlaceHolder plc = (PlaceHolder)itch.FindControl("plcType");

                    switch (Convert.ToInt32(hfType.Value))
                    {
                        case 3:
                        case 5:
                            HiddenField hfid = (HiddenField)itch.FindControl("hfId");
                            HiddenField hfTextType = (HiddenField)itch.FindControl("hfTextType");
                            HiddenField Dependence = (HiddenField)itch.FindControl("hfDependeci");
                            CheckBox chbImactPrice = (CheckBox)itch.FindControl("chbImactPrice");
                            string depndenceValue = "";
                            Repeater rep = (Repeater)itch.FindControl("rpValue");
                            DataTable dt = null;
                            dt = new DataTable();

                            if (hfTextType.Value.ToString() != "0")
                            {
                                foreach (RepeaterItem itch2 in rp.Items)
                                {
                                    Repeater rep2 = (Repeater)itch2.FindControl("rpValue");
                                    HiddenField hfid2 = (HiddenField)itch2.FindControl("hfId");
                                    bool ret = false;
                                    if (hfTextType.Value == hfid2.Value)
                                    {
                                        foreach (RepeaterItem rpValue in rep2.Items)
                                        {
                                            CheckBox chselect = (CheckBox)rpValue.FindControl("chbSelect");
                                            HiddenField hfid0 = (HiddenField)rpValue.FindControl("hfIdDetail");
                                            if (chselect.Checked)
                                            {
                                                depndenceValue = hfid0.Value;
                                                ret = true;
                                                break;
                                            }
                                        }
                                        if (ret)
                                            break;
                                    }
                                }
                                dt = ProductDetail.DetailValues_SelectAllDependence(Convert.ToInt32(hfid.Value), Function.GetIntegerValue(Request.QueryString["Id"]), Int32.Parse(depndenceValue));
                            }
                            else
                                dt = ProductDetail.DetailValues_SelectAllDependence(Convert.ToInt32(hfid.Value), Function.GetIntegerValue(Request.QueryString["Id"]), null);

                            dt.Columns.Add("Dependece", typeof(System.String));
                            foreach (RepeaterItem rpValue in rep.Items)
                            {
                                CheckBox chselect = (CheckBox)rpValue.FindControl("chbSelect");
                                HiddenField hfid0 = (HiddenField)rpValue.FindControl("hfIdDetail");

                                foreach (DataRow dr in dt.Rows)
                                {
                                    if (hfid0.Value.ToString() == dr["Id"].ToString())
                                    {
                                        if (chselect.Checked)
                                            dr["PDId"] = "1";
                                        dr["Dependece"] = Dependence.Value;
                                        dr[3] = chselect.Checked == true ? 1 : 0;
                                        break;
                                    }
                                }
                            }

                            sdt = dt;
                            rep.DataSource = sdt;
                            rep.DataBind();
                            break;
                    }
                    dvMain.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
        }
    }
    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        int? ProductCount;
        ProductCount = (txtProductCount.Text == "0" && lblOrderCountMsg.Text != "") ? Function.GetIntegerValue(HfOrderCountMsg.Value) : Function.GetIntegerValue(txtProductCount.Text);
        string LevelIds = string.Empty;
        if (!chkAll.Checked)
            for (int i = 0; i < lstLevels.Items.Count; i++)
            {
                if (lstLevels.Items[i].Selected)
                    LevelIds += lstLevels.Items[i].Value + ",";
            }
        string Id = Function.GetNullString(Request.QueryString["Id"].ToString());
        int? CopyId = -1;
        if (Request["opr"] != null && Request["opr"] != string.Empty && Request["opr"].ToString() == "Copy")
        {
            CopyId = Convert.ToInt32(Request["Id"].ToString());
            Id = null;
        }
        DataRow Dr_Save = Product.InsertRow(chkLogIn.Checked, ChbActivebuy.Checked, txtTitle.Text, Convert.ToInt32(Request.QueryString["IdParent"]), txtSummery.Text, 
            txtKeyword.Text, txtPrice.Text != "" ? Convert.ToInt64(txtPrice.Text.Replace(",", "")) : 0, ChbIsActive.Checked, Convert.ToInt16(drpComment.SelectedValue), 
            Convert.ToInt32(Session["Admin"]), DateTime.Now, ProductCount, ChbSpecial.Checked, ChbIsgild.Checked, ChbIsServices.Checked, txtDescriptin.Html, "", 
            chbOrderIsActive.Checked, Function.GetInteger16Value(txtprepareTime.Text), ChbComingSoon.Checked, LevelIds, 
            Function.GetIntegerValue(drpUnitOfProduct.SelectedValue), new object[] { "Id", Id, "CopyId", CopyId, "InsertByUser", InsertByUser, "MinOrder", 
            Function.GetNotNullIntegerValue(txtMinOrder.Text), "SaveFirstPage", true, "KeywordType", (int)Portal.EnumHelper.EnumTableType.Product, "AdminDescription", 
            txtAdminDesc.Text, "Status", rdbStatus.SelectedItem.Value, "FileMode", ChbFileMode.Checked });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                SendSms(Id);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
    protected void drpValueList_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList control = (DropDownList)sender;
        string Id = (from i in drpSelectValue.Value.ToString().Split(';') where i.Split('/')[0].ToString() == control.UniqueID.ToString() select new { i }).SingleOrDefault().i;

        if (control.SelectedValue != "" && Function.GetIntegerValue(control.SelectedValue) != null)
        {
            bindDependence(drpSelectValue.Value, Convert.ToInt32(Id.Split('/')[1]), control.SelectedValue);
        }
        if (control.SelectedValue == "")
        {
            DataTable dt = Portal.ProductDetail.DetailValues_SelectAllDependence(Convert.ToInt32(Id.Split('/')[1]), Function.GetIntegerValue(Request.QueryString["Id"]), null);
            control.DataSource = dt;
            control.DataTextField = "ValueName";
            control.DataValueField = "Id";
            control.DataBind();
        }
    }
    protected void chbSelect_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox control = (CheckBox)sender;

        var Value = (from i in chbSelectValue.Value.ToString().Split(';') where i.Split('/')[0].ToString() == control.UniqueID.ToString() select new { i }).FirstOrDefault();
        if (Value != null)
        {
            string Id = Value.i;
            string newId = string.Empty;
            if (control.Checked)
            {
                newId = Id.Replace("False", "True");
            }
            else
            {
                newId = Id.Replace("True", "False");
            }
            chbSelectValue.Value = chbSelectValue.Value.ToString().Replace(Id, newId);
            bindDependence(chbSelectValue.Value, Convert.ToInt32(Id.Split('/')[1]), Id.Split('/')[2]);
        }
    }
    protected void bindDependence(string SelectControl, int productDetailId, string SelectedValue)
    {
        DataTable dtDependence = Portal.ProductDetail.ProductDetail_SelectDependence(productDetailId);
        foreach (RepeaterItem itemParent in rpParent.Items)
        {
            Repeater rp = (Repeater)itemParent.FindControl("rpPChield");
            foreach (RepeaterItem item in rp.Items)
            {
                if (item.ItemType == ListItemType.AlternatingItem || item.ItemType == ListItemType.Item)
                {
                    foreach (DataRow dr in dtDependence.Rows)
                    {
                        var Id = (from i in SelectControl.ToString().Split(';') where i.Split('/')[1].ToString() == dr["Id"].ToString() select new { i }).ToList();
                        if (Id[0].ToString().Split('/')[0].Contains(item.UniqueID))
                        {
                            HiddenField hfType = (HiddenField)item.FindControl("hfType");
                            //if (hfType.Value == "5")
                            //{
                            //    DropDownList drpValueList = (DropDownList)item.FindControl("drpValueList");
                            //    DataTable dt = Portal.ProductDetail.DetailValues_Dependence_Admin(Convert.ToInt32(SelectedValue), Convert.ToInt32(dr["Id"].ToString()),Function.GetIntegerValue(Request.QueryString["Id"]));
                            //    drpValueList.DataSource = dt;
                            //    drpValueList.DataTextField = "ValueName";
                            //    drpValueList.DataValueField = "Id";
                            //    drpValueList.DataBind();
                            //    drpValueList.Visible = true;
                            //    drpValueList.Items.Insert(0, new ListItem(Resources.Resource.Select, null));
                            //    CheckBox chbEffect = (CheckBox)item.FindControl("chbEffect");
                            //    if (chbEffect.Checked)
                            //    {
                            //        TextBox txtcount = (TextBox)item.FindControl("txtcount");
                            //        TextBox txtPrice = (TextBox)item.FindControl("txtPrice");
                            //        txtcount.Style.Add("display", "Inline");
                            //        txtPrice.Style.Add("display", "Inline");
                            //    }
                            //}
                            //else
                            if (hfType.Value == "3" || hfType.Value == "5")
                            {
                                Repeater rep = (Repeater)item.FindControl("rpValue");
                                HiddenField Dependece = new HiddenField();

                                var selected = (from i in chbSelectValue.Value.ToString().Split(';') where i.Split('/')[3].ToString() == "True" select new { i });
                                DataTable dtSelect = new DataTable();

                                DataColumn colPrKey = new DataColumn();
                                colPrKey.DataType = typeof(System.String);
                                colPrKey.ColumnName = "Id";
                                dtSelect.Columns.Add(colPrKey);
                                dtSelect.Columns.Add("NumberValue", typeof(System.Int32));
                                dtSelect.Columns.Add("valueName", typeof(System.String));
                                dtSelect.Columns.Add("PDId", typeof(System.String));
                                dtSelect.Columns.Add("Price", typeof(System.String));
                                dtSelect.Columns.Add("ChangeType", typeof(System.Int32));
                                dtSelect.Columns.Add("Count", typeof(System.String));
                                dtSelect.Columns.Add("Checked", typeof(System.Boolean));
                                dtSelect.Columns.Add("Dependece", typeof(System.String));
                                CheckBox chbImactPrice = (CheckBox)item.FindControl("chbImactPrice");

                                DataColumn[] colKeys = new DataColumn[1];
                                colKeys[0] = colPrKey;
                                dtSelect.PrimaryKey = colKeys;

                                foreach (var select in selected)
                                {
                                    DataTable dt = ProductDetail.DetailValues_Dependence_Admin(Convert.ToInt32(select.ToString().Split('/')[2]), Convert.ToInt32(dr["Id"].ToString()), Function.GetIntegerValue(Request.QueryString["Id"]));
                                    dt.Columns.Add("Dependece", typeof(System.String));
                                    foreach (DataRow drDependence in dt.Rows)
                                    {
                                        foreach (RepeaterItem rpValue in rep.Items)
                                        {
                                            Dependece = (HiddenField)rpValue.FindControl("Dependence");
                                            TextBox txtPrice = (TextBox)rpValue.FindControl("txtPrice");
                                            TextBox txtcount = (TextBox)rpValue.FindControl("txtcount");
                                            DropDownList ddlPriceType = rpValue.FindControl("ddlPriceChange") as DropDownList;
                                            txtPrice.Visible = chbImactPrice.Checked;
                                            txtcount.Visible = chbImactPrice.Checked;
                                            ddlPriceType.Visible = chbImactPrice.Checked;
                                        }
                                        drDependence["Dependece"] = Dependece.Value.ToString();
                                        try
                                        {
                                            dtSelect.Rows.Add(drDependence.ItemArray);
                                        }
                                        catch (Exception ex) { }
                                    }
                                }
                                rep.DataSource = dtSelect;
                                rep.DataBind();
                            }
                        }
                    }
                }
            }
        }
    }
    protected void drpValueList_DataBound(object sender, EventArgs e)
    {
    }
    private void SendSms(string Id)
    {
        if (Id != string.Empty)
        {
            DataTable dtSendsms = ProductAvailableInfo.GetInfo(new object[] { "ProductId", Id });
            if (dtSendsms != null && dtSendsms.Rows.Count > 0)
            {
                DataTable dtDescription = SmsInfo.SelectRowClient(22, false);
                if (dtDescription.Rows.Count > 0)
                {
                    Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                    string MySite = "http://" + url.Authority;
                    string SiteName = "";

                    if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                    {
                        DataTable dtsetting = SiteSetting.SelectRow();
                        SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                    }
                    DataTable dt = SettingsPost.SelectRow(1);
                    DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                    string strXmlUpdate = "<root>";
                    DataTable dtEmail = SmsInfo.SelectRowClient(7, true);
                    DataTable dtEmailSetting = SettingsPost.SelectRow(2);

                    foreach (DataRow dr in dtSendsms.Rows)
                    {
                        try
                        {
                            string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{2}", dr["Mobile"].ToString()).Replace("{3}", txtTitle.Text);
                            if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                            {
                                string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                                NameValueCollection _NameValueCollection = new NameValueCollection();

                                _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                                _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                                _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                                _NameValueCollection.Add(Array[3], dr["Mobile"].ToString());
                                _NameValueCollection.Add(Array[4], getText(desc));

                                WebClient _CLIENT = new WebClient();
                                byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                                string result = System.Text.Encoding.UTF8.GetString(response);
                                strXmlUpdate += "<Item><Id>" + dr["Id"] + "</Id><SendId>" + result.ToString().Split('\r')[0] + "</SendId></Item>";
                                //------ثبت ارسال در دیتابیس
                                DataRow DrSave = Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                                if (DrSave != null)
                                {
                                    if (Convert.ToBoolean(DrSave[0]))
                                    {
                                        int sendId = Convert.ToInt32(DrSave[2]);
                                        StringBuilder _Sb = new StringBuilder();
                                        _Sb.Append("<root><item><IdUser>" + Session["Admin"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                                        Send.InsertUser(_Sb.ToString(), sendId, 5);
                                    }
                                }
                            }
                            if (dr["Email"].ToString() != string.Empty && dtEmail != null && dtEmail.Rows.Count > 0)
                            {
                                string eDesc = Function.GetNullString(dtEmail.Rows[0]["Description"].ToString().Replace("{1}", SiteName).Replace("{2}", txtTitle.Text).Replace("{3}", dr["Name"].ToString()).Replace("{4}", txtPrice.Text.Replace(",","")));
                                string strEmailMsg = Helper.getText2(eDesc);
                                strEmailMsg = Regex.Replace(strEmailMsg, @"<[^>]+>|&nbsp;", "").Trim();

                                bool StatusSend = Helper.SendMail("اطلاع رسانی موجود شدن کالا", dr["Email"].ToString(), strEmailMsg, dt.Rows[0]["UserName"].ToString(), dt.Rows[0]["Password"].ToString(), dt.Rows[0]["Adress"].ToString());
                            }
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                    strXmlUpdate += "</root>";
                    ProductAvailableInfo.UpdateRow(strXmlUpdate);
                }
            }
        }
    }
}